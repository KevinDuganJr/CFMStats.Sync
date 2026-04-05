using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CFMStats.Sync.Helpers;

namespace CFMStats.Sync.Repositories
{
    public class oSeason
    {
        public int ID { get; set; }

        public int Year { get; set; }
    }

    public class oSeasons : Dictionary<int, oSeason>
    {
        public oSeasons getSeasons(int leagueID)
        {
            var collection = new oSeasons();
            var SP = new StoredProc();

            SP.Name = "Seasons_select";
            SP.ParameterSet = new SqlCommand();

            SP.ParameterSet.Parameters.AddWithValue("@leagueId", leagueID);

            var ds = StoredProc.ShowMeTheData(SP);

            if(ds.Tables.Count == 0)
            {
                return collection;
            }

            foreach(DataRow item in ds.Tables[0].Rows)
            {
                var s = new oSeason
                {
                    ID = item.Field<int>("seasonIndex"), Year = item.Field<int>("seasonIndex")
                };
                collection.Add(s.ID, s);
            }

            return collection;
        }
    }
}