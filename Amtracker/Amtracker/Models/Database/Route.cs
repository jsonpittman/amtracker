using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amtracker.Models.Database
{
    public class Route
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string StartStationCode { get; set; }
        
        [Required]
        public string EndStationCode { get; set; }
        
        // Navigation property
        public ICollection<RouteStation> RouteStations { get; set; } = new List<RouteStation>();
        public ICollection<TrainSnapshot> TrainSnapshots { get; set; } = new List<TrainSnapshot>();
    }
}
