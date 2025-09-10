using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Interfaces;


public interface IShiftService
{
    Task<ShiftType> GetCurrentShiftAsync();
    Task<IEnumerable<Team>> GetActiveTeamsAsync();
    Task EndShiftAsync(ShiftType shift);
    Task StartShiftAsync(ShiftType shift);
    Task<bool> IsOfficeHoursAsync();
}
