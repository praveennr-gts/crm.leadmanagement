namespace Gabriels.CRM.Domain.Entities.Leads;

public class MassEmailStats
{
    public int IdCampaign { get; set; }
    public int TotalSent { get; set; }
    public int TotalOpened { get; set; }
    public int TotalClicked { get; set; }
    public int TotalBounced { get; set; }
    public int TotalUnsubscribed { get; set; }
    public decimal OpenRate { get; set; }
    public decimal ClickRate { get; set; }
}

public class MassEmailClickStats
{
    public string Url { get; set; } = string.Empty;
    public int Clicks { get; set; }
    public int UniqueClicks { get; set; }
}

public class MassEmailContactStats
{
    public int IdContact { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Opened { get; set; }
    public bool Clicked { get; set; }
    public bool Bounced { get; set; }
    public bool Unsubscribed { get; set; }
}

public class ActivityTicker
{
    public string Type { get; set; } = string.Empty;
    public int Count { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class AeProjectConfig
{
    public int IdProject { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? ConfigJson { get; set; }
}

public class LocationSuggestItem
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? State { get; set; }
    public string? Country { get; set; }
}

public class RegionWithCount
{
    public int IdRegion { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TagCount
{
    public string Tag { get; set; } = string.Empty;
    public int Count { get; set; }
}
