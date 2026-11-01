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
        public string Type { get; set; }     // "Movie", "TV Show"
        public string Status { get; set; }   // LibraryStatus.Movies
        public int Rating { get; set; }    // 1-5
        public int Year { get; set; }
    }
}