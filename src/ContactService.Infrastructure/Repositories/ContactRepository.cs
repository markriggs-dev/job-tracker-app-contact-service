using ContactService.Core.Interfaces;
using ContactService.Core.Models;
using ContactService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContactService.Infrastructure.Repositories;

public class ContactRepository : IContactRepository
{
    private readonly ContactServiceDbContext _context;

    public ContactRepository(ContactServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Contact?> GetByIdAsync(Guid id, string userId)
    {
        return await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task<IEnumerable<Contact>> GetAllByUserAsync(string userId)
    {
        return await _context.Contacts
            .Where(c => c.UserId == userId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<Contact>> SearchAsync(string userId, string? keyword)
    {
        var query = _context.Contacts.Where(c => c.UserId == userId);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var lower = keyword.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(lower) ||
                (c.Email != null && c.Email.ToLower().Contains(lower)) ||
                (c.AgencyName != null && c.AgencyName.ToLower().Contains(lower)));
        }

        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Contact> CreateAsync(Contact contact)
    {
        _context.Contacts.Add(contact);
        await _context.SaveChangesAsync();
        return contact;
    }

    public async Task<Contact> UpdateAsync(Contact contact)
    {
        contact.UpdatedAt = DateTimeOffset.UtcNow;
        _context.Contacts.Update(contact);
        await _context.SaveChangesAsync();
        return contact;
    }

    public async Task<bool> DeleteAsync(Guid id, string userId)
    {
        var existing = await _context.Contacts
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (existing is null) return false;

        existing.IsDeleted = true;
        existing.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}
