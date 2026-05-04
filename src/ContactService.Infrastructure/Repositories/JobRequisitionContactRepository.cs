using ContactService.Core.Enums;
using ContactService.Core.Interfaces;
using ContactService.Core.Models;
using ContactService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactService.Infrastructure.Repositories;

public class JobRequisitionContactRepository : IJobRequisitionContactRepository
{
    private readonly ContactServiceDbContext _context;

    public JobRequisitionContactRepository(ContactServiceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<JobRequisitionContact>> GetByJobRequisitionIdAsync(
        Guid jobRequisitionId, string userId)
    {
        return await _context.JobRequisitionContacts
            .Include(jrc => jrc.Contact)
            .Where(jrc =>
                jrc.JobRequisitionId == jobRequisitionId &&
                jrc.Contact.UserId == userId)
            .OrderBy(jrc => jrc.RoleType)
            .ThenBy(jrc => jrc.Contact.Name)
            .ToListAsync();
    }

    public async Task<JobRequisitionContact?> GetByIdAsync(Guid id, string userId)
    {
        return await _context.JobRequisitionContacts
            .Include(jrc => jrc.Contact)
            .FirstOrDefaultAsync(jrc =>
                jrc.Id == id &&
                jrc.Contact.UserId == userId);
    }

    public async Task<JobRequisitionContact> CreateAsync(JobRequisitionContact jobRequisitionContact)
    {
        _context.JobRequisitionContacts.Add(jobRequisitionContact);
        await _context.SaveChangesAsync();
        return jobRequisitionContact;
    }

    public async Task<JobRequisitionContact?> UpdateRoleAsync(Guid id, string userId, ContactRoleType roleType)
    {
        var existing = await _context.JobRequisitionContacts
            .Include(jrc => jrc.Contact)
            .FirstOrDefaultAsync(jrc =>
                jrc.Id == id &&
                jrc.Contact.UserId == userId);

        if (existing is null) return null;

        existing.RoleType = roleType;
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id, string userId)
    {
        var existing = await _context.JobRequisitionContacts
            .Include(jrc => jrc.Contact)
            .FirstOrDefaultAsync(jrc =>
                jrc.Id == id &&
                jrc.Contact.UserId == userId);

        if (existing is null) return false;

        _context.JobRequisitionContacts.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(
        Guid jobRequisitionId, Guid contactId, ContactRoleType roleType)
    {
        return await _context.JobRequisitionContacts
            .AnyAsync(jrc =>
                jrc.JobRequisitionId == jobRequisitionId &&
                jrc.ContactId == contactId &&
                jrc.RoleType == roleType);
    }
}
