using System.Collections.Generic;
using System.Data.SqlClient;
using CFMStats.Sync.DataContracts.JSON;
using CFMStats.Sync.Helpers;

namespace CFMStats.Sync.Repositories
{
    public class oStatsKicking : Dictionary<int, JSONKickingStats.Playerkickingstatinfolist>
    {
        public bool updateKickingStats(JSONKickingStats.Playerkickingstatinfolist i, int iLeagueId)
        {
            var SP = new StoredProc();
            SP.Name = "StatsKicking_update";

            SP.ParameterSet = new SqlCommand();

            SP.ParameterSet.Parameters.AddWithValue("@leagueId", iLeagueId);
            SP.ParameterSet.Parameters.AddWithValue("@fG50PlusAtt", i.fG50PlusAtt);
            SP.ParameterSet.Parameters.AddWithValue("@fG50PlusMade", i.fG50PlusMade);
            SP.ParameterSet.Parameters.AddWithValue("@fGAtt", i.fGAtt);
            SP.ParameterSet.Parameters.AddWithValue("@fGLongest", i.fGLongest);
            SP.ParameterSet.Parameters.AddWithValue("@fGMade", i.fGMade);
            SP.ParameterSet.Parameters.AddWithValue("@fullName", i.fullName);
            SP.ParameterSet.Parameters.AddWithValue("@kickPts", i.kickPts);
            SP.ParameterSet.Parameters.AddWithValue("@kickoffAtt", i.kickoffAtt);
            SP.ParameterSet.Parameters.AddWithValue("@kickoffTBs", i.kickoffTBs);
            SP.ParameterSet.Parameters.AddWithValue("@rosterId", i.rosterId);
            SP.ParameterSet.Parameters.AddWithValue("@scheduleId", i.scheduleId);
            SP.ParameterSet.Parameters.AddWithValue("@seasonIndex", i.seasonIndex);
            SP.ParameterSet.Parameters.AddWithValue("@stageIndex", i.stageIndex);
            SP.ParameterSet.Parameters.AddWithValue("@statId", i.statId);
            SP.ParameterSet.Parameters.AddWithValue("@teamId", i.teamId);
            SP.ParameterSet.Parameters.AddWithValue("@weekIndex", i.weekIndex);
            SP.ParameterSet.Parameters.AddWithValue("@xPAtt", i.xPAtt);
            SP.ParameterSet.Parameters.AddWithValue("@xPMade", i.xPMade);

            var status = StoredProc.NonQuery(SP);

            return status;
        }
    }
}