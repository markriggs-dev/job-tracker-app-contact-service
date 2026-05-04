using ContactService.Core.DTOs;
using ContactService.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContactService.Api.Controllers;

[ApiController]
[Route("api/jobs/{jobRequisitionId:guid}/contacts")]
[Authorize]
public class JobRequisitionContactsController : ControllerBase
{
    private readonly ContactManagementService _service;
    private readonly ILogger<JobRequisitionContactsController> _logger;

    public JobRequisitionContactsController(
        ContactManagementService service,
        ILogger<JobRequisitionContactsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User ID not found in token");
    }

    // GET /api/jobs/{jobRequisitionId}/contacts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobRequisitionContactResponse>>> GetAll(
        Guid jobRequisitionId)
    {
        var userId = GetUserId();
        var results = await _service.GetContactsForJobAsync(jobRequisitionId, userId);
        return Ok(results);
    }

    // POST /api/jobs/{jobRequisitionId}/contacts
    // Links an existing contact to a job requisition
    [HttpPost]
    public async Task<ActionResult<JobRequisitionContactResponse>> AddContact(
        Guid jobRequisitionId,
        [FromBody] AddContactToJobRequest request)
    {
        var userId = GetUserId();
        var result = await _service.AddContactToJobAsync(jobRequisitionId, userId, request);

        if (result is null)
            return BadRequest("Contact not found or association already exists.");

        return Ok(result);
    }

    // POST /api/jobs/{jobRequisitionId}/contacts/new
    // Creates a new contact and links them to a job requisition in one step
    [HttpPost("new")]
    public async Task<ActionResult<JobRequisitionContactResponse>> CreateAndAddContact(
        Guid jobRequisitionId,
        [FromBody] CreateAndAddContactRequest request)
    {
        var userId = GetUserId();
        var result = await _service.CreateAndAddContactToJobAsync(jobRequisitionId, userId, request);

        if (result is null)
            return BadRequest("Failed to create and add contact.");

        return Ok(result);
    }

    // PATCH /api/jobs/{jobRequisitionId}/contacts/{id}
    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<JobRequisitionContactResponse>> UpdateContact(
        Guid jobRequisitionId,
        Guid id,
        [FromBody] UpdateJobRequisitionContactRequest request)
    {
        var userId = GetUserId();
        var result = await _service.UpdateJobRequisitionContactAsync(id, userId, request);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    // DELETE /api/jobs/{jobRequisitionId}/contacts/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> RemoveContact(
        Guid jobRequisitionId,
        Guid id)
    {
        var userId = GetUserId();
        var deleted = await _service.RemoveContactFromJobAsync(id, userId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
