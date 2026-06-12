using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amtracker.Models.Database
{
    public class Station
    {
        [Key]
        public string Code { get; set; }
        
        public string Name { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Timezone { get; set; }
        
        // Navigation property
        public ICollection<RouteStation> RouteStations { get; set; } = new List<RouteStation>();
    }
}
