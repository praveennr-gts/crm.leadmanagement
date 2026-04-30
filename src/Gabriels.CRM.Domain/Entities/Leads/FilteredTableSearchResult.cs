namespace Gabriels.CRM.Domain.Entities.Leads;

public class FilteredTableSearchResult
{
    public IEnumerable<LeadReferral> Data { get; set; } = [];
    public int TotalResults { get; set; }
}
