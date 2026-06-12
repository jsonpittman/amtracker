using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Amtracker.Models.Database
{
    public class RouteStation
    {
        [Key]
        public int RouteId { get; set; }
        
        [Key]
        public int Sequence { get; set; }
        
        [Required]
        public string StationCode { get; set; }
        
        // Navigation properties
        [ForeignKey("RouteId")]
        public Models.Database.Route Route { get; set; }
        
        [ForeignKey("StationCode")]
        public Models.Database.Station Station { get; set; }
    }
}
