using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Application.Services;

public class ShiftService : IShiftService
{
    private readonly ITeamRepository _teamRepository;

    public ShiftService(ITeamRepository teamRepository)
    {
        _teamRepository = teamRepository;
    }

    public async Task<ShiftType> GetCurrentShiftAsync()
    {
        var currentHour = DateTime.UtcNow.Hour;
        
        return currentHour switch
        {
            >= 0 and < 8 => ShiftType.Morning,
            >= 8 and < 16 => ShiftType.Day,
            >= 16 and < 24 => ShiftType.Night,
            _ => ShiftType.Day
        };
    }

    public async Task<IEnumerable<Team>> GetActiveTeamsAsync()
    {
        var currentShift = await GetCurrentShiftAsync();
        var teams = await _teamRepository.GetByShiftAsync(currentShift);
        
        return teams.Where(t => t.IsActive);
    }

    public async Task EndShiftAsync(ShiftType shift)
    {
        var teams = await _teamRepository.GetByShiftAsync(shift);
        
        foreach (var team in teams)
        {
            team.EndShift();
            await _teamRepository.UpdateAsync(team);
        }
    }

    public async Task StartShiftAsync(ShiftType shift)
    {
        var teams = await _teamRepository.GetByShiftAsync(shift);
        
        foreach (var team in teams)
        {
            team.StartShift();
            await _teamRepository.UpdateAsync(team);
        }
    }

    public async Task<bool> IsOfficeHoursAsync()
    {
        var currentShift = await GetCurrentShiftAsync();
        return currentShift == ShiftType.Day;
    }

}
