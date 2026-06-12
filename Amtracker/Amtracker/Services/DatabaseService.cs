using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using AmtrackAPI.Models;
using Amtracker.Models.Database;

namespace Amtracker.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService(string databasePath)
        {
            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath
            }.ToString();
        }

        public List<TrainInfo> GetTrainLocations()
        {
            var trainInfos = new List<TrainInfo>();
            
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                
                // Get the latest snapshot for each train
                var query = @"
                    SELECT ts.*, r.name as route_name 
                    FROM train_snapshots ts
                    LEFT JOIN routes r ON ts.route_id = r.id
                    WHERE ts.id IN (
                        SELECT MAX(id) 
                        FROM train_snapshots 
                        GROUP BY train_number
                    )
                    ORDER BY ts.id DESC
                ";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var trainInfo = new TrainInfo();
                            
                            // Parse latitude/longitude
                            if (reader["latitude"] != DBNull.Value && decimal.TryParse(reader["latitude"].ToString(), out var lat))
                                trainInfo.Latitude = lat;
                            
                            if (reader["longitude"] != DBNull.Value && decimal.TryParse(reader["longitude"].ToString(), out var lng))
                                trainInfo.Longitude = lng;
                            
                            // Parse velocity (speed)
                            if (reader["velocity"] != DBNull.Value && decimal.TryParse(reader["velocity"].ToString(), out var velocity))
                                trainInfo.Speed = velocity;
                            
                            trainInfo.Heading = reader["heading"]?.ToString();
                            
                            // Parse timestamp
                            if (reader["timestamp"] != DBNull.Value && DateTime.TryParse(reader["timestamp"].ToString(), out var timestamp))
                            {
                                trainInfo.LastUpdate = timestamp;
                                trainInfo.OrigSchedDeparture = timestamp; // Using timestamp as fallback
                            }
                            
                            trainInfo.NextStationCode = reader["current_station_code"]?.ToString();
                            trainInfo.OriginStationCode = reader["origin_station_code"]?.ToString();
                            trainInfo.DestinationStationCode = reader["destination_station_code"]?.ToString();
                            trainInfo.RouteName = reader["route_name"]?.ToString();
                            trainInfo.TrainState = reader["train_state"]?.ToString();
                            
                            if (reader["train_number"] != DBNull.Value && int.TryParse(reader["train_number"].ToString(), out var trainNum))
                                trainInfo.TrainNum = trainNum;
                            
                            // Get position history from station status
                            trainInfo.PositionHistory = GetPositionHistory(conn, reader.GetInt32(reader.GetOrdinal("id")));
                            
                            // Try to get a post comment from station status
                            var postComment = GetFirstPostComment(conn, reader.GetInt32(reader.GetOrdinal("id")));
                            trainInfo.PostComment = postComment;
                            
                            trainInfos.Add(trainInfo);
                        }
                    }
                }
            }
            
            return trainInfos;
        }

        private List<object> GetPositionHistory(SqliteConnection conn, int snapshotId)
        {
            var history = new List<object>();
            
            var query = @"
                SELECT station_code, scheduled_departure, departure_comment
                FROM snapshot_station_status
                WHERE snapshot_id = @snapshotId
                ORDER BY sequence
            ";
            
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@snapshotId", snapshotId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new
                        {
                            Code = reader["station_code"]?.ToString(),
                            SchDep = reader["scheduled_departure"]?.ToString(),
                            PostDep = reader["departure_comment"]?.ToString(),
                            postcmnt = reader["departure_comment"]?.ToString()
                        });
                    }
                }
            }
            
            return history;
        }

        private string GetFirstPostComment(SqliteConnection conn, int snapshotId)
        {
            var query = @"
                SELECT departure_comment
                FROM snapshot_station_status
                WHERE snapshot_id = @snapshotId 
                AND departure_comment IS NOT NULL
                ORDER BY sequence
                LIMIT 1
            ";
            
            using (var cmd = new SqliteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@snapshotId", snapshotId);
                
                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        public List<Models.Database.Route> GetAllRoutes()
        {
            var routes = new List<Models.Database.Route>();
            
            using (var conn = new SqliteConnection(_connectionString))
            {
                conn.Open();
                
                var query = "SELECT * FROM routes ORDER BY name";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            routes.Add(new Models.Database.Route
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("id")),
                                Name = reader["name"].ToString(),
                                StartStationCode = reader["start_station_code"].ToString(),
                                EndStationCode = reader["end_station_code"].ToString()
                            });
                        }
                    }
                }
            }
            
            return routes;
        }
    }
}
