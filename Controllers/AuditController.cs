using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using gerenciador_projetos.Services;

namespace gerenciador_projetos.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Editor")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<dynamic>>> GetAll()
    {
        var auditLogs = await _auditService.GetAllAsync();
        return Ok(auditLogs);
    }
}
