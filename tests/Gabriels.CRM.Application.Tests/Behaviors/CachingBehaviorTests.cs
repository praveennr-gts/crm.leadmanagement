using Gabriels.CRM.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;

namespace Gabriels.CRM.Application.Tests.Behaviors;

public sealed class CachingBehaviorTests
{
    // Non-cacheable request — no ICacheable marker
    private sealed record PlainRequest(string Value) : IRequest<string>;

    // Cacheable request
    private sealed record CacheableRequest(string Key) : IRequest<string>, ICacheable
    {
        public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
        public TimeSpan? LocalCacheDuration => TimeSpan.FromMinutes(1);
        public IReadOnlyList<string> Tags => ["test-tag"];
    }

    // Bypass request
    private sealed record BypassRequest(string Key) : IRequest<string>, ICacheable, IBypassCache
    {
        public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
        public TimeSpan? LocalCacheDuration => null;
        public IReadOnlyList<string> Tags => [];
    }

    private readonly HybridCache _hybridCache = Substitute.For<HybridCache>();
    private readonly ILogger<CachingBehavior<PlainRequest, string>> _plainLogger =
        Substitute.For<ILogger<CachingBehavior<PlainRequest, string>>>();

    [Fact]
    public async Task Handle_NonCacheableRequest_CallsNextDirectly()
    {
        var behavior = new CachingBehavior<PlainRequest, string>(_hybridCache, _plainLogger);
        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("direct");
        };

        var result = await behavior.Handle(new PlainRequest("x"), next, CancellationToken.None);

        result.Should().Be("direct");
        nextCalled.Should().BeTrue();
        await _hybridCache.DidNotReceive()
            .GetOrCreateAsync<string>(Arg.Any<string>(), Arg.Any<Func<CancellationToken, ValueTask<string>>>(),
                Arg.Any<HybridCacheEntryOptions?>(), Arg.Any<IEnumerable<string>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BypassCacheRequest_CallsNextDirectly()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<BypassRequest, string>>>();
        var behavior = new CachingBehavior<BypassRequest, string>(_hybridCache, logger);
        var nextCalled = false;
        RequestHandlerDelegate<string> next = _ =>
        {
            nextCalled = true;
            return Task.FromResult("bypassed");
        };

        var result = await behavior.Handle(new BypassRequest("k"), next, CancellationToken.None);

        result.Should().Be("bypassed");
        nextCalled.Should().BeTrue();
        await _hybridCache.DidNotReceive()
            .GetOrCreateAsync<string>(Arg.Any<string>(), Arg.Any<Func<CancellationToken, ValueTask<string>>>(),
                Arg.Any<HybridCacheEntryOptions?>(), Arg.Any<IEnumerable<string>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CacheableRequest_DelegatesToHybridCache()
    {
        var logger = Substitute.For<ILogger<CachingBehavior<CacheableRequest, string>>>();
        var behavior = new CachingBehavior<CacheableRequest, string>(_hybridCache, logger);

        _hybridCache.GetOrCreateAsync<string>(
                Arg.Any<string>(),
                Arg.Any<Func<CancellationToken, ValueTask<string>>>(),
                Arg.Any<HybridCacheEntryOptions?>(),
                Arg.Any<IEnumerable<string>?>(),
                Arg.Any<CancellationToken>())
            .Returns(ci =>
            {
                // simulate cache miss — invoke the factory
                var factory = ci.ArgAt<Func<CancellationToken, ValueTask<string>>>(1);
                return factory(CancellationToken.None);
            });

        RequestHandlerDelegate<string> next = _ => Task.FromResult("from-handler");

        var result = await behavior.Handle(new CacheableRequest("k"), next, CancellationToken.None);

        result.Should().Be("from-handler");
    }
}
