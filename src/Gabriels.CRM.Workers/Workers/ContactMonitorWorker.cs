using Gabriels.CRM.Application.Commands.Contacts;
using Gabriels.CRM.Domain.Entities.Contacts;
using Gabriels.CRM.Domain.Interfaces;
using Gabriels.CRM.Shared.Options;
using MediatR;
using Microsoft.Extensions.Options;
using System.Threading.Tasks.Dataflow;

namespace Gabriels.CRM.Workers.Workers;

/// <summary>
/// Replaces Gabriels.CRM.Monitor (Topshelf Windows Service).
/// Exact logic preserved — only hosting model changes (Topshelf → BackgroundService).
/// ActionBlock dataflow pattern preserved (System.Threading.Tasks.Dataflow built into .NET 5+).
/// New: PeriodicTimer (modern .NET replacement for System.Timers.Timer).
/// </summary>
public sealed class ContactMonitorWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<MonitorOptions> opts,
    ILogger<ContactMonitorWorker> logger) : BackgroundService
{
    private readonly MonitorOptions _opts = opts.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation(
            "ContactMonitorWorker starting — interval: {Interval}s, capacity: {Capacity}",
            _opts.ProcessPendingContactsIntervalSeconds,
            _opts.ActionBlockBoundedCapacity);

        var timer = new PeriodicTimer(
            TimeSpan.FromSeconds(_opts.ProcessPendingContactsIntervalSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await ProcessPendingContactsAsync(stoppingToken);
        }
    }

    private async Task ProcessPendingContactsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var contactRepository = scope.ServiceProvider.GetRequiredService<IContactRepository>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        IReadOnlyList<ContactChangeLog> logs;
        try
        {
            logs = await contactRepository.GetUnprocessedChangeLogsAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch unprocessed contact change logs");
            return;
        }

        if (logs.Count == 0) return;

        logger.LogInformation("Processing {Count} contact change logs", logs.Count);

        // ActionBlock with bounded capacity — exact same pattern as legacy Topshelf service
        var block = new ActionBlock<ContactChangeLog>(
            async log => await ConsumeContactChangeLog(log, mediator, contactRepository, ct),
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount,
                BoundedCapacity = _opts.ActionBlockBoundedCapacity,
                CancellationToken = ct
            });

        foreach (var log in logs)
            await block.SendAsync(log, ct);

        block.Complete();
        await block.Completion;
    }

    /// <summary>
    /// Exact logic from legacy ConsumeContactChangeLog:
    /// INSERT → Index, UPDATE → UpdatePartial, DELETE → DeleteFromIndex
    /// </summary>
    private async Task ConsumeContactChangeLog(
        ContactChangeLog log,
        IMediator mediator,
        IContactRepository repository,
        CancellationToken ct)
    {
        try
        {
            IRequest<Shared.Results.Result> command = log.Action.ToUpperInvariant() switch
            {
                "INSERT" => new IndexContactCommand(log.IdContact),
                "UPDATE" => new UpdateContactIndexCommand(log.IdContact),
                "DELETE" => new DeleteContactIndexCommand(log.IdContact),
                _ => throw new InvalidOperationException($"Unknown action: {log.Action}")
            };

            await mediator.Send(command, ct);
            await repository.UpdateChangeLogStatusAsync(log.IdContactChangeLog, "PROCESSED", ct);

            logger.LogDebug(
                "Processed change log {Id}: {Action} for contact {ContactId}",
                log.IdContactChangeLog, log.Action, log.IdContact);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error processing change log {Id}: {Action} for contact {ContactId}",
                log.IdContactChangeLog, log.Action, log.IdContact);
            // Continue processing — same behavior as legacy (log and continue)
        }
    }
}
