# Gabriels CRM — .NET Framework 4.8 → .NET 10 Migration

[![Gabriels](http://static-cms-production-4.gabriels.net/images/v_4_5_0_5/localimagereader.ashx?imageurl=%2Fsiteresources%2Fmy%20folder%2Flogo%2Fgts_logo.gif&option=N&bypassglobalproxy=true&w=1600&permitphotoenlargement=false)](http://www.gabriels.net)

---

## Table of Contents

1. [What Changed — At a Glance](#1-what-changed--at-a-glance)
2. [Technology Stack](#2-technology-stack)
3. [Solution Structure](#3-solution-structure)
4. [Handler / Action Switching — Legacy → New](#4-handler--action-switching--legacy--new)
5. [CQRS Command / Query Reference](#5-cqrs-command--query-reference)
6. [Pipeline Behavior Execution Order](#6-pipeline-behavior-execution-order)
7. [Configuration Reference](#7-configuration-reference)
   - [7.1 Environment Settings](#71-environment-settings)
   - [7.2 Full Configuration Keys](#72-full-configuration-keys)
8. [Infrastructure Dependencies](#8-infrastructure-dependencies)
9. [Getting Started](#9-getting-started)
10. [API Endpoints](#10-api-endpoints)
11. [Testing](#11-testing)
12. [Critical Bug Fixes Made During Migration](#12-critical-bug-fixes-made-during-migration)

---

## 1. What Changed — At a Glance

| Concern | Legacy (.NET 4.8) | New (.NET 10) |
|---|---|---|
| Runtime | .NET Framework 4.8 | .NET 10 |
| Web UI | ASP.NET Web Forms (.aspx) | Blazor Server (MudBlazor) |
| REST API | ASP.NET WebAPI 5 | ASP.NET Core 10 (Controllers) |
| SOAP/RPC | WCF (`LeadService.svc`) | gRPC (`lead_service.proto`) |
| Background Jobs | Topshelf Windows Service | .NET Generic Host + `BackgroundService` |
| DI Container | Autofac 6 + Castle DynamicProxy | `Microsoft.Extensions.DependencyInjection` |
| AOP (Logging/Cache/Auth) | Castle DynamicProxy interceptors | MediatR 12 Pipeline Behaviors |
| Caching | `HttpRuntime.Cache` (no TTL — bug) | `IMemoryCache` (L1) + Redis `IDistributedCache` (L2) via HybridCache |
| Session | ASP.NET InProc session (IIS) | Redis-backed `IDistributedSession` |
| Search | NEST 7.x | Elastic.Clients.Elasticsearch 8.x |
| Exchange Sync | EWS SDK 2.2 (deprecated) | Microsoft.Graph SDK 5.x |
| Logging | log4net + Kafka + ES appenders | Serilog (Console, File, Kafka, ES sinks) |
| Tracing | None | OpenTelemetry .NET |
| HTTP Client | RestSharp | `IHttpClientFactory` + Polly v8 |
| Validation | FluentValidation 10 (`DependentRules`) | FluentValidation 11 (`When()` predicates) |
| Mapping | AutoMapper 10 + Slapper.AutoMapper | Mapster 7 |
| Configuration | `web.config` / `ConfigurationManager` | `appsettings.json` + `IOptions<T>` |
| Auth | Forms Auth + custom SAML + JWT | ASP.NET Core Auth (Cookie + Sustainsys.Saml2) |
| Testing | NUnit 3 + Moq | xUnit + FluentAssertions + NSubstitute + Testcontainers |
| Containerization | IIS-hosted | Docker + docker-compose |

---

## 2. Technology Stack

| Package | Version | Role |
|---|---|---|
| `Microsoft.NET.Sdk.Web` | net10.0 | All web projects |
| `MediatR` | 12.* | CQRS dispatching |
| `FluentValidation` | 11.* | Request validation |
| `Mapster` | 7.* | Object mapping |
| `Dapper` | 2.* | SQL data access |
| `StackExchange.Redis` | 2.* | Redis client |
| `Microsoft.Extensions.Caching.Hybrid` | 9.* | L1+L2 hybrid cache |
| `Elastic.Clients.Elasticsearch` | 8.* | ES 8.x client |
| `Microsoft.Graph` | 5.* | Exchange / O365 sync |
| `Azure.Identity` | 1.* | Graph credential provider |
| `Serilog.AspNetCore` | 9.* | Structured logging |
| `Serilog.Sinks.Elasticsearch` | 10.* | ES log sink |
| `Confluent.Kafka` | 2.* | Kafka producer/consumer |
| `OpenTelemetry.AspNetCore` | 1.* | Distributed tracing |
| `Grpc.AspNetCore` | 2.* | gRPC server |
| `MudBlazor` | 8.* | Blazor UI components |
| `Fluxor.Blazor.Web` | 6.* | Blazor state management |
| `Sustainsys.Saml2.AspNetCore2` | 2.* | SAML federation (Dotloop/XpressDocs) |
| `Stripe.net` | 45.* | Stripe payment integration |
| `AuthorizeNet` | 2.* | Authorize.Net payment integration |
| `Polly` | 8.* | HTTP resilience |
| `Microsoft.AspNetCore.SignalR.Client` | 10.* | Real-time notifications |
| `NetArchTest.Rules` | 1.* | Architecture enforcement tests |
| `Testcontainers.MsSql` | 3.* | Integration test containers |
| `xunit` | 2.* | Unit/integration test runner |
| `FluentAssertions` | 7.* | Test assertions |
| `NSubstitute` | 5.* | Test mocking |

---

## 3. Solution Structure

```
h:\CRM\LeadManagement\
├── src\
│   ├── Gabriels.CRM.Shared\                    # Shared kernel — Result pattern, options, logging, OTel
│   ├── Gabriels.CRM.Domain\                    # Entities, value objects, domain interfaces
│   ├── Gabriels.CRM.Application\               # MediatR handlers, validators, pipeline behaviors
│   ├── Gabriels.CRM.Infrastructure\            # Dapper repos, Redis, ES, Graph API, Stripe, AuthorizeNet
│   ├── Gabriels.CRM.Infrastructure.Messaging\  # Kafka producer/consumer (Confluent.Kafka)
│   ├── Gabriels.CRM.Api\                       # ASP.NET Core 10 Web API
│   ├── Gabriels.CRM.GrpcService\               # gRPC service (replaces WCF LeadService)
│   ├── Gabriels.CRM.Blazor\                    # Blazor Server (replaces Web Forms)
│   └── Gabriels.CRM.Workers\                   # Worker Services (replaces Monitor + ExchangeSync)
├── migrations\
│   ├── Gabriels.CRM.DbUp\                      # SQL Server migrations (scripts unchanged)
│   ├── Gabriels.CRM.Listings.DbUp\             # Listings DB migrations
│   ├── Gabriels.CRM.ListingAlert.DbUp\         # Alert DB migrations
│   └── Gabriels.CRM.ESUp\                      # Elasticsearch index setup (ES 8.x client)
├── tests\
│   ├── Gabriels.CRM.Application.Tests\         # Unit tests (xUnit + NSubstitute)
│   ├── Gabriels.CRM.Integration.Tests\         # Integration tests (Testcontainers)
│   └── Gabriels.CRM.Architecture.Tests\        # NetArchTest layer enforcement
├── docker-compose.yml
└── Gabriels.CRM.LeadManagement.sln
```

### Project dependency graph

```
Shared
  └── Domain
        ├── Application
        │     ├── Api
        │     ├── GrpcService
        │     ├── Blazor
        │     └── Workers
        └── Infrastructure
              ├── Api
              ├── GrpcService
              ├── Blazor
              └── Workers
```

Architecture is enforced by `Gabriels.CRM.Architecture.Tests` at build time using NetArchTest.

---

## 4. Handler / Action Switching — Legacy → New

### 4.1 BusinessLayer service methods → MediatR Commands/Queries

Every `*BL` service method becomes a MediatR `IRequest`. The method body moves into `IRequestHandler.Handle()`. No other logic changes.

| Legacy class | Legacy method | New MediatR type | Handler file |
|---|---|---|---|
| `ContactsBL` | `GetContactAsync(id)` | `GetContactQuery` | `Queries/Contacts/GetContactQuery.cs` |
| `ContactsBL` | `SearchContactsAsync(filter)` | `SearchContactsQuery` | `Queries/Contacts/SearchContactsQuery.cs` |
| `ContactsBL` | `CreateContactAsync(dto)` | `CreateContactCommand` | `Commands/Contacts/CreateContactCommand.cs` |
| `ContactsBL` | `UpdateContactAsync(dto)` | `UpdateContactCommand` | `Commands/Contacts/UpdateContactCommand.cs` |
| `ContactsBL` | `DeleteContactAsync(id)` | `DeleteContactCommand` | `Commands/Contacts/DeleteContactCommand.cs` |
| `ContactsBL` | `IndexByIdContactAsync(id)` | `IndexContactCommand` | `Commands/Contacts/IndexContactCommand.cs` |
| `LeadBL` | `GetLeadAsync(id)` | `GetLeadQuery` | `Queries/Leads/GetLeadQuery.cs` |
| `LeadBL` | `SearchLeadsAsync(filter)` | `SearchLeadsQuery` | `Queries/Leads/SearchLeadsQuery.cs` |
| `LeadBL` | `CreateLeadAsync(dto)` | `CreateLeadCommand` | `Commands/Leads/CreateLeadCommand.cs` |
| `LeadBL` | `UpdateLeadAsync(dto)` | `UpdateLeadCommand` | `Commands/Leads/UpdateLeadCommand.cs` |
| `LeadBL` | `DeleteLeadAsync(id)` | `DeleteLeadCommand` | `Commands/Leads/DeleteLeadCommand.cs` |
| `ListingBL` | `GetListingAsync(id)` | `GetListingQuery` | `Queries/Listings/GetListingQuery.cs` |
| `ListingBL` | `SearchListingsAsync(filter)` | `SearchListingsQuery` | `Queries/Listings/SearchListingsQuery.cs` |
| `ListingBL` | `CreateListingAsync(dto)` | `CreateListingCommand` | `Commands/Listings/CreateListingCommand.cs` |
| `ListingBL` | `UpdateListingAsync(dto)` | `UpdateListingCommand` | `Commands/Listings/UpdateListingCommand.cs` |
| `ListingBL` | `DeleteListingAsync(id)` | `DeleteListingCommand` | `Commands/Listings/DeleteListingCommand.cs` |

**Calling convention change:**

```csharp
// Legacy — direct service call
var contact = await _contactsBL.GetContactAsync(id);

// New — MediatR dispatch
var result = await _mediator.Send(new GetContactQuery(id), ct);
var contact = result.Value; // Result<Contact>
```

### 4.2 Castle DynamicProxy AOP interceptors → MediatR Pipeline Behaviors

| Legacy interceptor | New behavior | Location |
|---|---|---|
| `AsyncLoggingInterceptor` | `LoggingBehavior<TRequest, TResponse>` | `Application/Behaviors/LoggingBehavior.cs` |
| `AsyncCachingInterceptor` | `CachingBehavior<TRequest, TResponse>` | `Application/Behaviors/CachingBehavior.cs` |
| `AsyncSecurityInterceptor` | `AuthorizationBehavior<TRequest, TResponse>` | `Application/Behaviors/AuthorizationBehavior.cs` |
| (none) | `ValidationBehavior<TRequest, TResponse>` | `Application/Behaviors/ValidationBehavior.cs` |
| (none) | `TransactionBehavior<TRequest, TResponse>` | `Application/Behaviors/TransactionBehavior.cs` |

**Registration change:**

```csharp
// Legacy — Autofac + Castle DynamicProxy
builder.RegisterType<ContactsBL>()
       .As<IContactsBL>()
       .EnableInterfaceInterceptors()
       .InterceptedBy(typeof(AsyncLoggingInterceptor));

// New — MediatR auto-registration (no per-class setup)
services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ApplicationAssemblyMarker).Assembly));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehavior<,>));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>));
services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
```

### 4.3 WCF service methods → gRPC

| Legacy WCF | New gRPC | Proto method |
|---|---|---|
| `LeadService.svc` / `ILeadService.CreateLead` | `LeadGrpcService.CreateLead` | `rpc CreateLead(CreateLeadRequest) returns (CreateLeadResponse)` |
| `LeadService.svc` / `ILeadService.SyncLead` | `LeadGrpcService.SyncLead` | `rpc SyncLead(SyncLeadRequest) returns (SyncLeadResponse)` |
| `LeadService.svc` / `ILeadService.GetLead` | `LeadGrpcService.GetLead` | `rpc GetLead(GetLeadRequest) returns (LeadResponse)` |

**Endpoint change:**

```
Legacy:  http://host/LeadManagement/Services/LeadService.svc
New:     https://host/LeadService (gRPC/HTTP2)
```

gRPC handlers internally call `IMediator.Send()` — the same Application layer handlers used by the REST API.

### 4.4 Topshelf Windows Service → BackgroundService

| Legacy | New |
|---|---|
| `Topshelf.HostFactory.Run(...)` | `Host.CreateDefaultBuilder().ConfigureServices(s => s.AddHostedService<...>())` |
| `ServiceControl.Start(HostControl)` | `BackgroundService.ExecuteAsync(CancellationToken)` |
| `ServiceControl.Stop(HostControl)` | `CancellationToken` passed to `ExecuteAsync` signals stop |
| `System.Timers.Timer` | `PeriodicTimer` (awaitable, no callback threading issues) |
| `ActionBlock<T>` (TPL Dataflow) | `ActionBlock<T>` (unchanged, same NuGet package) |
| SCM registration via `sc.exe` | `UseWindowsService()` / `UseSystemd()` on host |

### 4.5 `HttpRuntime.Cache` → HybridCache

| Legacy | New |
|---|---|
| `HttpRuntime.Cache[key]` | `await hybridCache.GetOrCreateAsync(key, ...)` |
| `HttpRuntime.Cache.Insert(key, value)` | Handled automatically by HybridCache factory method |
| `HttpRuntime.Cache.Remove(key)` | `await hybridCache.RemoveAsync(key)` |
| No TTL (cached forever — **bug**) | Explicit TTL per data class (see table below) |

**TTL policy:**

| Data | TTL | Type |
|---|---|---|
| User/session | 15 min | Sliding |
| Configuration (ES, validators) | 60 min | Absolute |
| Contact/lead search results | 5 min | Sliding |
| Static lookups (enums, dropdowns) | 24 hr | Absolute |
| Queries marked `[BypassCache]` | 0 (no cache) | — |

Queries opt into caching by implementing `ICacheable`:

```csharp
public sealed record GetContactQuery(int IdContact)
    : IRequest<Result<Contact>>, ICacheable
{
    public TimeSpan CacheDuration => TimeSpan.FromMinutes(5);
    public string CacheKey => $"contact:{IdContact}";
}
```

### 4.6 ASP.NET InProc Session → Redis-backed Session

| Legacy | New |
|---|---|
| `Session["key"] = value` | `HttpContext.Session.SetString("key", value)` (or `SetInt32`) |
| `(Type)Session["key"]` | `HttpContext.Session.GetString("key")` |
| `web.config`: `<sessionState mode="InProc">` | `services.AddSession()` + `services.AddStackExchangeRedisCache()` |
| IIS recycling loses session | Redis persistence survives restarts |

`ICurrentUserProvider` reads user claims from `ClaimsPrincipal` — session is only used for transient non-claim data.

### 4.7 `HttpContext.Current` → `IHttpContextAccessor`

| Legacy pattern | New pattern |
|---|---|
| `HttpContext.Current.Session["key"]` | Inject `IHttpContextAccessor`, use `_accessor.HttpContext!.Session` |
| `HttpContext.Current.User` | Inject `ICurrentUserProvider` |
| `HttpContext.Current.Request.Cookies["key"]` | `_accessor.HttpContext!.Request.Cookies["key"]` |
| `HttpContext.Current.Response.Cookies.Append(...)` | `_accessor.HttpContext!.Response.Cookies.Append(...)` |

`DynamicDataProviderFactory` context adapters migration:

| Legacy adapter | New implementation |
|---|---|
| `CacheContextSetter` (HttpRuntime.Cache) | Wrapper over `IMemoryCache` with TTL |
| `SessionContextSetter` (HttpContext.Current.Session) | `IHttpContextAccessor` + `ISession` |
| `HttpContextSetter` | `IHttpContextAccessor` |
| `CookieContextSetter` | `IHttpContextAccessor` |
| `StaticContextSetter` | `ConcurrentDictionary<string, object>` (unchanged) |

### 4.8 NEST 7.x → Elastic.Clients.Elasticsearch 8.x

| NEST 7.x | ES Client 8.x |
|---|---|
| `new ConnectionSettings(uri)` | `new ElasticsearchClientSettings(uri)` |
| `.JsonNetSerializer(...)` | System.Text.Json (default, no configuration needed) |
| `new QueryContainerDescriptor<T>().Terms(...)` | `Query.Terms(...)` (static factory) |
| `new QueryContainerDescriptor<T>().Bool(...)` | `Query.Bool(...)` (static factory) |
| `.Script(s => s.Inline(new InlineScript(src)).Language("painless"))` | `.Script(s => s.Source(src))` (Painless is default) |
| `IndexAsync<T>(doc)` | `IndexAsync<T>(doc)` (compatible) |
| `UpdateAsync(id, u => u.Doc(...))` | `UpdateAsync<T, TPartial>(id, u => u.Doc(...))` |
| `UpdateByQueryAsync(...)` | `UpdateByQueryAsync(...)` (compatible) |
| `DateFormatString` on settings | `DateFormatString` on `SourceSerializerOptions` |

### 4.9 EWS SDK 2.2 → Microsoft.Graph SDK 5.x

| EWS operation | Graph SDK equivalent |
|---|---|
| `ExchangeService.FindAppointments(...)` | `graphClient.Users[upn].Events.GetAsync()` |
| `Appointment.Save()` | `graphClient.Users[upn].Events.PostAsync(event)` |
| `Appointment.Update()` | `graphClient.Users[upn].Events[id].PatchAsync(event)` |
| `Appointment.Delete()` | `graphClient.Users[upn].Events[id].DeleteAsync()` |
| `ExchangeService.FindContacts(...)` | `graphClient.Users[upn].Contacts.GetAsync()` |
| `Contact.Save()` | `graphClient.Users[upn].Contacts.PostAsync(contact)` |
| `Folder.FindItems(InboxFolder)` | `graphClient.Users[upn].MailFolders["inbox"].Messages.GetAsync()` |
| `Folder.FindItems(SentItemsFolder)` | `graphClient.Users[upn].MailFolders["sentItems"].Messages.GetAsync()` |
| EWS SyncFolderItems (change token) | Graph delta queries — `graphClient.Users[upn].Events.Delta.GetAsDeltaGetResponseAsync()` |
| `AutodiscoverUrl(email)` | `ClientSecretCredential(tenantId, clientId, clientSecret)` |

Delta tokens are stored in the database and passed on subsequent sync calls to retrieve only incremental changes.

### 4.10 log4net → Serilog

| log4net | Serilog |
|---|---|
| `log4net.ILog` | `ILogger<T>` (Microsoft.Extensions.Logging abstraction) |
| `LogManager.GetLogger(typeof(T))` | Constructor-injected `ILogger<T>` |
| `log.Info("message")` | `_logger.LogInformation("message")` |
| `log.Error("msg", ex)` | `_logger.LogError(ex, "msg")` |
| `log.Debug("msg")` | `_logger.LogDebug("msg")` |
| `log4net.Kafka` appender | `Serilog.Sinks.Kafka` (custom `KafkaSink : ILogEventSink`) |
| `log4net.Elasticsearch` appender | `Serilog.Sinks.Elasticsearch` |
| `log4net.config` XML | Serilog configuration in `LoggingExtensions.UseGabrielsSerilog()` |

Serilog is configured with structured JSON output — all fields (MachineName, ThreadId, Environment, ServiceName, TraceId) are emitted automatically via enrichers.

### 4.11 `ConfigurationManager.AppSettings` → `IOptions<T>`

| Legacy key | New options class | Property |
|---|---|---|
| `AppSettings["SqlTimeout"]` | `CrmOptions` | `SqlTimeout` |
| `AppSettings["SqlApiTimeout"]` | `CrmOptions` | `SqlApiTimeout` |
| `AppSettings["LogsPerPage"]` | `CrmOptions` | `LogsPerPage` |
| `AppSettings["ElasticUri"]` | `ElasticsearchOptions` | `Uri` |
| `AppSettings["KafkaBrokers"]` | `KafkaOptions` | `BootstrapServers` |
| `ConnectionStrings["CRM"]` | `IDbConnectionFactory.CreateCrmConnection()` | — |
| `ConnectionStrings["Listings"]` | `IDbConnectionFactory.CreateListingsConnection()` | — |

All options are registered in `SharedExtensions.AddShared(IServiceCollection, IConfiguration)` and validated at startup via `ValidateDataAnnotations().ValidateOnStart()`.

### 4.12 RestSharp → `IHttpClientFactory` + Polly

| Legacy | New |
|---|---|
| `new RestClient(baseUrl)` | Named `HttpClient` via `IHttpClientFactory` |
| `client.Execute(request)` | `httpClient.GetAsync(...)` / `PostAsync(...)` |
| Custom retry logic | `AddResilienceHandler()` with Polly `AddRetry()` + `AddCircuitBreaker()` + `AddTimeout()` |
| `RestRequest` headers | `HttpRequestMessage.Headers` |

```csharp
// Legacy
var client = new RestClient("https://api.stripe.com");
var response = client.Execute<StripeResponse>(request);

// New
var httpClient = _httpClientFactory.CreateClient("stripe");
var response = await httpClient.PostAsync("/v1/payment_intents", content, ct);
```

### 4.13 AutoMapper / Slapper.AutoMapper → Mapster

| Legacy | New |
|---|---|
| `Mapper.Map<T>(source)` | `mapper.Map<T>(source)` |
| `Mapper.CreateMap<TSrc, TDst>()` | `TypeAdapterConfig<TSrc, TDst>.NewConfig()` (or convention-based) |
| `Slapper.AutoMapper.Map<T>(dictionary)` | `mapper.Map<T>((object)dynamicDapperResult)` |
| `CreateMap().ForMember(...)` | `.Map(dst => dst.Prop, src => src.OtherProp)` |

**Critical:** When mapping Dapper `dynamic` results, always cast to `object` before passing to Mapster:
```csharp
// Wrong — returns dynamic, breaks LINQ type inference
var contacts = rows.Select(r => mapper.Map<Contact>(r));

// Correct
var contacts = rows.Select(r => mapper.Map<Contact>((object)r));
```

### 4.14 FluentValidation `DependentRules` → `When()`

```csharp
// Legacy (DependentRules — removed in FV 11)
RuleFor(s => s.Email)
    .NotNull()
    .DependentRules(() => {
        RuleFor(s => s.Email).EmailAddress();
    });

// New (When predicate)
RuleFor(s => s.Email)
    .NotNull()
    .NotEmpty()
    .When(s => fieldValidator.Validator.IsRequired);

RuleFor(s => s.Email)
    .EmailAddress()
    .When(s => !string.IsNullOrEmpty(s.Email));
```

Database-driven validator configuration (`ContactValidator` JSON from DB) is preserved exactly — only the FluentValidation syntax changes.

### 4.15 Forms Auth + Custom SAML → ASP.NET Core Auth

| Legacy | New |
|---|---|
| `FormsAuthentication.SetAuthCookie(user, false)` | `HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal)` |
| `FormsAuthentication.SignOut()` | `HttpContext.SignOutAsync()` |
| Custom SAML assertion handling for Dotloop | `Sustainsys.Saml2` middleware (same SAML 2.0 protocol) |
| Custom SAML assertion handling for XpressDocs | `Sustainsys.Saml2` middleware |
| Session token in `web.config` `machineKey` | Cookie data protection (DPAPI / Azure Key Vault) |

`ApplicationUser` becomes `ClaimsPrincipal` with custom claims (`website_id`, `context_id`). `ICurrentUserProvider` reads these claims via `IHttpContextAccessor`.

### 4.16 NUnit + Moq → xUnit + NSubstitute + FluentAssertions

| NUnit + Moq | xUnit + NSubstitute |
|---|---|
| `[TestFixture]` | `public class` (no attribute needed) |
| `[Test]` | `[Fact]` |
| `[TestCase(a, b)]` | `[Theory]` + `[InlineData(a, b)]` |
| `[SetUp]` | Constructor (runs before each test) |
| `[TearDown]` | `IDisposable.Dispose()` |
| `Mock<T>()` | `Substitute.For<T>()` |
| `mock.Setup(x => x.M()).Returns(v)` | `sub.M().Returns(v)` |
| `mock.Verify(x => x.M(), Times.Once)` | `sub.Received(1).M()` |
| `Assert.AreEqual(expected, actual)` | `actual.Should().Be(expected)` |
| `Assert.IsNotNull(x)` | `x.Should().NotBeNull()` |
| `Assert.Throws<T>(...)` | `action.Should().Throw<T>()` |

---

## 5. CQRS Command / Query Reference

### Commands (write operations)

| Command | Handler | Repository method | Transactional? |
|---|---|---|---|
| `CreateContactCommand` | `CreateContactCommandHandler` | `IContactRepository.CreateAsync` | Yes |
| `UpdateContactCommand` | `UpdateContactCommandHandler` | `IContactRepository.UpdateAsync` | Yes |
| `DeleteContactCommand` | `DeleteContactCommandHandler` | `IContactRepository.DeleteAsync` | Yes |
| `IndexContactCommand` | `IndexContactCommandHandler` | `IElasticSearchRepository<Contact>.IndexAsync` | No |
| `CreateLeadCommand` | `CreateLeadCommandHandler` | `ILeadRepository.CreateAsync` | Yes |
| `UpdateLeadCommand` | `UpdateLeadCommandHandler` | `ILeadRepository.UpdateAsync` | Yes |
| `DeleteLeadCommand` | `DeleteLeadCommandHandler` | `ILeadRepository.DeleteAsync` | Yes |
| `CreateListingCommand` | `CreateListingCommandHandler` | `IListingRepository.CreateAsync` | Yes |
| `UpdateListingCommand` | `UpdateListingCommandHandler` | `IListingRepository.UpdateAsync` | Yes |
| `DeleteListingCommand` | `DeleteListingCommandHandler` | `IListingRepository.DeleteAsync` | Yes |

### Queries (read operations)

| Query | Handler | Cache TTL | Cache key pattern |
|---|---|---|---|
| `GetContactQuery` | `GetContactQueryHandler` | 5 min sliding | `contact:{IdContact}` |
| `SearchContactsQuery` | `SearchContactsQueryHandler` | 5 min sliding | `contacts:search:{hash}` |
| `GetLeadQuery` | `GetLeadQueryHandler` | 5 min sliding | `lead:{IdLead}` |
| `SearchLeadsQuery` | `SearchLeadsQueryHandler` | 5 min sliding | `leads:search:{hash}` |
| `GetListingQuery` | `GetListingQueryHandler` | 5 min sliding | `listing:{IdListing}` |
| `SearchListingsQuery` | `SearchListingsQueryHandler` | 5 min sliding | `listings:search:{hash}` |

---

## 6. Pipeline Behavior Execution Order

Every `IMediator.Send()` call passes through all registered behaviors in this order:

```
IMediator.Send(request)
    │
    ▼
LoggingBehavior          ← logs request name + args; starts stopwatch
    │
    ▼
AuthorizationBehavior    ← checks ICurrentUser roles if request : IRequiresAuthorization
    │
    ▼
ValidationBehavior       ← runs all IValidator<TRequest>; throws ValidationException on failure
    │
    ▼
CachingBehavior          ← returns cached result if request : ICacheable and cache hit
    │                       skips cache if request : IBypassCache
    ▼
TransactionBehavior      ← wraps handler in IDbTransactionScope if request : ITransactional
    │
    ▼
Handler.Handle()         ← actual business logic
    │
    ▼
TransactionBehavior      ← commits on success, rolls back on exception
    │
    ▼
CachingBehavior          ← stores result in HybridCache (L1+L2)
    │
    ▼
ValidationBehavior       ← (passthrough on way back)
    │
    ▼
AuthorizationBehavior    ← (passthrough on way back)
    │
    ▼
LoggingBehavior          ← logs elapsed time; logs exception if thrown
    │
    ▼
caller receives Result<T>
```

---

## 7. Configuration Reference

### 7.1 Environment Settings

#### Legacy build configuration → new equivalent

The legacy solution used three Visual Studio **Build Configurations** (Debug / Staging / Release) to load different `web.config` transforms with different connection strings and settings.

In .NET 10 these concerns are separated:

| Concern | Legacy | New |
|---|---|---|
| Compiler optimizations / debug symbols | Build Configuration (Debug / Release) | Build Configuration (unchanged — same in .NET) |
| Which DB / Redis / ES to connect to | Build Configuration drives `web.config` transform | `ASPNETCORE_ENVIRONMENT` env var drives `appsettings.{Env}.json` |
| Secrets (API keys, passwords) | `web.config` entries (committed to source control) | User Secrets (dev) or environment variables (staging/prod) — never in files |

| Legacy build config | New environment name | Set via |
|---|---|---|
| Debug | `Development` | `ASPNETCORE_ENVIRONMENT=Development` |
| Staging | `Staging` | `ASPNETCORE_ENVIRONMENT=Staging` |
| Release | `Production` | `ASPNETCORE_ENVIRONMENT=Production` |

The same binary is deployed to all environments. The environment variable controls which config files load — there are no separate build outputs per environment.

---

#### Configuration file layout

```
src/
├── appsettings.Shared.json                  # Shared static values (Kafka brokers, Monitor settings)
├── appsettings.Shared.Development.json      # Dev DB (CRM_Dev), localhost Redis & ES
├── appsettings.Shared.Staging.json          # Staging DB (CRM_Staging), staging Redis & ES
├── appsettings.Shared.Production.json       # Empty placeholders — real values come from env vars
│
├── Gabriels.CRM.Api/
│   ├── appsettings.json                     # Base: JWT issuer, Stripe/Graph placeholders, CORS origins
│   ├── appsettings.Development.json         # Debug logging, wide CORS (localhost:3000), long JWT expiry
│   ├── appsettings.Staging.json             # Info logging, staging CORS, OTLP endpoint
│   └── appsettings.Production.json          # Warning logging, production CORS only
│
├── Gabriels.CRM.GrpcService/
│   ├── appsettings.json
│   ├── appsettings.Development.json         # Debug + gRPC debug logging
│   ├── appsettings.Staging.json
│   └── appsettings.Production.json
│
├── Gabriels.CRM.Blazor/
│   ├── appsettings.json
│   ├── appsettings.Development.json         # Debug logging, DetailedErrors: true
│   ├── appsettings.Staging.json
│   └── appsettings.Production.json          # DetailedErrors: false
│
└── Gabriels.CRM.Workers/
    ├── appsettings.json
    ├── appsettings.Development.json
    ├── appsettings.Staging.json
    └── appsettings.Production.json
```

The `appsettings.Shared.*.json` files are loaded by `AddSharedConfiguration()` in `Gabriels.CRM.Shared`. All per-project `appsettings.{Env}.json` files are loaded automatically by the .NET host.

---

#### Configuration priority (highest → lowest)

```
Environment variables                       ← secrets in CI/CD pipelines and servers
  appsettings.{Env}.json                  ← per-project environment override
    appsettings.json                      ← per-project base (non-environment-specific)
      appsettings.Shared.{Env}.json       ← shared DB / Redis / ES for this environment
        appsettings.Shared.json           ← shared static config (Kafka, Monitor)
```

A key present at a higher level always wins. For example, setting the environment variable `Jwt__Secret=mysecret` overrides whatever is in any `.json` file.

> **Note:** The double-underscore `__` is the section separator for environment variables in .NET configuration.
> `Jwt__Secret` maps to the JSON path `Jwt:Secret`.
> `ConnectionStrings__CRM` maps to `ConnectionStrings:CRM`.

---

#### How to select an environment

**Visual Studio / Rider** — the run profile dropdown shows all three environments, taken from `launchSettings.json`:

```
▶ Development    ← ASPNETCORE_ENVIRONMENT=Development
  Staging        ← ASPNETCORE_ENVIRONMENT=Staging
  Production     ← ASPNETCORE_ENVIRONMENT=Production
```

**CLI:**

```bash
# Development (default — same as legacy Debug build)
dotnet run --project src/Gabriels.CRM.Api

# Staging (same as legacy Staging build config)
ASPNETCORE_ENVIRONMENT=Staging dotnet run --project src/Gabriels.CRM.Api

# Production
ASPNETCORE_ENVIRONMENT=Production dotnet run --project src/Gabriels.CRM.Api
```

**Windows (PowerShell):**
```powershell
$env:ASPNETCORE_ENVIRONMENT = "Staging"
dotnet run --project src/Gabriels.CRM.Api
```

**Deployed server / IIS / Windows Service:**
Set as a system environment variable or in `web.config` (IIS) / `appsettings` in the service config. `launchSettings.json` is not used outside of local development.

**Docker:**
```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Production
  - ConnectionStrings__CRM=Server=prod-sql;Database=CRM;...
  - Jwt__Secret=<from-secret-store>
```

---

#### Secrets management

Secrets (database passwords, API keys, JWT signing keys) are **never stored in `.json` files** committed to source control.

| Environment | Where secrets live | How to set |
|---|---|---|
| Development | .NET User Secrets (local only, `~/.microsoft/usersecrets/`) | `dotnet user-secrets set "Jwt:Secret" "dev-value"` |
| Staging | Environment variables on the staging server | Set on the host or in CI/CD pipeline |
| Production | Environment variables or Azure Key Vault / AWS Secrets Manager | Injected at deployment time |

**Setting development secrets** (one-time, after cloning):

```bash
cd src/Gabriels.CRM.Api

dotnet user-secrets set "ConnectionStrings:CRM"         "Data Source=172.18.4.25;Initial Catalog=CRM_Dev;User Id=crm;Password=YOUR_PASSWORD;TrustServerCertificate=true"
dotnet user-secrets set "ConnectionStrings:Listings"    "Data Source=172.18.4.25;Initial Catalog=CRM_Listings_Dev;User Id=crm;Password=YOUR_PASSWORD;TrustServerCertificate=true"
dotnet user-secrets set "ConnectionStrings:ListingAlert" "Data Source=172.18.4.25;Initial Catalog=CRM_ListingAlert;User Id=crm;Password=YOUR_PASSWORD;TrustServerCertificate=true"
dotnet user-secrets set "Jwt:Secret"                    "your-32-char-minimum-dev-secret-here"
dotnet user-secrets set "Stripe:ApiKey"                 "sk_test_..."
dotnet user-secrets set "MicrosoftGraph:ClientSecret"   "your-graph-secret"
```

**Staging / Production environment variables** (set on the server or in CI/CD):

```bash
ASPNETCORE_ENVIRONMENT=Staging
ConnectionStrings__CRM=Data Source=172.18.4.25;Initial Catalog=CRM_Staging;...
ConnectionStrings__Listings=Data Source=172.18.4.25;Initial Catalog=CRM_Listings_Staging;...
Jwt__Secret=<strong-staging-secret>
Stripe__ApiKey=sk_live_...
Stripe__WebhookSecret=whsec_...
MicrosoftGraph__TenantId=<tenant-id>
MicrosoftGraph__ClientId=<client-id>
MicrosoftGraph__ClientSecret=<client-secret>
```

---

### 7.2 Full Configuration Keys

Complete `appsettings.json` structure (all keys required in production):

```json
{
  "ConnectionStrings": {
    "CRM": "Server=.;Database=CRM;Trusted_Connection=True;",
    "Listings": "Server=.;Database=CRMListings;Trusted_Connection=True;",
    "ListingAlert": "Server=.;Database=CRMListingAlert;Trusted_Connection=True;"
  },
  "Crm": {
    "SqlTimeout": 30,
    "SqlApiTimeout": 120,
    "LogsPerPage": 50
  },
  "Elasticsearch": {
    "Uri": "http://localhost:9200",
    "IndexPrefix": "crm",
    "DefaultAlias": "crm-contacts"
  },
  "Kafka": {
    "BootstrapServers": "172.18.18.46:9092,172.18.20.46:9092",
    "Topic": "velocity_app_topic"
  },
  "Redis": {
    "Configuration": "localhost:6379",
    "InstanceName": "crm:"
  },
  "Jwt": {
    "Issuer": "gabriels-crm",
    "Audience": "gabriels-crm-clients",
    "Secret": "<32+ char secret>"
  },
  "Saml": {
    "IdpMetadataUrl": "https://idp.example.com/metadata"
  },
  "Stripe": {
    "ApiKey": "sk_live_...",
    "WebhookSecret": "whsec_..."
  },
  "AuthorizeNet": {
    "ApiLoginId": "...",
    "TransactionKey": "...",
    "UseSandbox": false
  },
  "MicrosoftGraph": {
    "TenantId": "...",
    "ClientId": "...",
    "ClientSecret": "..."
  },
  "Exchange": {
    "DefaultUrl": "https://{0}/ews/exchange.asmx"
  },
  "Monitor": {
    "ServiceId": "crm-monitor-1",
    "ActionBlockBoundedCapacity": 10,
    "ProcessPendingContactsIntervalSeconds": 30
  },
  "Listing": {
    "BWSwebsiteIdStartsFrom": 0,
    "GtsWebsiteIdBWS": 0
  },
  "Smtp": {
    "Host": "smtp.gabriels.net",
    "Port": 587,
    "From": "noreply@gabriels.net"
  }
}
```

Secrets (API keys, connection strings) should be stored in user-secrets (development) or environment variables / Azure Key Vault (production) and are not committed to source control.

---

## 8. Infrastructure Dependencies

| Service | Docker image | Port | Used by |
|---|---|---|---|
| SQL Server 2022 | `mcr.microsoft.com/mssql/server:2022-latest` | 1433 | All projects |
| Redis 7 | `redis:7-alpine` | 6379 | All (cache, session) |
| Elasticsearch 8 | `elasticsearch:8.13.0` | 9200 | Infrastructure, Workers, ESUp |
| Kafka | `confluentinc/cp-kafka:7.6.0` | 9092 | Workers, Messaging |
| Zookeeper | `confluentinc/cp-zookeeper:7.6.0` | 2181 | Kafka dependency |

Start all dependencies:
```bash
docker-compose up -d
```

---

## 9. Getting Started

### Prerequisites

- .NET 10 SDK
- Docker Desktop (for local dependencies)
- Visual Studio 2022 v17.12+ or Rider 2024.3+ or VS Code with C# Dev Kit

### First-time setup

```bash
# 1. Start infrastructure
docker-compose up -d

# 2. Configure user secrets (development only)
cd src/Gabriels.CRM.Api
dotnet user-secrets set "ConnectionStrings:CRM" "Server=localhost,1433;Database=CRM;User Id=sa;Password=YourStrong!Passw0rd"
dotnet user-secrets set "ConnectionStrings:Listings" "Server=localhost,1433;Database=CRMListings;User Id=sa;Password=YourStrong!Passw0rd"
dotnet user-secrets set "Redis:Configuration" "localhost:6379"
dotnet user-secrets set "Elasticsearch:Uri" "http://localhost:9200"

# 3. Run database migrations
cd migrations/Gabriels.CRM.DbUp
dotnet run

# 4. Setup Elasticsearch indexes
cd migrations/Gabriels.CRM.ESUp
dotnet run

# 5. Build solution
cd h:\CRM\LeadManagement
dotnet build

# 6. Run tests
dotnet test
```

### Running projects

| Project | Command | URL |
|---|---|---|
| REST API | `cd src/Gabriels.CRM.Api && dotnet run` | https://localhost:7001 |
| gRPC Service | `cd src/Gabriels.CRM.GrpcService && dotnet run` | https://localhost:7002 |
| Blazor UI | `cd src/Gabriels.CRM.Blazor && dotnet run` | https://localhost:7003 |
| Workers | `cd src/Gabriels.CRM.Workers && dotnet run` | — (background service) |

### API documentation

- Scalar UI: `https://localhost:7001/scalar`
- OpenAPI JSON: `https://localhost:7001/openapi/v1.json`
- Health check: `https://localhost:7001/health`

---

## 10. API Endpoints

All endpoints require `Authorization: Bearer <jwt>` unless marked public.

| Method | Route | Handler | Legacy equivalent |
|---|---|---|---|
| `GET` | `/api/v1/contacts/{id}` | `GetContactQuery` | `GET /api/contacts/GetById?id=` |
| `GET` | `/api/v1/contacts?query=&page=` | `SearchContactsQuery` | `POST /api/contacts/Search` |
| `POST` | `/api/v1/contacts` | `CreateContactCommand` | `POST /api/contacts/Create` |
| `PUT` | `/api/v1/contacts/{id}` | `UpdateContactCommand` | `PUT /api/contacts/Update` |
| `DELETE` | `/api/v1/contacts/{id}` | `DeleteContactCommand` | `DELETE /api/contacts/Delete?id=` |
| `POST` | `/api/v1/contacts/{id}/index` | `IndexContactCommand` | `POST /api/contacts/Index` |
| `GET` | `/api/v1/leads/{id}` | `GetLeadQuery` | `GET /api/leads/GetById?id=` |
| `GET` | `/api/v1/leads?query=&status=&page=` | `SearchLeadsQuery` | `POST /api/leads/Search` |
| `POST` | `/api/v1/leads` | `CreateLeadCommand` | `POST /api/leads/Create` |
| `PUT` | `/api/v1/leads/{id}` | `UpdateLeadCommand` | `PUT /api/leads/Update` |
| `DELETE` | `/api/v1/leads/{id}` | `DeleteLeadCommand` | `DELETE /api/leads/Delete?id=` |
| `GET` | `/api/v1/listings/{id}` | `GetListingQuery` | `GET /api/listings/GetById?id=` |
| `GET` | `/api/v1/listings?query=&page=` | `SearchListingsQuery` | `POST /api/listings/Search` |
| `POST` | `/api/v1/listings` | `CreateListingCommand` | `POST /api/listings/Create` |
| `PUT` | `/api/v1/listings/{id}` | `UpdateListingCommand` | `PUT /api/listings/Update` |
| `DELETE` | `/api/v1/listings/{id}` | `DeleteListingCommand` | `DELETE /api/listings/Delete?id=` |
| `GET` | `/health` | — | None |

**Rate limiting:** All endpoints are subject to a 1 request / 2 seconds sliding-window rate limiter per user (matches legacy `ThrottleAttribute`).

**SignalR hub:** `wss://localhost:7001/notifications` — same hub API as legacy SignalR 2.4.1 client.

---

## 11. Testing

### Unit tests — `Gabriels.CRM.Application.Tests`

```bash
dotnet test tests/Gabriels.CRM.Application.Tests
```

| Test class | Coverage |
|---|---|
| `ValidationBehaviorTests` | Validator runs, exception on failure, passthrough with no validators |
| `CreateContactCommandHandlerTests` | Success path, field mapping verified |
| `GetContactQueryHandlerTests` | Found / not found paths |
| `DeleteContactCommandHandlerTests` | Delete success, NotFoundException on missing |
| `CreateLeadCommandHandlerTests` | Success path, field mapping verified |

### Integration tests — `Gabriels.CRM.Integration.Tests`

```bash
dotnet test tests/Gabriels.CRM.Integration.Tests
```

Uses Testcontainers to spin up a real SQL Server instance. No mocks.

| Test class | Coverage |
|---|---|
| `ContactRepositoryTests` | Create + GetById, soft delete, stored procedures |

### Architecture tests — `Gabriels.CRM.Architecture.Tests`

```bash
dotnet test tests/Gabriels.CRM.Architecture.Tests
```

Enforced rules (all 8 passing):

| Rule |
|---|
| Domain must not depend on Application |
| Domain must not depend on Infrastructure |
| Application must not depend on Infrastructure |
| Application must not depend on API |
| Infrastructure must not depend on Application |
| Infrastructure must not depend on API |
| Domain entities must be in the Domain namespace |
| Handlers must be in Application.Commands or Application.Queries |

### Full test run

```bash
dotnet test                    # all test projects
dotnet test --logger trx       # TRX output for CI
dotnet test --collect "XPlat Code Coverage"  # coverage
```

---

## 12. Critical Bug Fixes Made During Migration

The following pre-existing bugs were found and fixed as part of this migration. They existed silently in the .NET Framework 4.8 codebase.

### Bug 1: Infinite cache (high severity)

**Legacy code:** `HttpRuntime.Cache.Insert(key, value)` — no expiration parameter.
**Effect:** Cache entries lived for the lifetime of the application pool. Stale contact/lead data, stale validation rules, stale user configs — never expired. Caused subtle data inconsistency on long-running IIS instances.
**Fix:** All HybridCache entries now have explicit TTL (5–60 min depending on data type). Cache TTLs are enforced by `CachingBehavior` using the `ICacheable.CacheDuration` property.

### Bug 2: `HttpContext.Current` in async code (medium severity)

**Legacy code:** `DynamicDataProviderFactory` and several BL classes captured `HttpContext.Current` in synchronous methods but the value was `null` when the code resumed after an `await` on a different thread pool thread.
**Effect:** `NullReferenceException` on session/cookie access in async code paths. Intermittent and hard to reproduce.
**Fix:** `IHttpContextAccessor` captures a reference to the `HttpContext` at the start of each request and stores it safely. Accessing `.HttpContext` after `await` is safe because the reference is to the context object, not re-resolved from a thread-static field.

### Bug 3: InProc session lost on recycle (medium severity)

**Legacy code:** `web.config`: `<sessionState mode="InProc">`.
**Effect:** Any IIS application pool recycle (scheduled or due to memory pressure) destroyed all user sessions, logging every active user out.
**Fix:** Redis-backed `IDistributedSession` — sessions survive restarts, load balancer nodes, and IIS recycling.

### Bug 4: Architecture violation — Application imported Infrastructure (medium severity)

**Legacy code:** `IDbTransactionScope` was defined in `Application.Behaviors`. `Infrastructure` depended on `Application` to implement it.
**Effect:** Circular conceptual dependency — Infrastructure (low-level) knew about Application (high-level). Made it impossible to test Application in isolation.
**Fix:** `IDbTransactionScope` and `ITransactional` moved to `Domain.Interfaces` — the only layer both Application and Infrastructure can reference without circularity. Enforced by architecture tests.

### Bug 5: EWS SDK deprecated (low severity, high risk)

**Legacy code:** `Microsoft.Exchange.WebServices 2.2` — Microsoft deprecated this library and stopped updates in 2018. No security patches since then.
**Effect:** No functional regression yet, but any EWS API change or OAuth enforcement by Microsoft would silently break Exchange sync.
**Fix:** Fully migrated to Microsoft.Graph SDK 5.x using OAuth 2.0 client credentials flow. Delta queries replace polling-based sync for efficiency.
