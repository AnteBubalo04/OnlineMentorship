using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class MentorPodrucje
    {
        
        public int MentorId { get; set; }
        public int PodrucjeId { get; set; }

        public virtual Mentor? Mentor { get; set; }
        public virtual Podrucje? Podrucje { get; set; }
    }


}
