using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class PlayerTasksService
{
    public List<PlayerView> FilterPlayers(List<PlayerView> players, string filter)
    {
        if (players == null)
        {
            return new List<PlayerView>();
        }

        if (string.IsNullOrWhiteSpace(filter))
        {
            return players;
        }

        return players
            .Where(p => 
                (p.NickName != null && p.NickName.Contains(filter, StringComparison.OrdinalIgnoreCase)) ||
                (p.CombinedName != null && p.CombinedName.Contains(filter, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }
}