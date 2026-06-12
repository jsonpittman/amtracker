using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amtracker.Models.Database
{
    public class TrainSnapshot
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        public string TrainNumber { get; set; }
        
        public int? RouteId { get; set; }
        
        [Required]
        public string Timestamp { get; set; }
        
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Velocity { get; set; }
        public string Heading { get; set; }
        public string CurrentStationCode { get; set; }
        public string TrainState { get; set; }
        public string OriginStationCode { get; set; }
        public string DestinationStationCode { get; set; }
        public string EventCode { get; set; }
        
        // Navigation properties
        [ForeignKey("RouteId")]
        public Models.Database.Route Route { get; set; }
        public ICollection<SnapshotStationStatus> StationStatuses { get; set; } = new List<SnapshotStationStatus>();
    }
}
