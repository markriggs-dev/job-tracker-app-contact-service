using ContactService.Core.DTOs;
using ContactService.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ContactService.Api.Controllers;

[ApiController]
[Route("api/contacts")]
[Authorize]
public class ContactsController : ControllerBase
{
    private readonly ContactManagementService _service;
    private readonly ILogger<ContactsController> _logger;

    public ContactsController(
        ContactManagementService service,
        ILogger<ContactsController> logger)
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

    // GET /api/contacts
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContactResponse>>> GetAll()
    {
        var userId = GetUserId();
        var results = await _service.GetAllContactsAsync(userId);
        return Ok(results);
    }

    // GET /api/contacts/search?keyword=marcus
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<ContactResponse>>> Search(
        [FromQuery] string? keyword)
    {
        var userId = GetUserId();
        var results = await _service.SearchContactsAsync(userId, keyword);
        return Ok(results);
    }

    // GET /api/contacts/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ContactResponse>> GetById(Guid id)
    {
        var userId = GetUserId();
        var result = await _service.GetContactByIdAsync(id, userId);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    // POST /api/contacts
    [HttpPost]
    public async Task<ActionResult<ContactResponse>> Create(
        [FromBody] CreateContactRequest request)
    {
        var userId = GetUserId();
        var result = await _service.CreateContactAsync(userId, request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    // PUT /api/contacts/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ContactResponse>> Update(
        Guid id,
        [FromBody] UpdateContactRequest request)
    {
        var userId = GetUserId();
        var result = await _service.UpdateContactAsync(id, userId, request);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    // DELETE /api/contacts/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetUserId();
        var deleted = await _service.DeleteContactAsync(id, userId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
