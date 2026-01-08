using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class DumpdataSapProductionOrderHeaderVM
    {
        public long ProductionOrderId { get; set; }

        public long ProductionLotId { get; set; }

        public int ProductionOrderStatusId { get; set; }

        public string? ProductionOrderStatusText { get; set; }

        public long ProductionRequestId { get; set; }

        public bool MainOrder { get; set; }

        public string? So { get; set; }

        public string? Wo { get; set; }

        public string? ProductSpecificationId { get; set; }

        public string? ReleasedExecutionModelId { get; set; }

        public string? ReleasedExecutionModelVersionId { get; set; }

        public string? ProductId { get; set; }

        public string? ProductText { get; set; }

        public string? ProductCategoryId { get; set; }      

        public decimal PlanedQty { get; set; }

        public decimal FullfillQty { get; set; }

        public decimal ScrapFactor { get; set; }

        public decimal OpenQty { get; set; }      

        public int AsConsumtionMatStatus { get; set; }

        public int SmConsumtionMatStatus { get; set; }
        
    }
}
