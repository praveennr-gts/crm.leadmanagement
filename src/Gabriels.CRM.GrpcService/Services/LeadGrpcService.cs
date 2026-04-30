using Gabriels.CRM.Application.Commands.Contacts;
using Grpc.Core;
using MediatR;

namespace Gabriels.CRM.GrpcService.Services;

/// <summary>
/// Replaces WCF LeadService.svc — same business logic via MediatR, modern gRPC transport.
/// Reuses Application layer handlers so no logic is duplicated.
/// </summary>
public sealed class LeadGrpcService(IMediator mediator, ILogger<LeadGrpcService> logger)
    : GrpcService.LeadService.LeadServiceBase
{
    public override async Task<CreateLeadResponse> CreateLead(
        CreateLeadRequest request,
        ServerCallContext context)
    {
        logger.LogInformation("gRPC CreateLead for {FirstName} {LastName}", request.FirstName, request.LastName);

        try
        {
            // Reuse Application layer command — no duplicate logic
            var command = new CreateContactCommand
            {
                IdWebsite = request.IdWebsite,
                IdContext = request.IdContext,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Phone = request.Phone,
                Source = request.Source,
                Status = request.Status,
                Type = request.Type,
                IdAgent = request.IdAgent > 0 ? request.IdAgent : null
            };

            var result = await mediator.Send(command, context.CancellationToken);

            return result.IsSuccess
                ? new CreateLeadResponse { IdLead = result.Value, Success = true }
                : new CreateLeadResponse { Success = false, Error = result.Error };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in gRPC CreateLead");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
}
