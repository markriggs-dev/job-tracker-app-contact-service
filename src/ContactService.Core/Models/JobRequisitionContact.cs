using ContactService.Core.Enums;

namespace ContactService.Core.Models;

public class JobRequisitionContact
{
    public Guid Id { get; set; }
    public Guid JobRequisitionId { get; set; }
    public Guid ContactId { get; set; }
    public ContactRoleType RoleType { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public Contact Contact { get; set; } = null!;
}
