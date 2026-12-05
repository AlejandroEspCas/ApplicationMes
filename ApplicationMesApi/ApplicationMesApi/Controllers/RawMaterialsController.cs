using ApplicationMesApi.Models.Dtos;
using ApplicationMesApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationMesApi.Controllers;

[ApiController]
[Route("api/rawmaterials")]
[Produces("application/json")]
public sealed class RawMaterialsController : ControllerBase
{
    private readonly IRawMaterialService _rawMaterialService;

    public RawMaterialsController(IRawMaterialService rawMaterialService)
    {
        _rawMaterialService = rawMaterialService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RawMaterialDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RawMaterialDto>>> GetAll(
        [FromQuery] bool includeDisabled = true,
        CancellationToken cancellationToken = default)
    {
        var materials = await _rawMaterialService.GetAllAsync(includeDisabled, cancellationToken);
        return Ok(materials);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RawMaterialDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RawMaterialDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var material = await _rawMaterialService.GetByIdAsync(id, cancellationToken);
        return Ok(material);
    }

    [HttpPost]
    [ProducesResponseType(typeof(RawMaterialDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RawMaterialDto>> Create(RawMaterialRequest request, CancellationToken cancellationToken)
    {
        var material = await _rawMaterialService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = material.Id }, material);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(RawMaterialDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RawMaterialDto>> Update(int id, RawMaterialRequest request, CancellationToken cancellationToken)
    {
        var material = await _rawMaterialService.UpdateAsync(id, request, cancellationToken);
        return Ok(material);
    }

    [HttpPatch("{id:int}/enabled")]
    [ProducesResponseType(typeof(RawMaterialDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RawMaterialDto>> SetEnabled(int id, SetEnabledRequest request, CancellationToken cancellationToken)
    {
        var material = await _rawMaterialService.SetEnabledAsync(id, request.Enabled, cancellationToken);
        return Ok(material);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _rawMaterialService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
