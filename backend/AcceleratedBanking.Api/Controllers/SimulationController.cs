namespace AcceleratedBanking.Api.Controllers;

using AcceleratedBanking.Services.DTOs;
using AcceleratedBanking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Provides endpoints for managing and executing simulations.
/// </summary>
/// <remarks>This controller handles simulation-related operations, such as running a simulation based on the
/// provided input data. It acts as an API layer for interacting with the underlying simulation service.</remarks>
[ApiController]
[Route("api/[controller]")]
public class SimulationController(ISimulationService sim) : ControllerBase
{
    /// <summary>
    /// Represents the simulation service used to perform simulation-related operations.
    /// </summary>
    /// <remarks>This field is read-only and is intended to store a reference to an implementation of the 
    /// <see cref="ISimulationService"/> interface. It is used internally to manage simulation logic.</remarks>
    private readonly ISimulationService _sim = sim;

    /// <summary>
    /// Executes a simulation based on the provided request data.
    /// </summary>
    /// <param name="request">The simulation request containing the input parameters required to run the simulation. Cannot be null.</param>
    /// <returns>An <see cref="ActionResult{T}"/> containing a <see cref="SimulationResultDto"/> with the results of the
    /// simulation.</returns>
    [HttpPost("run")]
    public ActionResult<SimulationResultDto> Run([FromBody] SimulationRequestDto request)
    {
        SimulationResultDto result = _sim.Run(request);
        return Ok(result);
    }
}