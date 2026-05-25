using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class EventIdea
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string TargetAudience { get; set; } = "";
        public string ActivityType { get; set; } = "";
        public int Duration { get; set; }
        public string Status { get; set; } = "pending";
    }
}
