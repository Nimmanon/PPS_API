using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class ReceiveResponse
    {
        public int WorkOrder { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;

        public string Product { get; set; } = string.Empty;
        public int Aging { get; set; }
        public bool IsCheck { get; set; } = false;
    }
}
