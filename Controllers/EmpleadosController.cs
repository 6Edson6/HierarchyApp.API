using HierarchyApp.API.Models;
using HierarchyApp.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HierarchyApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly IEmpleadoService _service;

    public EmpleadosController(IEmpleadoService service) => _service = service;

    // GET api/empleados/hierarchy
    [HttpGet("hierarchy")]
    public async Task<IActionResult> GetHierarchy()
    {
        var data = await _service.GetHierarchyAsync();
        return Ok(data);
    }

    // GET api/empleados
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _service.GetAllAsync();
        return Ok(data);
    }

    // GET api/empleados/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _service.GetByIdAsync(id);
        if (item is null) return NotFound();
        return Ok(item);
    }

    // POST api/empleados
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] EmpleadoRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var newId = await _service.InsertAsync(request);
        return Ok(new { id = newId });
    }

    // PUT api/empleados/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] EmpleadoRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _service.UpdateAsync(id, request);
        return NoContent();
    }

    // DELETE api/empleados/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
