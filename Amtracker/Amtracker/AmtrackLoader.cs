using Amtracker.Services;
using System.IO;

namespace Amtracker
{
    public static class AmtrackLoader
    {
        private const string SaltHex = "9a3686ac";
        private const string IvHex = "c6eb2f7f5c4740c1a2f708fefd947d39";
        private const string PublicKey = "69af143c-e8cf-47f8-bf09-fc1f61e5cc33";
        private const int MasterSegmentLen = 88;

        private static readonly Uri TrainDataUri =
            new Uri("https://maps.amtrak.com/services/MapDataService/trains/getTrainsData");
        
        private static DatabaseService _databaseService;
        private static readonly string DatabasePath = "C:\\JP\\antraktest.db";

        public static async Task<List<AmtrackAPI.Models.TrainInfo>> GetLocations()
        {
            // Initialize database service if not already done
            if (_databaseService == null)
            {
                _databaseService = new DatabaseService(DatabasePath);
            }
            
            // Get train locations from the database
            return _databaseService.GetTrainLocations();
        }
    }
}
