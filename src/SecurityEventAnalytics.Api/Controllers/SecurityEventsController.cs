using Microsoft.AspNetCore.Mvc;
using SecurityEventAnalytics.Api.Models;
using SecurityEventAnalytics.Api.Repositories;

namespace SecurityEventAnalytics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SecurityEventsController : ControllerBase
{
    private readonly ISecurityEventRepository repository;

    public SecurityEventsController(ISecurityEventRepository repository)
    {
        this.repository = repository;
    }

    [HttpGet]
    public ActionResult<IEnumerable<SecurityEvent>> GetAll() => Ok(repository.GetAll());

    [HttpGet("{id:guid}")]
    public ActionResult<SecurityEvent> GetSingle(Guid id)
    {
        var item = repository.GetSingle(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public ActionResult<SecurityEvent> Add(SecurityEvent securityEvent)
    {
        var created = repository.Add(securityEvent);
        return CreatedAtAction(nameof(GetSingle), new { id = created.Id }, created);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        if (repository.GetSingle(id) is null)
            return NotFound();

        repository.Delete(id);
        return NoContent();
    }
}
