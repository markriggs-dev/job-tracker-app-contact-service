using ContactService.Core.Enums;

namespace ContactService.Core.DTOs;

public record CreateContactRequest(
    string Name,
    string? Email,
    string? LinkedInUrl,
    string? AgencyName
);

public record UpdateContactRequest(
    string Name,
    string? Email,
    string? LinkedInUrl,
    string? AgencyName
);

public record AddContactToJobRequest(
    Guid ContactId,
    ContactRoleType RoleType
);

public record UpdateJobRequisitionContactRequest(
    ContactRoleType RoleType
);

public record CreateAndAddContactRequest(
    string Name,
    string? Email,
    string? LinkedInUrl,
    string? AgencyName,
    ContactRoleType RoleType
);

public record ContactResponse(
    Guid Id,
    string Name,
    string? Email,
    string? LinkedInUrl,
    string? AgencyName,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public record JobRequisitionContactResponse(
    Guid Id,
    Guid JobRequisitionId,
    Guid ContactId,
    string ContactName,
    string? Email,
    string? LinkedInUrl,
    string? AgencyName,
    ContactRoleType RoleType,
    string RoleTypeDisplay,
    DateTimeOffset CreatedAt
);
