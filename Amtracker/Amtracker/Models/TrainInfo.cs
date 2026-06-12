using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmtrackAPI.Models
{
    public class TrainInfo
    {
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public decimal Speed { get; set; }
        public string? Heading { get; set; }
        public DateTime LastUpdate { get; set; }
        public DateTime OrigSchedDeparture { get; set; }
        public string? NextStationCode { get; set; }
        public string? OriginStationCode { get; set; }
        public string? DestinationStationCode { get; set; }
        public string? RouteName { get; set; }
        public string? TrainState { get; set; }
        public int TrainNum { get; set; }
        public string? PostComment { get; set; }
        public List<object> PositionHistory { get; set; } = new List<object>();
    }
}
