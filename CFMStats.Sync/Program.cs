using CFMStats.Sync.Helpers;
using CFMStats.Sync.Repositories;
using CFMStats.Sync.Services;
using System;
using System.Data;
using System.Threading;

namespace CFMStats.Sync
{
    public class Program
    {
        private static string _baseExportUrl;

        private static string _firebaseUrl;

        public static void Main(string[] args)
        {
            var appSettingsJson = AppSettingsJson.GetAppSettings();
            _baseExportUrl = Helper.StringNull(appSettingsJson["URLs:Export"]);
            _firebaseUrl = Helper.StringNull(appSettingsJson["URLs:Firebase"]);

            var utility = new Utility();
            var process = new ProcessJson();

            var exportIdList = process.CheckForExportIds();
            var leagueDictionary = utility.GetExportId(0);

            foreach(var exportValue in exportIdList)
            {
                try
                {
                    var leagueId = leagueDictionary[exportValue];
                    var export = exportValue;

                    ProcessLeagueData(leagueId, export);

                    Console.WriteLine($"Updates complete for {export}.");
                }
                catch(Exception exception)
                {
                    var url = $"{_baseExportUrl}/delete/{exportValue}";
                    var result = UrlDataReaderService.GetDataFromUrl(url);
                    Console.WriteLine($"Invalid Export - {exportValue} - deleted. {exception.Message}");
                }
            }
        }

        private static void ProcessLeagueData(int leagueId, string exportId)
        {
            var process = new ProcessJson();
            var leagueUrl = $"{_firebaseUrl}/{exportId}";

            var startTime = DateTime.UtcNow;

            Console.WriteLine($"Started at {startTime}");

            // Update League Info
            Console.WriteLine($"Start Updating League [{exportId}] Info");
            var EaLeagueId = process.UpdateLeagueInformation(exportId, leagueUrl);
            Console.WriteLine($"Finished Updating Team Info : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine();

            leagueUrl = $"{_firebaseUrl}/{exportId}/{EaLeagueId}";

            Console.WriteLine("Start Updating Team Info");
            process.ProcessTeamInfo(leagueUrl, leagueId);
            Console.WriteLine($"Finished Updating Team Info : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine();

            startTime = DateTime.UtcNow;
            Console.WriteLine("Start Updating Team Standings");
            process.ProcessTeamStandings(leagueUrl, leagueId);
            Console.WriteLine($"Finished Updating Team Standings : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine();

            startTime = DateTime.UtcNow;
            Console.WriteLine("Start Updating Schedule and Team Stats");
            var weeksTable = process.BuildLeagueWeeklyStatsTable(leagueUrl);
            foreach(DataRow row in weeksTable.Rows)
            {
                var stageIndexType = Helper.StringNull(row["SeasonType"]);
                var seasonWeek = Helper.IntegerNull(row["Week"]);

                process.UpdateSchedule(leagueUrl, leagueId, stageIndexType, seasonWeek);
                process.UpdateTeamStatsInfo(leagueUrl, leagueId, stageIndexType, seasonWeek);
            }

            Console.WriteLine($"Finished Updating Schedule and Team Stats : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine();

            startTime = DateTime.UtcNow;
            Console.WriteLine("Start Updating Rosters");
            var hasPlayers = process.ProcessPlayers(leagueUrl, leagueId);
            if(!hasPlayers)
            {
                Console.WriteLine($"{DateTime.UtcNow} Pausing 90 seconds to wait for players to finish being uploaded.");
                Thread.Sleep(90 * 1000);
                Console.WriteLine($"{DateTime.UtcNow} Continuing...");
                hasPlayers = process.ProcessPlayers(leagueUrl, leagueId);
            }

            Console.WriteLine($"Finished Updating Rosters : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine();

            Console.WriteLine("Start Updating Player Stats");
            foreach(DataRow row in weeksTable.Rows)
            {
                var stageIndexType = Helper.StringNull(row["SeasonType"]);
                var seasonWeek = Helper.IntegerNull(row["Week"]);
                var hasStats = Helper.BooleanNull(row["HasStats"]);

                if(hasStats && hasPlayers)
                {
                    startTime = DateTime.UtcNow;
                    process.ProcessPlayerStats(leagueUrl, leagueId, stageIndexType, seasonWeek);
                    Console.WriteLine($"Finished Updating Player Stats {stageIndexType} {seasonWeek}: {Helper.TimeElapsed(startTime)}");
                }
            }

            Console.WriteLine();

            startTime = DateTime.UtcNow;
            Console.WriteLine("Start Deleting Export Data");
            var url = $"{_baseExportUrl}/delete/{exportId}";
            var result = UrlDataReaderService.GetDataFromUrl(url);
            Console.WriteLine($"Finished Deleting Export Data : {Helper.TimeElapsed(startTime)}");
            Console.WriteLine($"{result} -- {exportId} - Deleted!");
            Console.WriteLine();

            Console.WriteLine($"Completed at {DateTime.UtcNow}");
        }
    }
}