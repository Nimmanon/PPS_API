using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class StatusVM
    {
        public int PackingStatusID { get; set; }
        public string PackingStatusName { get; set; }

        public decimal? PlanQty { get; set; }

        public string? PpReceiveToShelf { get; set; }
    }
}
