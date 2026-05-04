using ContactService.Core.Enums;
using ContactService.Core.Models;

namespace ContactService.Core.Interfaces;

public interface IJobRequisitionContactRepository
{
    Task<IEnumerable<JobRequisitionContact>> GetByJobRequisitionIdAsync(Guid jobRequisitionId, string userId);
    Task<JobRequisitionContact?> GetByIdAsync(Guid id, string userId);
    Task<JobRequisitionContact> CreateAsync(JobRequisitionContact jobRequisitionContact);
    Task<JobRequisitionContact?> UpdateRoleAsync(Guid id, string userId, ContactRoleType roleType);
    Task<bool> DeleteAsync(Guid id, string userId);
    Task<bool> ExistsAsync(Guid jobRequisitionId, Guid contactId, ContactRoleType roleType);
}
