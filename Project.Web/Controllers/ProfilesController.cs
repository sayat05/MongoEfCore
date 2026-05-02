using Microsoft.AspNetCore.Mvc;
using Project.Core.Abstractions;
using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Web.Controllers;


[ApiController]
[Route("[controller]")]
public class ProfilesController(IProfileService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Profile>>> GetAll()
    {
        return Ok(await service.GetAll());
    }
    
    [HttpPost]
    public async Task<ActionResult<Profile>> Add([FromBody] ProfileAddDto dto)
    {
        return Ok(await service.Add(dto));
    }
}