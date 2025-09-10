using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Infrastructure.Repositories;

/// <summary>
/// In-memory implementation of team repository
/// </summary>
public class TeamRepository : InMemoryRepository<Team>, ITeamRepository
{
    protected override Guid GetEntityId(Team entity) => entity.Id;

    public Task<IEnumerable<Team>> GetActiveTeamsAsync()
    {
        var teams = _items.Values.Where(t => t.IsActive);
        return Task.FromResult(teams);
    }

    public Task<Team?> GetByTypeAsync(TeamType teamType)
    {
        var team = _items.Values.FirstOrDefault(t => t.Type == teamType);
        return Task.FromResult(team);
    }

    public Task<IEnumerable<Team>> GetByShiftAsync(ShiftType shift)
    {
        var teams = _items.Values.Where(t => t.Shift == shift);
        return Task.FromResult(teams);
    }

    public Task<Team?> GetOverflowTeamAsync()
    {
        return GetByTypeAsync(TeamType.Overflow);
    }
}
