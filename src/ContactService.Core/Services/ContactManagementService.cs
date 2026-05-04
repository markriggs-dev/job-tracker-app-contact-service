using ContactService.Core.DTOs;
using ContactService.Core.Enums;
using ContactService.Core.Interfaces;
using ContactService.Core.Models;

namespace ContactService.Core.Services;

public class ContactManagementService
{
    private readonly IContactRepository _contactRepository;
    private readonly IJobRequisitionContactRepository _jobRequisitionContactRepository;

    public ContactManagementService(
        IContactRepository contactRepository,
        IJobRequisitionContactRepository jobRequisitionContactRepository)
    {
        _contactRepository = contactRepository;
        _jobRequisitionContactRepository = jobRequisitionContactRepository;
    }

    // Contact CRUD
    public async Task<IEnumerable<ContactResponse>> GetAllContactsAsync(string userId)
    {
        var contacts = await _contactRepository.GetAllByUserAsync(userId);
        return contacts.Select(MapToContactResponse);
    }

    public async Task<ContactResponse?> GetContactByIdAsync(Guid id, string userId)
    {
        var contact = await _contactRepository.GetByIdAsync(id, userId);
        return contact is null ? null : MapToContactResponse(contact);
    }

    public async Task<IEnumerable<ContactResponse>> SearchContactsAsync(string userId, string? keyword)
    {
        var contacts = await _contactRepository.SearchAsync(userId, keyword);
        return contacts.Select(MapToContactResponse);
    }

    public async Task<ContactResponse> CreateContactAsync(string userId, CreateContactRequest request)
    {
        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name,
            Email = request.Email,
            LinkedInUrl = request.LinkedInUrl,
            AgencyName = request.AgencyName,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var created = await _contactRepository.CreateAsync(contact);
        return MapToContactResponse(created);
    }

    public async Task<ContactResponse?> UpdateContactAsync(Guid id, string userId, UpdateContactRequest request)
    {
        var existing = await _contactRepository.GetByIdAsync(id, userId);
        if (existing is null) return null;

        existing.Name = request.Name;
        existing.Email = request.Email;
        existing.LinkedInUrl = request.LinkedInUrl;
        existing.AgencyName = request.AgencyName;
        existing.UpdatedAt = DateTimeOffset.UtcNow;

        var updated = await _contactRepository.UpdateAsync(existing);
        return MapToContactResponse(updated);
    }

    public async Task<bool> DeleteContactAsync(Guid id, string userId)
    {
        return await _contactRepository.DeleteAsync(id, userId);
    }

    // Job Requisition Contact associations
    public async Task<IEnumerable<JobRequisitionContactResponse>> GetContactsForJobAsync(
        Guid jobRequisitionId, string userId)
    {
        var associations = await _jobRequisitionContactRepository
            .GetByJobRequisitionIdAsync(jobRequisitionId, userId);
        return associations.Select(MapToJobRequisitionContactResponse);
    }

    public async Task<JobRequisitionContactResponse?> AddContactToJobAsync(
        Guid jobRequisitionId, string userId, AddContactToJobRequest request)
    {
        var contact = await _contactRepository.GetByIdAsync(request.ContactId, userId);
        if (contact is null) return null;

        var exists = await _jobRequisitionContactRepository.ExistsAsync(
            jobRequisitionId, request.ContactId, request.RoleType);
        if (exists) return null;

        var association = new JobRequisitionContact
        {
            Id = Guid.NewGuid(),
            JobRequisitionId = jobRequisitionId,
            ContactId = request.ContactId,
            RoleType = request.RoleType,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var created = await _jobRequisitionContactRepository.CreateAsync(association);
        created.Contact = contact;
        return MapToJobRequisitionContactResponse(created);
    }

    public async Task<JobRequisitionContactResponse?> CreateAndAddContactToJobAsync(
        Guid jobRequisitionId, string userId, CreateAndAddContactRequest request)
    {
        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name,
            Email = request.Email,
            LinkedInUrl = request.LinkedInUrl,
            AgencyName = request.AgencyName,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };

        var createdContact = await _contactRepository.CreateAsync(contact);

        var association = new JobRequisitionContact
        {
            Id = Guid.NewGuid(),
            JobRequisitionId = jobRequisitionId,
            ContactId = createdContact.Id,
            RoleType = request.RoleType,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var createdAssociation = await _jobRequisitionContactRepository.CreateAsync(association);
        createdAssociation.Contact = createdContact;
        return MapToJobRequisitionContactResponse(createdAssociation);
    }

    public async Task<JobRequisitionContactResponse?> UpdateJobRequisitionContactAsync(
        Guid id, string userId, UpdateJobRequisitionContactRequest request)
    {
        var updated = await _jobRequisitionContactRepository.UpdateRoleAsync(id, userId, request.RoleType);
        return updated is null ? null : MapToJobRequisitionContactResponse(updated);
    }

    public async Task<bool> RemoveContactFromJobAsync(Guid id, string userId)
    {
        return await _jobRequisitionContactRepository.DeleteAsync(id, userId);
    }

    // Mapping helpers
    private static string GetRoleTypeDisplay(ContactRoleType roleType) => roleType switch
    {
        ContactRoleType.AgencyRecruiter => "Agency Recruiter",
        ContactRoleType.AgencyAccountManager => "Agency Account Manager",
        ContactRoleType.CompanyRecruiter => "Company Recruiter",
        ContactRoleType.HiringManager => "Hiring Manager",
        ContactRoleType.NetworkContact => "Network Contact",
        _ => roleType.ToString()
    };

    private static ContactResponse MapToContactResponse(Contact contact) => new(
        contact.Id,
        contact.Name,
        contact.Email,
        contact.LinkedInUrl,
        contact.AgencyName,
        contact.CreatedAt,
        contact.UpdatedAt
    );

    private static JobRequisitionContactResponse MapToJobRequisitionContactResponse(
        JobRequisitionContact jrc) => new(
        jrc.Id,
        jrc.JobRequisitionId,
        jrc.ContactId,
        jrc.Contact.Name,
        jrc.Contact.Email,
        jrc.Contact.LinkedInUrl,
        jrc.Contact.AgencyName,
        jrc.RoleType,
        GetRoleTypeDisplay(jrc.RoleType),
        jrc.CreatedAt
    );
}
