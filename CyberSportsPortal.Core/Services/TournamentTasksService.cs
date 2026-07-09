using CyberSportsPortal.Data.Entities;
using CyberSportsPortal.Data.Model.Enums;
using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class TournamentTasksService
{
    public string GetTournamentStatus(Tournament tournament)
    {
        if (tournament == null)
        {
            return string.Empty;
        }

        var now = DateTimeOffset.UtcNow;

        if (now < tournament.StartDate)
        {
            return "Не начался";
        }
        else if (now > tournament.EndDate)
        {
            return "Окончен";
        }
        else
        {
            return "В процессе";
        }
    }

    public int GetPlayersFromCountryCount(List<Player> players, Country country)
    {
        if (players == null)
        {
            return 0;
        }

        return players.Count(p => p.Country == country);
    }

    public string GetTeamParticipantsNameString(List<string> teamNames)
    {
        string result = string.Empty;
        for (int i = 0; i < teamNames.Count; i++)
        {
            result += teamNames[i] + ", ";
        }

        return result;
    }

    public int ComparePrizes(string prizeA, string prizeB)
    {
        if (prizeA == prizeB)
        {
            return 0;
        }

        decimal valA = 0;
        decimal valB = 0;

        bool parseSuccessA = decimal.TryParse(prizeA, out valA);
        if (!parseSuccessA && !string.IsNullOrEmpty(prizeA))
        {
            var cleanA = new string(prizeA.Where(c => char.IsDigit(c) || c == '-').ToArray());
            decimal.TryParse(cleanA, out valA);
        }

        bool parseSuccessB = decimal.TryParse(prizeB, out valB);
        if (!parseSuccessB && !string.IsNullOrEmpty(prizeB))
        {
            var cleanB = new string(prizeB.Where(c => char.IsDigit(c) || c == '-').ToArray());
            decimal.TryParse(cleanB, out valB);
        }

        if (valA > valB)
        {
            return 1;
        }
        else if (valA < valB)
        {
            return -1;
        }
        else
        {
            return 0;
        }
    }

    public Dictionary<int, decimal> GetTournamentVictoryProbabilities(List<TeamWithVictoryProbabilities> teams, Dictionary<int, int> standings)
    {
        return new Dictionary<int, decimal>();
    }
}