using CFMStats.Sync.Helpers;
using System.Data.SqlClient;
using System.Threading;

namespace CFMStats.Sync.Services
{
    public class LeagueRepository
    {
        public bool UpdateLeagueByExportIdAsync(string exportId, int leagueId, string? leagueName)
        {
            string sql;
            var cmd = new SqlCommand();

            if (leagueName != null)
            {
                sql = @"
                    DECLARE @recordExists BIT = 0;

                    IF EXISTS (SELECT 1 FROM dbo.tblLeague WHERE ExportId = @ExportId)
                    BEGIN
                        UPDATE dbo.tblLeague
                        SET EALeagueId = @LeagueId,
                            Name = @LeagueName
                        WHERE ExportId = @ExportId;

                        SET @recordExists = 1;
                    END

                    SELECT @recordExists AS RecordExists;
                ";
                cmd.Parameters.AddWithValue("@ExportId", exportId);
                cmd.Parameters.AddWithValue("@LeagueId", leagueId);
                cmd.Parameters.AddWithValue("@LeagueName", leagueName);
            }
            else
            {
                sql = @"
                    DECLARE @recordExists BIT = 0;

                    IF EXISTS (SELECT 1 FROM dbo.tblLeague WHERE ExportId = @ExportId)
                    BEGIN
                        UPDATE dbo.tblLeague
                        SET EALeagueId = @LeagueId
                        WHERE ExportId = @ExportId;

                        SET @recordExists = 1;
                    END

                    SELECT @recordExists AS RecordExists;
                ";
                cmd.Parameters.AddWithValue("@ExportId", exportId);
                cmd.Parameters.AddWithValue("@LeagueId", leagueId);
            }

            var sp = new StoredProc
            {
                Name = sql,
                IsSqlCommand = true,
                ParameterSet = cmd
            };

            return StoredProc.NonQuery(sp);
        }

        public bool UpdateLeagueByLeagueIdAsync(string exportId, int leagueId, string leagueName, CancellationToken cancellationToken = default)
        {
            var sql = @"
                    DECLARE @recordExists BIT = 0;
                    IF EXISTS (SELECT 1 FROM dbo.Leagues WHERE EALeagueId = @leagueId)
                    BEGIN
    
                        UPDATE dbo.Leagues
                        SET 
                            Name = @leagueName,
                            ModifiedOn = GETUTCDATE()
                        WHERE EALeagueId = @leagueId;
    
                        SET @recordExists = 1;
                    END
                    ELSE
                    BEGIN                        
                        INSERT INTO dbo.Leagues (EALeagueId, Name, ExportId, CreatedOn, ModifiedOn, isActive)
                        VALUES (@leagueId, @leagueName, @exportId, GETUTCDATE(), GETUTCDATE(), 1);
    
                        SET @recordExists = 1;
                    END
                    
                    SELECT @recordExists AS RecordExists;
                ";
            var sp = new StoredProc
            {
                Name = sql, IsSqlCommand = true, ParameterSet = new SqlCommand()
            };

            return StoredProc.NonQuery(sp);
        }
    }
}