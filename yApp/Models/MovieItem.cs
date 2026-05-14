using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yApp.Models
{
    public class MovieItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }   // "Film", "Dizi"
        public string Status { get; set; } // "Watching", "Completed", "WantToWatch"
        public int Rating { get; set; }    // 1-5
        public int Year { get; set; }
    }
}