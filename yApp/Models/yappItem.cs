using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yApp.Models
{
    internal class yappItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }     // görev ne zaman oluşturuldu
        public DateTime? DueDate { get; set; }        // hangi güne planlandı
                                                      // (tekrarlayan görevde null)
        public string TaskType { get; set; }
        public bool IsRecurring { get; set; }
        public string RecurringPattern { get; set; }
        public DateTime? CompletedDate { get; set; }

        // Tekrarlayan görevin geçerli olduğu aralık. StartDate'ten önce
        // görev yoktur; EndDate boşsa süresizdir.
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
