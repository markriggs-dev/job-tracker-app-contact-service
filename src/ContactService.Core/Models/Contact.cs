using ContactService.Core.Enums;

namespace ContactService.Core.Models;

public class Contact
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? AgencyName { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public bool IsDeleted { get; set; } = false;

    // Navigation property
    public ICollection<JobRequisitionContact> JobRequisitionContacts { get; set; } = new List<JobRequisitionContact>();
}
