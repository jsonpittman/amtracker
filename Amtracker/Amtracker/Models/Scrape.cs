using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmtrackAPI.Models
{
    public class Scrape
    {
        [Key]
        public int ID { get; set; }

        public DateTime ScrapeTime { get; set; }
        public int Active { get; set; }
    }
}
