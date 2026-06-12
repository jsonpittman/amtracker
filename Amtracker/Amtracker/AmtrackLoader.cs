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

        public static async Task<List<AmtrackAPI.Models.TrainInfo>> GetLocations()
        {
            var temp = new List<AmtrackAPI.Models.TrainInfo>();
            using var http = new HttpClient();
            // A UA helps avoid overzealous filtering on some CDNs.
            //http.DefaultRequestHeaders.UserAgent.ParseAdd("AmtrakStationsSample/1.0 (+https://example.com)");

            // 1) Fetch the encrypted payload (a long Base64 string with a trailing 88-char segment)
            //var encrypted = await http.GetStringAsync(StationsUri);

            // Sometimes CDNs wrap as a JSON string; strip quotes if present.
            //if (encrypted.Length > 1 && encrypted[0] == '"' && encrypted[^1] == '"')
            //    encrypted = encrypted.Substring(1, encrypted.Length - 2);

            // 2) Decrypt using the helper we wrote earlier
            //string json = AmtrakCrypto.Parse(encrypted, PublicKey, SaltHex, IvHex, MasterSegmentLen);

            //write the file to stations.js
            //File.WriteAllText("stations.json", json);

            var encrypted = await http.GetStringAsync(TrainDataUri);

            // Sometimes CDNs wrap as a JSON string; strip quotes if present.
            if (encrypted.Length > 1 && encrypted[0] == '"' && encrypted[^1] == '"')
                encrypted = encrypted.Substring(1, encrypted.Length - 2);
            string json = AmtrakCrypto.Parse(encrypted, PublicKey, SaltHex, IvHex, MasterSegmentLen);

            var parse = Newtonsoft.Json.Linq.JObject.Parse(json);

            for (int i = 0; i < 100; i++)
            //foreach (var feature in features)
            {
                var feature = parse.SelectToken($"features[{i}]");
                if (feature == null)
                    continue;
                var t = new AmtrackAPI.Models.TrainInfo();
                var lat = feature.SelectToken("geometry.coordinates[1]")?.ToString();
                if (lat != null)
                    t.Latitude = decimal.Parse(lat, System.Globalization.CultureInfo.InvariantCulture);
                var lng = feature.SelectToken("geometry.coordinates[0]")?.ToString();
                if (lng != null)
                    t.Longitude = decimal.Parse(lng, System.Globalization.CultureInfo.InvariantCulture);
                var vel = feature.SelectToken("properties.Velocity")?.ToString();
                if (!string.IsNullOrEmpty(vel))
                {
                    if (vel.Contains("E"))
                        vel = vel.Substring(0, vel.IndexOf("E"));
                    t.Speed = decimal.Parse(vel, System.Globalization.CultureInfo.InvariantCulture);
                }
                var heading = feature.SelectToken("properties.Heading")?.ToString();
                t.Heading = heading;
                var lastUpdate = feature.SelectToken("properties.updated_at")?.ToString();
                if (lastUpdate != null)
                    t.LastUpdate = DateTime.Parse(lastUpdate, System.Globalization.CultureInfo.InvariantCulture);
                var origdeparture = feature.SelectToken("properties.OrigSchDep")?.ToString();
                if (origdeparture != null)
                    t.OrigSchedDeparture = DateTime.Parse(origdeparture, System.Globalization.CultureInfo.InvariantCulture);
                t.NextStationCode = feature.SelectToken("properties.EventCode")?.ToString();
                t.OriginStationCode = feature.SelectToken("properties.OrigCode")?.ToString();
                t.DestinationStationCode = feature.SelectToken("properties.DestCode")?.ToString();
                t.RouteName = feature.SelectToken("properties.RouteName")?.ToString();
                t.TrainState = feature.SelectToken("properties.TrainState")?.ToString();
                var trainNum = feature.SelectToken("properties.TrainNum")?.ToString();
                if (trainNum != null)
                    t.TrainNum = int.Parse(trainNum, System.Globalization.CultureInfo.InvariantCulture);

                for (int x = 1; x <= 46; x++)
                {
                    var stat = feature.SelectToken($"properties.Station{x}");
                    if (stat != null && !string.IsNullOrEmpty(stat.ToString()))
                    {
                        var sp = Newtonsoft.Json.Linq.JObject.Parse(stat.ToString());
                        var postComment = sp.SelectToken("postcmnt")?.ToString();
                        
                        // Store all station data in PositionHistory for mapping
                        var stationData = new {
                            Code = sp.SelectToken("code")?.ToString(),
                            TZ = sp.SelectToken("tz")?.ToString(),
                            SchDep = sp.SelectToken("schdep")?.ToString(),
                            PostDep = sp.SelectToken("postdep")?.ToString(),
                            PostComment = postComment
                        };
                        t.PositionHistory.Add(stationData);
                        
                        // Keep the first post comment for the train
                        if (postComment != null && string.IsNullOrEmpty(t.PostComment))
                        {
                            t.PostComment = postComment;
                        }
                    }
                }

                temp.Add(t);
            }
            return temp;
        }
    }
}
