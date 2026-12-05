using ApplicationMesApi.Models.Dtos;
using ApplicationMesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationMesApi.Controllers;

[ApiController]
[Route("api/wip")]
[Produces("application/json")]
public sealed class WipController : ControllerBase
{
    private readonly IWipService _wipService;

    public WipController(IWipService wipService)
    {
        _wipService = wipService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WipDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<WipDto>>> GetAll(
        [FromQuery] bool includeDisabled = true,
        CancellationToken cancellationToken = default)
    {
        var wips = await _wipService.GetAllAsync(includeDisabled, cancellationToken);
        return Ok(wips);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(WipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WipDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var wip = await _wipService.GetByIdAsync(id, cancellationToken);
        return Ok(wip);
    }

    [HttpPost]
    [ProducesResponseType(typeof(WipDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WipDto>> Create(WipRequest request, CancellationToken cancellationToken)
    {
        var wip = await _wipService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = wip.Id }, wip);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(WipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WipDto>> Update(int id, WipRequest request, CancellationToken cancellationToken)
    {
        var wip = await _wipService.UpdateAsync(id, request, cancellationToken);
        return Ok(wip);
    }

    [HttpPatch("{id:int}/enabled")]
    [ProducesResponseType(typeof(WipDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WipDto>> SetEnabled(int id, SetEnabledRequest request, CancellationToken cancellationToken)
    {
        var wip = await _wipService.SetEnabledAsync(id, request.Enabled, cancellationToken);
        return Ok(wip);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _wipService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("{id:int}/materials")]
    [ProducesResponseType(typeof(IReadOnlyList<WipMaterialDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<WipMaterialDto>>> GetMaterials(int id, CancellationToken cancellationToken)
    {
        var materials = await _wipService.GetMaterialsAsync(id, cancellationToken);
        return Ok(materials);
    }

    [HttpPost("{id:int}/materials")]
    [ProducesResponseType(typeof(WipMaterialDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<WipMaterialDto>> AssignMaterial(int id, AssignMaterialRequest request, CancellationToken cancellationToken)
    {
        var assignment = await _wipService.AssignMaterialAsync(id, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, assignment);
    }

    [HttpDelete("{id:int}/materials/{assignmentId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMaterial(int id, int assignmentId, CancellationToken cancellationToken)
    {
        await _wipService.RemoveMaterialAsync(id, assignmentId, cancellationToken);
        return NoContent();
    }
}
