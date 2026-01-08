using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class ReportDetailVM
    {
        public int WorkOrder { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public virtual Location Location { get; set; } = null!;
        public virtual Status Status { get; set; } = null!;
        //public virtual Unit Unit { get; set; } = null!;
        public virtual Group Group { get; set; } = null!;
        public decimal InQty { get; set; }
        public decimal OutQty { get; set; } 



    }
}
