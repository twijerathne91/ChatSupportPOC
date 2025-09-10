using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Interfaces;

public interface ITeamRepository : IRepository<Team>
{
    Task<IEnumerable<Team>> GetActiveTeamsAsync();
    Task<Team?> GetByTypeAsync(TeamType teamType);
    Task<IEnumerable<Team>> GetByShiftAsync(ShiftType shift);
    Task<Team?> GetOverflowTeamAsync();
}
