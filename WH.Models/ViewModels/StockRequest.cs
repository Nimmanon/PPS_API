using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class StockRequest
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public virtual MasterListVM? Location { get; set; } = null!;
        public virtual MasterListVM? Group { get; set; } = null!;
        public int? WorkOrder { get; set; }
        public int? InputBy { get; set; } = 1;
    }
}
