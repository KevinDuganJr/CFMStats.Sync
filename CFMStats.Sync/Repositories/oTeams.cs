using System.Collections.Generic;
using System.Data.SqlClient;
using CFMStats.Sync.Helpers;

namespace CFMStats.Sync.Repositories
{
    public class oTeams : Dictionary<int, MaddenTeamRankings.Teamstandinginfolist>
    {
        public bool UpdateTeam(MaddenTeamRankings.Teamstandinginfolist t, int iLeagueId)
        {
            var sp = new StoredProc
            {
                Name = "TeamStandings_update", ParameterSet = new SqlCommand()
            };

            sp.ParameterSet.Parameters.AddWithValue("@leagueId", iLeagueId);
            sp.ParameterSet.Parameters.AddWithValue("@teamId", t.teamId);
            sp.ParameterSet.Parameters.AddWithValue("@teamName", t.teamName);
            sp.ParameterSet.Parameters.AddWithValue("@teamOvr", t.teamOvr);
            sp.ParameterSet.Parameters.AddWithValue("@calendarYear", t.calendarYear);
            sp.ParameterSet.Parameters.AddWithValue("@weekIndex", t.weekIndex);
            sp.ParameterSet.Parameters.AddWithValue("@seasonIndex", t.seasonIndex);
            sp.ParameterSet.Parameters.AddWithValue("@capAvailable", t.capAvailable);
            sp.ParameterSet.Parameters.AddWithValue("@capRoom", t.capRoom);
            sp.ParameterSet.Parameters.AddWithValue("@capSpent", t.capSpent);
            sp.ParameterSet.Parameters.AddWithValue("@conferenceId", t.conferenceId);
            sp.ParameterSet.Parameters.AddWithValue("@conferenceName", t.conferenceName);
            sp.ParameterSet.Parameters.AddWithValue("@defPassYds", t.defPassYds);
            sp.ParameterSet.Parameters.AddWithValue("@defPassYdsRank", t.defPassYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@defRushYds", t.defRushYds);
            sp.ParameterSet.Parameters.AddWithValue("@defRushYdsRank", t.defRushYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@defTotalYds", t.defTotalYds);
            sp.ParameterSet.Parameters.AddWithValue("@defTotalYdsRank", t.defTotalYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@divisionId", t.divisionId);
            sp.ParameterSet.Parameters.AddWithValue("@divisionName", t.divisionName);
            sp.ParameterSet.Parameters.AddWithValue("@netPts", t.netPts);
            sp.ParameterSet.Parameters.AddWithValue("@offPassYds", t.offPassYds);
            sp.ParameterSet.Parameters.AddWithValue("@offPassYdsRank", t.offPassYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@offRushYds", t.offRushYds);
            sp.ParameterSet.Parameters.AddWithValue("@offRushYdsRank", t.offRushYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@offTotalYds", t.offTotalYds);
            sp.ParameterSet.Parameters.AddWithValue("@offTotalYdsRank", t.offTotalYdsRank);
            sp.ParameterSet.Parameters.AddWithValue("@playoffStatus", t.playoffStatus);
            sp.ParameterSet.Parameters.AddWithValue("@prevRank", t.prevRank);
            sp.ParameterSet.Parameters.AddWithValue("@ptsAgainst", t.ptsAgainst);
            sp.ParameterSet.Parameters.AddWithValue("@ptsFor", t.ptsFor);
            sp.ParameterSet.Parameters.AddWithValue("@rank", t.rank);
            sp.ParameterSet.Parameters.AddWithValue("@seed", t.seed);
            sp.ParameterSet.Parameters.AddWithValue("@stageIndex", t.stageIndex);
            sp.ParameterSet.Parameters.AddWithValue("@tODiff", t.tODiff);
            sp.ParameterSet.Parameters.AddWithValue("@totalLosses", t.totalLosses);
            sp.ParameterSet.Parameters.AddWithValue("@totalTies", t.totalTies);
            sp.ParameterSet.Parameters.AddWithValue("@totalWins", t.totalWins);
            sp.ParameterSet.Parameters.AddWithValue("@winLossStreak", t.winLossStreak);
            sp.ParameterSet.Parameters.AddWithValue("@winPct", t.winPct);

            var status = StoredProc.NonQuery(sp);

            return status;
        }
    }
}