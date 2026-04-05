using System.Data.SqlClient;
using CFMStats.Sync.DataContracts.JSON;
using CFMStats.Sync.Helpers;

namespace CFMStats.Sync.Repositories
{
    public class oSchedule
    {
        public bool updateSchedule(JSONSchedule.Gamescheduleinfolist i, int leagueId)
        {
            var SP = new StoredProc();
            SP.Name = "Schedule_update";

            SP.ParameterSet = new SqlCommand();

            SP.ParameterSet.Parameters.AddWithValue("@leagueId", leagueId);
            SP.ParameterSet.Parameters.AddWithValue("@scheduleId", i.scheduleId);
            SP.ParameterSet.Parameters.AddWithValue("@seasonIndex", i.seasonIndex);
            SP.ParameterSet.Parameters.AddWithValue("@weekIndex", i.weekIndex);
            SP.ParameterSet.Parameters.AddWithValue("@awayScore", i.awayScore);
            SP.ParameterSet.Parameters.AddWithValue("@awayTeamID", i.awayTeamId);
            SP.ParameterSet.Parameters.AddWithValue("@homeScore", i.homeScore);
            SP.ParameterSet.Parameters.AddWithValue("@homeTeamId", i.homeTeamId);
            SP.ParameterSet.Parameters.AddWithValue("@isGameOfTheWeek", i.isGameOfTheWeek);
            SP.ParameterSet.Parameters.AddWithValue("@status", i.status);
            SP.ParameterSet.Parameters.AddWithValue("@stageIndex", i.stageIndex);

            var status = StoredProc.NonQuery(SP);

            return status;
        }
    }
}