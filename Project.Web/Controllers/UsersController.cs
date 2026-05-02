using Microsoft.AspNetCore.Mvc;
using Project.Core.Abstractions;
using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll()
    {
        return Ok(await service.GetAll());
    }

    [HttpGet("getById/{id:guid}")]
    public async Task<ActionResult<User>> GetById(Guid id)
    {
        var user = await service.GetBuId(id);
        if (user != null)
            return Ok(user);

        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<User>> Add([FromBody] UserAddDto dto)
    {
        return Ok(await service.Add(dto));
    }
}