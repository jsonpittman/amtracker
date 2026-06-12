using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amtracker.Models.Database
{
    public class SnapshotStationStatus
    {
        [Key]
        public int SnapshotId { get; set; }
        
        [Key]
        public string StationCode { get; set; }
        
        public int Sequence { get; set; }
        public string ScheduledArrival { get; set; }
        public string ScheduledDeparture { get; set; }
        public string ActualArrival { get; set; }
        public string ActualDeparture { get; set; }
        public string EstimatedArrival { get; set; }
        public string EstimatedDeparture { get; set; }
        public string ArrivalComment { get; set; }
        public string DepartureComment { get; set; }
        public int? AutoArrival { get; set; }
        public int? AutoDeparture { get; set; }
        public int? Bus { get; set; }
        public string Timezone { get; set; }
        
        // Navigation properties
        [ForeignKey("SnapshotId")]
        public TrainSnapshot TrainSnapshot { get; set; }
        
        [ForeignKey("StationCode")]
        public Models.Database.Station Station { get; set; }
    }
}
