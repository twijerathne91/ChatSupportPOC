using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Infrastructure.Data;

public class DataSeeder
{
    private readonly ITeamRepository _teamRepository;
    private readonly IAgentRepository _agentRepository;

    public DataSeeder(ITeamRepository teamRepository, IAgentRepository agentRepository)
    {
        _teamRepository = teamRepository;
        _agentRepository = agentRepository;
    }

    public async Task SeedAsync()
    {
        // Check if data already exists
        var existingTeams = await _teamRepository.GetAllAsync();
        if (existingTeams.Any()) return;

        await SeedTeamsAsync();
    }

    private async Task SeedTeamsAsync()
    {
        // Team A: 1 team lead, 2 mid-level, 1 junior (Day shift)
        var teamA = new Team
        {
            Id = Guid.NewGuid(),
            Name = "Team A",
            Type = TeamType.TeamA,
            Shift = ShiftType.Day,
            IsActive = true
        };

        var teamAAgents = new List<Agent>
        {
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Emad (Team Lead)",
                Seniority = AgentSeniority.TeamLead,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Dilan (Mid-Level)",
                Seniority = AgentSeniority.MidLevel,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Andrew (Mid-Level)",
                Seniority = AgentSeniority.MidLevel,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Thilina (Junior)",
                Seniority = AgentSeniority.Junior,
                Shift = ShiftType.Day,
                IsActive = true
            }
        };

        foreach (var agent in teamAAgents)
        {
            await _agentRepository.AddAsync(agent);
        }
        teamA.Agents = teamAAgents;
        await _teamRepository.AddAsync(teamA);

        // Team B: 1 senior, 1 mid-level, 2 juniors (Day shift)
        var teamB = new Team
        {
            Id = Guid.NewGuid(),
            Name = "Team B",
            Type = TeamType.TeamB,
            Shift = ShiftType.Day,
            IsActive = true
        };

        var teamBAgents = new List<Agent>
        {
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Eve (Senior)",
                Seniority = AgentSeniority.Senior,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Frank (Mid-Level)",
                Seniority = AgentSeniority.MidLevel,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Grace (Junior)",
                Seniority = AgentSeniority.Junior,
                Shift = ShiftType.Day,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Henry (Junior)",
                Seniority = AgentSeniority.Junior,
                Shift = ShiftType.Day,
                IsActive = true
            }
        };

        foreach (var agent in teamBAgents)
        {
            await _agentRepository.AddAsync(agent);
        }
        teamB.Agents = teamBAgents;
        await _teamRepository.AddAsync(teamB);

        // Team C: 2 mid-level (Night shift)
        var teamC = new Team
        {
            Id = Guid.NewGuid(),
            Name = "Team C",
            Type = TeamType.TeamC,
            Shift = ShiftType.Night,
            IsActive = true
        };

        var teamCAgents = new List<Agent>
        {
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Ivy (Mid-Level)",
                Seniority = AgentSeniority.MidLevel,
                Shift = ShiftType.Night,
                IsActive = true
            },
            new Agent
            {
                Id = Guid.NewGuid(),
                Name = "Jack (Mid-Level)",
                Seniority = AgentSeniority.MidLevel,
                Shift = ShiftType.Night,
                IsActive = true
            }
        };

        foreach (var agent in teamCAgents)
        {
            await _agentRepository.AddAsync(agent);
        }
        teamC.Agents = teamCAgents;
        await _teamRepository.AddAsync(teamC);

        // Overflow Team: 6 juniors
        var overflowTeam = new Team
        {
            Id = Guid.NewGuid(),
            Name = "Overflow Team",
            Type = TeamType.Overflow,
            Shift = ShiftType.Day, 
            IsActive = false
        };

        var overflowAgents = new List<Agent>();
        for (int i = 1; i <= 6; i++)
        {
            overflowAgents.Add(new Agent
            {
                Id = Guid.NewGuid(),
                Name = $"Overflow Agent {i}",
                Seniority = AgentSeniority.Junior,
                Shift = ShiftType.Day,
                IsActive = true
            });
        }

        foreach (var agent in overflowAgents)
        {
            await _agentRepository.AddAsync(agent);
        }
        overflowTeam.Agents = overflowAgents;
        await _teamRepository.AddAsync(overflowTeam);
    }
}
