namespace Gabriels.CRM.Domain.Entities.Account.AdminTool;

public class MLSInfo
{
    public string? UserName { get; set; }
    public string? UserPhone { get; set; }
    public string? UserEmail { get; set; }
    public Mls? Mls { get; set; }
    public string? AdditionalInformation { get; set; }
    public bool Active { get; set; }
}

public class Mls
{
    public int IdMls { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? GeneralServiceArea { get; set; }
    public bool IsUserCurrentMember { get; set; }
}

public class MlsList
{
    public int totalCount { get; set; }
    public List<MLSResult> mlsResult { get; set; } = [];
}

public class MLSResult
{
    public int IdAccountGroup { get; set; }
    public int IdWebsite { get; set; }
    public int IdMls { get; set; }
    public string? Name { get; set; }
    public string? DisplayName { get; set; }
    public string? Active { get; set; }
    public int IdStatus { get; set; }
    public string? MLSApproval { get; set; }
    public string? DataStatus { get; set; }
    public string? AggrementDocumentUrl { get; set; }
    public DateTime UpdatedDate { get; set; }
    public string? UpdatedName { get; set; }
    public string? UpdatedEmail { get; set; }
    public string? IdOfficeList { get; set; }
    public string? IdAgentsList { get; set; }
    public string? IdListingsList { get; set; }
    public string? WebsiteName { get; set; }
}

public class MLSId
{
    public int[] MLSIds { get; set; } = [];
}

public class MLSStatus
{
    public int IdStatus { get; set; }
    public string StatusName { get; set; } = string.Empty;
}
