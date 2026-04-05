using CFMStats.Sync.DataContracts.JSON;
using CFMStats.Sync.Helpers;
using CFMStats.Sync.Repositories;
using CFMStats.Sync.Services;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace CFMStats.Sync
{
    public class ProcessJson
    {
        private readonly JsonToObjectService _jsonToObjectService = new();

        private static string _localFireBaseUrl;

        private static int _playerCountThreshold;

        private static readonly LeagueRepository _leagueRepository = new();

        public ProcessJson()
        {
            var appSettingsJson = AppSettingsJson.GetAppSettings();
            _playerCountThreshold = Helper.IntegerNull(appSettingsJson["Thresholds:Player"]);
            _localFireBaseUrl = Helper.StringNull(appSettingsJson["URLs:Firebase"]);
        }

        public DataTable BuildLeagueWeeklyStatsTable(string leagueUrl)
        {
            var weeksDataTable = new DataTable();

            var url = $"{leagueUrl}/week/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");

            if (content == "null")
            {
                // no data found
                return weeksDataTable;
            }

            var table = new DataTable();
            table.Columns.Add("SeasonType", typeof(string));
            table.Columns.Add("Week", typeof(int));
            table.Columns.Add("HasStats", typeof(bool));

            var seasonTypes = JObject.Parse(content);

            foreach (var x in seasonTypes)
            {
                var stageIndexType = x.Key;

                var content2 = UrlDataReaderService.GetDataFromUrl($"{leagueUrl}/week/{stageIndexType}/.json?shallow=true");

                var weeks = JObject.Parse(content2);

                foreach (var y in weeks)
                {
                    var week = Helper.IntegerNull(y.Key);

                    var statsUrl = $"{leagueUrl}/week/{stageIndexType}/{week}/defense/.json";
                    var statsContent = UrlDataReaderService.GetDataFromUrl($"{statsUrl}?shallow=true");
                    table.Rows.Add(x.Key, y.Key, statsContent != "null");
                }
            }

            var dv = table.DefaultView;
            dv.Sort = "SeasonType DESC, Week ASC";
            table = dv.ToTable();

            return table;
        }

        public List<string> CheckForExportIds()
        {
            var exportList = new List<string>();
            var url = $"{_localFireBaseUrl}";

            var content = UrlDataReaderService.GetDataFromUrl($"{url}/.json?shallow=true");

            if (content == "null")
            {
                // no data found
                return exportList;
            }

            var seasonTypes = JObject.Parse(content);

            foreach (var x in seasonTypes)
            {
                exportList.Add(x.Key);
            }

            return exportList;
        }

        public bool ProcessPlayers(string leagueUrl, int leagueId)
        {
            // if no teams added, SKIPPER
            var url = $"{leagueUrl}/leagueteams/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return false;
            } // no data found


            // get the list of teams, and then update each team roster
            var rosterPlayers = UpdatePlayers(leagueUrl, leagueId);

            // update free agents
            var freeAgents = UpdateFreeAgents(leagueUrl, leagueId);

            if (rosterPlayers + freeAgents > _playerCountThreshold)
            {
                return true;
            }

            return false;
        }

        public void ProcessPlayerStats(string leagueUrl, int leagueId, string stage, int week)
        {
            UpdatePassingStats(leagueUrl, leagueId, stage, week);
            UpdateReceivingStats(leagueUrl, leagueId, stage, week);
            UpdateRushingStats(leagueUrl, leagueId, stage, week);
            UpdateDefenseStats(leagueUrl, leagueId, stage, week);
            UpdatePuntingStats(leagueUrl, leagueId, stage, week);
            UpdateKickingStats(leagueUrl, leagueId, stage, week);
        }

        public void ProcessTeamInfo(string leagueUrl, int leagueId)
        {
            var url = $"{leagueUrl}/leagueteams/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var team = _jsonToObjectService.ReturnJsonObject<JSONLeagueTeamInfo.Rootobject>(url);

            if (team == null)
            {
                return;
            }

            var up = new JSONLeagueTeamInfo();
            foreach (var item in team.leagueTeamInfoList)
            {
                up.updateLeagueTeamInfo(item, leagueId);
            }
        }

        public void ProcessTeamStandings(string leagueUrl, int leagueId)
        {
            var url = $"{leagueUrl}/standings/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var teams = _jsonToObjectService.ReturnJsonObject<MaddenTeamRankings.Rootobject>(url);

            var update = new oTeams();
            foreach (var item in teams.teamStandingInfoList)
            {
                update.UpdateTeam(item, leagueId);
            }
        }

        private void UpdateDefenseStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/defense/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONDefenseStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsDefense();
            foreach (var item in stats.playerDefensiveStatInfoList)
            {
                if (item.defInts > 0)
                {
                    // madden uses 255 for -1 (?)
                    if (item.defIntReturnYds > 225)
                    {
                        item.defIntReturnYds = item.defIntReturnYds - 256;
                    }
                }

                up.updateDefenseStats(item, leagueId);
            }
        }

        private int UpdateFreeAgents(string leagueUrl, int leagueId)
        {
            var url = $"{leagueUrl}/freeagents/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return 0;
            } // no data found

            var playerCounter = 0;
            var players = _jsonToObjectService.ReturnJsonObject<JSONRosters.Rootobject>(url);
            playerCounter += players.rosterInfoList.Length;

            foreach (var player in players.rosterInfoList)
            {
                DoMyPlayerUpdate(leagueId, player);
            }

            return playerCounter;
        }

        private void UpdateKickingStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/kicking/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONKickingStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsKicking();
            foreach (var item in stats.playerKickingStatInfoList)
            {
                up.updateKickingStats(item, leagueId);
            }
        }

        private void UpdatePassingStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/passing/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONPassingStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsPassing();
            foreach (var item in stats.playerPassingStatInfoList)
            {
                up.updatePassingStats(item, leagueId);
            }
        }

        private int UpdatePlayers(string leagueUrl, int leagueId)
        {
            var content = UrlDataReaderService.GetDataFromUrl($"{leagueUrl}/team/.json?shallow=true");

            if (content == "null")
            {
                return 0;
            } // no data found

            // set all players to retired and as free agents
            var defaultPlayers = new oRosters();
            defaultPlayers.SetToFreeAgentAndRetired(leagueId);

            var o = JObject.Parse(content);

            var allTeams = new List<JSONRosters.Rootobject>();
            var playerCounter = 0;
            foreach (var x in o)
            {
                var teamId = x.Key;
                var url = $"{leagueUrl}/team/{teamId}/.json";
                var players = _jsonToObjectService.ReturnJsonObject<JSONRosters.Rootobject>(url);
                allTeams.Add(players);
                playerCounter += players.rosterInfoList.Length;
            }

            foreach (var team in allTeams)
            {
                // Console.Write(team.rosterInfoList.Length);

                foreach (var player in team.rosterInfoList)
                {
                    DoMyPlayerUpdate(leagueId, player);
                }
            }

            return playerCounter;
        }

        private void UpdatePuntingStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/punting/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONPuntingStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsPunting();
            foreach (var item in stats.playerPuntingStatInfoList)
            {
                up.updatePuntingStats(item, leagueId);
            }
        }

        private void UpdateReceivingStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/receiving/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONReceivingStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsReceiving();
            foreach (var item in stats.playerReceivingStatInfoList)
            {
                up.updateReceivingStats(item, leagueId);
            }
        }

        private void UpdateRushingStats(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/rushing/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONRushingStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsRushing();
            foreach (var item in stats.playerRushingStatInfoList)
            {
                up.updateRushingStats(item, leagueId);
            }
        }

        public void UpdateSchedule(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/schedules/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var schedule = _jsonToObjectService.ReturnJsonObject<JSONSchedule.Rootobject>(url);
            if (schedule == null)
            {
                return;
            }

            var up = new oSchedule();
            foreach (var item in schedule.gameScheduleInfoList)
            {
                up.updateSchedule(item, leagueId);
            }
        }

        public void UpdateTeamStatsInfo(string leagueUrl, int leagueId, string seasonType, int week)
        {
            var url = $"{leagueUrl}/week/{seasonType}/{week}/teamstats/.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return;
            } // no data found

            var stats = _jsonToObjectService.ReturnJsonObject<JSONTeamStats.Rootobject>(url);
            if (stats == null)
            {
                return;
            }

            var up = new oStatsTeamStatsInfo();
            foreach (var item in stats.teamStatInfoList)
            {
                up.UpdateTeamStatsInfo(item, leagueId);
            }
        }

        private void DoMyPlayerUpdate(int leagueId, JSONRosters.Rosterinfolist player)
        {
            var up = new oRosters();

            var recordSaved = up.UpdatePlayer(leagueId, player);

            if (recordSaved)
            {
                if (player.signatureSlotList != null)
                {
                    UpdateSignatureAbility(leagueId, player.rosterId, player.signatureSlotList);
                }
            }
        }

        private void UpdateSignatureAbility(int leagueId, int rosterId, JSONRosters.Signatureslotlist[] abilities)
        {
            foreach (var ability in abilities)
            {
                var up = new oRosters();
                up.UpdateAbility(leagueId, ability);
                up.UpdatePlayerAbility(leagueId, rosterId, ability);
            }
        }


        public string UpdateLeagueInformation(string exportId, string leagueUrl)
        {
            // get leagueId
            var url = $"{leagueUrl}.json";
            var content = UrlDataReaderService.GetDataFromUrl($"{url}?shallow=true");
            if (content == "null")
            {
                return "";
            } // no data found


            var leagueId = JObject.Parse(content ?? "{}")
                        .Properties()
                        .FirstOrDefault()?.Name ?? string.Empty;

            // get leagueName
            var leagueNameUrl = $"{leagueUrl}/{leagueId}/extra/leagueName.json";
            var leagueNameJson = UrlDataReaderService.GetDataFromUrl(leagueNameUrl);

            string? leagueName = null;
            if (!string.IsNullOrWhiteSpace(leagueNameJson) && leagueNameJson != "null")
            {
                try
                {
                    leagueName = JToken.Parse(leagueNameJson).ToString();
                }
                catch
                {
                    leagueName = leagueNameJson.Trim('"');
                }
            }

            
            if (!int.TryParse(leagueId, out var leagueIdInt))
            {
                return "";
            }
            
            // we have the league information now
            var isValidLeague = _leagueRepository.UpdateLeagueByExportIdAsync(exportId, leagueIdInt, leagueName);

            return leagueId;
        }


    }
}