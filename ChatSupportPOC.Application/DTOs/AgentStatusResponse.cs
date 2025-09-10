using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Application.DTOs;
public class AgentStatusResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public AgentSeniority Seniority { get; set; }
    public ShiftType Shift { get; set; }
    public int EffectiveCapacity { get; set; }
    public int ActiveChats { get; set; }
    public int AvailableCapacity { get; set; }
    public bool IsActive { get; set; }
    public bool AcceptingNewChats { get; set; }
    public string TeamName { get; set; }
}
