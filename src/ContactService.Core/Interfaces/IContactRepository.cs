using ContactService.Core.Models;

namespace ContactService.Core.Interfaces;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id, string userId);
    Task<IEnumerable<Contact>> GetAllByUserAsync(string userId);
    Task<IEnumerable<Contact>> SearchAsync(string userId, string? keyword);
    Task<Contact> CreateAsync(Contact contact);
    Task<Contact> UpdateAsync(Contact contact);
    Task<bool> DeleteAsync(Guid id, string userId);
}
