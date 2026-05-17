using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Movie_Streaming_System
{
    public class Review
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }
        public User user { get; set; }
        public int UserId { get; set; }

        public int MovieId { get; set; }
        public Movie movie { get; set; }
    }
}
