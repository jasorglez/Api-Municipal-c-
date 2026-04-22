using Microsoft.AspNetCore.Mvc;
using MunicipalIncidentReporting.Api.DTOs;
using MunicipalIncidentReporting.Api.Services;

namespace MunicipalIncidentReporting.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class CitizenReportsController : ControllerBase
{
    private readonly ICitizenReportService _citizenReportService;

    public CitizenReportsController(ICitizenReportService citizenReportService)
    {
        _citizenReportService = citizenReportService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CitizenReportResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CitizenReportResponse>>> Get(
        [FromQuery] CitizenReportFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var response = await _citizenReportService.GetFilteredAsync(filter, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CitizenReportResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<CitizenReportResponse>> Create(
        [FromBody] CreateCitizenReportRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _citizenReportService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CitizenReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CitizenReportResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var response = await _citizenReportService.GetByIdAsync(id, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(CitizenReportResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CitizenReportResponse>> UpdateStatus(
        int id,
        [FromBody] UpdateReportStatusRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _citizenReportService.UpdateStatusAsync(id, request, cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }
}
