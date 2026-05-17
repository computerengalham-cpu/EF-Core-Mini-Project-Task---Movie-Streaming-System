using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Streaming_System
{
    public class Watchlist
    {
        // ربط بقاعدة بيانات المستخدم
        public int UserId { get; set; }
        public User User { get; set; }

        // ربط بقاعدة بيانات الفيلم
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
