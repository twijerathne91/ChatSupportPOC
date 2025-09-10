using ChatSupportPOC.Application.Services;
using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;
using Moq;
using Xunit;

namespace ChatSupportPOC.Tests.Services;

public class QueueServiceTests
{
    private readonly Mock<IChatSessionRepository> _mockChatSessionRepository;
    private readonly Mock<IShiftService> _mockShiftService;
    private readonly Mock<ITeamRepository> _mockTeamRepository;
    private readonly QueueService _queueService;

    public QueueServiceTests()
    {
        _mockChatSessionRepository = new Mock<IChatSessionRepository>();
        _mockShiftService = new Mock<IShiftService>();
        _mockTeamRepository = new Mock<ITeamRepository>();
        _queueService = new QueueService(
            _mockChatSessionRepository.Object,
            _mockShiftService.Object,
            _mockTeamRepository.Object);
    }

    [Fact]
    public async Task CanAcceptNewChatAsync_WhenQueueNotFull_ReturnsTrue()
    {
        // Arrange
        _mockChatSessionRepository.Setup(r => r.GetQueueLengthAsync())
            .ReturnsAsync(5);

        var activeTeams = new List<Team>
        {
            CreateTestTeam("Team A", 10)
        };

        _mockShiftService.Setup(s => s.GetActiveTeamsAsync())
            .ReturnsAsync(activeTeams);


        // Act
        var result = await _queueService.CanAcceptNewChatAsync();

        // Assert
        Assert.True(result);
    }

    
    private static Team CreateTestTeam(string name, int totalCapacity)
    {
        var team = new Team
        {
            Id = Guid.NewGuid(),
            Name = name,
            Type = TeamType.TeamA,
            Shift = ShiftType.Day,
            IsActive = true
        };

        var agentsNeeded = (int)Math.Ceiling(totalCapacity / 4.0);

        for (int i = 0; i < agentsNeeded; i++)
        {
            var agent = new Agent
            {
                Id = Guid.NewGuid(),
                Name = $"{name} Agent {i + 1}",
                Seniority = AgentSeniority.Junior,
                Shift = ShiftType.Day,
                IsActive = true
            };

            team.Agents.Add(agent);
        }

        return team;
    }
}
