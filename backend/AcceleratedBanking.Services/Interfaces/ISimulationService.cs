namespace AcceleratedBanking.Services.Interfaces;

using AcceleratedBanking.Services.DTOs;

/// <summary>
/// Interface for the simulation service.
/// </summary>
public interface ISimulationService
{
    /// <summary>
    /// Runs a simulation based on the provided request data.
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    SimulationResultDto Run(SimulationRequestDto request);
}