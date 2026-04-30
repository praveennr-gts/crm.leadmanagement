using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.Mapping;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true)
    .AddEnvironmentVariables()
    .Build();

var esUri = config["Elasticsearch:Uri"]
    ?? throw new InvalidOperationException(
        "Elasticsearch:Uri is not configured. " +
        "Set it via appsettings.json or the Elasticsearch__Uri environment variable.");

var indexPrefix = config["Elasticsearch:IndexPrefix"] ?? "crm";

Console.WriteLine($"Elasticsearch: {esUri}  prefix: {indexPrefix}");

var settings = new ElasticsearchClientSettings(new Uri(esUri))
    .DefaultIndex($"{indexPrefix}_contacts");

var client = new ElasticsearchClient(settings);

// Verify connectivity
var pingResponse = await client.PingAsync();
if (!pingResponse.IsValidResponse)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Error.WriteLine($"Cannot connect to Elasticsearch at {esUri}");
    Console.ResetColor();
    return 1;
}
Console.WriteLine("Connected to Elasticsearch.");

var errors = new List<string>();

await SetupIndexAsync($"{indexPrefix}_contacts", ContactMappings(), errors);
await SetupIndexAsync($"{indexPrefix}_agents",   AgentMappings(),   errors);
await SetupIndexAsync($"{indexPrefix}_listings",  ListingMappings(), errors);

if (errors.Count > 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    foreach (var e in errors) Console.Error.WriteLine(e);
    Console.ResetColor();
    return 1;
}

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("All Elasticsearch indices are configured.");
Console.ResetColor();
return 0;

// ── helpers ────────────────────────────────────────────────────────────────

async Task SetupIndexAsync(string indexName, TypeMapping mapping, List<string> errs)
{
    var existsResponse = await client.Indices.ExistsAsync(indexName);

    if (existsResponse.Exists)
    {
        // Update existing mappings (additive — safe for running repeatedly)
        var putResponse = await client.Indices.PutMappingAsync(indexName, r => r
            .Properties(mapping.Properties));

        if (!putResponse.IsValidResponse)
        {
            errs.Add($"[{indexName}] Put mapping failed: {putResponse.ElasticsearchServerError?.Error?.Reason}");
            return;
        }
        Console.WriteLine($"  [OK] {indexName} — mappings updated");
        return;
    }

    // Create new index with settings + mappings
    var createResponse = await client.Indices.CreateAsync(indexName, r => r
        .Settings(s => s
            .NumberOfShards(1)
            .NumberOfReplicas(1)
            .Analysis(a => a
                .Analyzers(an => an
                    .Custom("crm_text", c => c
                        .Tokenizer("standard")
                        .Filter(["lowercase", "asciifolding"])))))
        .Mappings(m => m.Properties(mapping.Properties)));

    if (!createResponse.IsValidResponse)
    {
        errs.Add($"[{indexName}] Create failed: {createResponse.ElasticsearchServerError?.Error?.Reason}");
        return;
    }
    Console.WriteLine($"  [OK] {indexName} — created");
}

static TypeMapping ContactMappings() => new()
{
    Properties = new Properties
    {
        ["idContact"]    = new IntegerNumberProperty(),
        ["idWebsite"]    = new IntegerNumberProperty(),
        ["idContext"]    = new IntegerNumberProperty(),
        ["idAgent"]      = new IntegerNumberProperty(),
        ["firstName"]    = new TextProperty { Analyzer = "crm_text", Fields = new Properties { ["keyword"] = new KeywordProperty() } },
        ["lastName"]     = new TextProperty { Analyzer = "crm_text", Fields = new Properties { ["keyword"] = new KeywordProperty() } },
        ["email"]        = new KeywordProperty { IgnoreAbove = 256 },
        ["phone"]        = new KeywordProperty { IgnoreAbove = 50 },
        ["mobilePhone"]  = new KeywordProperty { IgnoreAbove = 50 },
        ["address"]      = new TextProperty { Analyzer = "crm_text" },
        ["city"]         = new KeywordProperty { Fields = new Properties { ["text"] = new TextProperty { Analyzer = "crm_text" } } },
        ["state"]        = new KeywordProperty(),
        ["zip"]          = new KeywordProperty(),
        ["country"]      = new KeywordProperty(),
        ["source"]       = new KeywordProperty(),
        ["status"]       = new KeywordProperty(),
        ["type"]         = new KeywordProperty(),
        ["isDeleted"]    = new BooleanProperty(),
        ["createdAt"]    = new DateProperty { Format = "strict_date_optional_time" },
        ["updatedAt"]    = new DateProperty { Format = "strict_date_optional_time" }
    }
};

static TypeMapping AgentMappings() => new()
{
    Properties = new Properties
    {
        ["idAgent"]      = new IntegerNumberProperty(),
        ["idWebsite"]    = new IntegerNumberProperty(),
        ["firstName"]    = new TextProperty { Analyzer = "crm_text", Fields = new Properties { ["keyword"] = new KeywordProperty() } },
        ["lastName"]     = new TextProperty { Analyzer = "crm_text", Fields = new Properties { ["keyword"] = new KeywordProperty() } },
        ["email"]        = new KeywordProperty { IgnoreAbove = 256 },
        ["phone"]        = new KeywordProperty { IgnoreAbove = 50 },
        ["title"]        = new TextProperty { Analyzer = "crm_text" },
        ["bio"]          = new TextProperty { Analyzer = "crm_text" },
        ["isActive"]     = new BooleanProperty()
    }
};

static TypeMapping ListingMappings() => new()
{
    Properties = new Properties
    {
        ["idListing"]    = new IntegerNumberProperty(),
        ["idWebsite"]    = new IntegerNumberProperty(),
        ["idAgent"]      = new IntegerNumberProperty(),
        ["mlsNumber"]    = new KeywordProperty(),
        ["address"]      = new TextProperty { Analyzer = "crm_text" },
        ["city"]         = new KeywordProperty { Fields = new Properties { ["text"] = new TextProperty { Analyzer = "crm_text" } } },
        ["state"]        = new KeywordProperty(),
        ["zip"]          = new KeywordProperty(),
        ["listPrice"]    = new DoubleNumberProperty(),
        ["soldPrice"]    = new DoubleNumberProperty(),
        ["bedrooms"]     = new IntegerNumberProperty(),
        ["bathrooms"]    = new DoubleNumberProperty(),
        ["sqFt"]         = new IntegerNumberProperty(),
        ["propertyType"] = new KeywordProperty(),
        ["status"]       = new KeywordProperty(),
        ["channel"]      = new KeywordProperty(),
        ["listDate"]     = new DateProperty { Format = "strict_date_optional_time" },
        ["soldDate"]     = new DateProperty { Format = "strict_date_optional_time" },
        ["createdAt"]    = new DateProperty { Format = "strict_date_optional_time" }
    }
};
