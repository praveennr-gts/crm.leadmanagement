namespace Gabriels.CRM.Domain.Entities.ListingDocuments;

public class ListingDocument
{
    public int IdDocument { get; set; }
    public int IdListing { get; set; }
    public int IdDocumentType { get; set; }
    public string DocumentTypeName { get; set; } = default!;
    public string? Name { get; set; }
    public string? Url { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class ListingDocumentType
{
    public int IdDocumentType { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}

public class XpressDocsSession
{
    public string? RedirectUrl { get; set; }
    public string? SessionToken { get; set; }
}
