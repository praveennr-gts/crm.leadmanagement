namespace Gabriels.CRM.Domain.Entities.Projects;

public class ProjectTask
{
    public int IdTask { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? IdListing { get; set; }
    public int? IdAssignee { get; set; }
    public string? AssigneeName { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class ProjectTaskDetail
{
    public int IdTask { get; set; }
    public string? Type { get; set; }
    public string? Status { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? IdListing { get; set; }
    public string? ListingAddress { get; set; }
    public int? IdAssignee { get; set; }
    public string? AssigneeName { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? MetadataJson { get; set; }
}

public class ProjectTransition
{
    public string TransitionName { get; set; } = default!;
    public string Label { get; set; } = default!;
    public string? TargetStatus { get; set; }
}

public class ProjectSubmission
{
    public int IdSubmission { get; set; }
    public int IdTask { get; set; }
    public string? FileUrl { get; set; }
    public string? Notes { get; set; }
    public DateTime SubmittedDate { get; set; }
}

public class AqTaskDocument
{
    public int IdDocument { get; set; }
    public string? FileUrl { get; set; }
    public string? Name { get; set; }
}

public class PmpPackage
{
    public int IdPackage { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
}

public class PmpExtraOption
{
    public int IdOption { get; set; }
    public string Name { get; set; } = default!;
    public decimal? Price { get; set; }
}

public class PmpDesigner
{
    public int IdDesigner { get; set; }
    public string Name { get; set; } = default!;
    public int? AvailabilityStatus { get; set; }
}

public class PmpAvailabilityStatus
{
    public int IdStatus { get; set; }
    public string Name { get; set; } = default!;
}

public class PmpService
{
    public int IdService { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
}

public class AssistantUser
{
    public int IdAppUser { get; set; }
    public string Name { get; set; } = default!;
    public string? Email { get; set; }
    public bool IsAvailable { get; set; }
}

public class AssistantAvailabilitySlot
{
    public int IdAvailability { get; set; }
    public int IdAppUser { get; set; }
    public string AssistantName { get; set; } = default!;
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public string? Notes { get; set; }
}

public class TaskPropertyWebsiteDomain
{
    public int IdTask { get; set; }
    public string? Domain { get; set; }
}
