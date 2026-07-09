using CyberSportsPortal.Data.Model.Views;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class TeamTasksService
{
    public int GetTeamIncomeForYear(TeamView team, int year)
    {
        if (team == null || team.TeamTournamentResults == null)
        {
            return 0;
        }

        int totalIncome = 0;

        foreach (var result in team.TeamTournamentResults)
        {
            if ((result.StartDate.Year == year || result.EndDate.Year == year) && result.Place.HasValue)
            {
                var prize = result.TournamentPrizes?.FirstOrDefault(p => p.Place == result.Place.Value);
                if (prize != null)
                {
                    totalIncome += prize.Prize;
                }
            }
        }

        return totalIncome;
    }

    public List<RatingView> GetNewRatings(List<MatchHistoryView> matches, List<RatingView> oldRatings)
    {
        return oldRatings;
    }
}