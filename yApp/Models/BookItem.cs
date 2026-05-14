using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yApp.Models
{
    public class BookItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Status { get; set; } // "Reading", "Completed", "WantToRead"
        public int Rating { get; set; }    // 1-5
        public int Year { get; set; }
    }
}
