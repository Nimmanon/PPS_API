using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class PcPrepareSupplyPrepareOrderLineAssVM
    {
        public long ProductionOrderId { get; set; }
        public DateTime? PpIssueDateTime { get; set; }
        public DateTime? PpReceiveDateTime { get; set; }
        public int OsPoStatus { get; set; }
        public string Status { get; set; }

        public int PackingStatusID { get; set; }
        public string PackingStatusName { get; set; }
        public string PpIssueByName { get; set; }
        public string PpReceiveByName { get; set; }

        // เพิ่ม field จาก entity
        public string ProductId { get; set; }
        public string ProductText { get; set; }
        public decimal? PlanedQty { get; set; }
        public string PpIssueBy { get; set; }
        public string PpReceiveBy { get; set; }
        public string PpReceiveToShelf { get; set; }

        
    }


}
