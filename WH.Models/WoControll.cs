using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models
{
    public class WoControll
    {
        public int Id { get; set; }
        public int Wo { get; set; }
        public decimal Qty { get; set; } = 0;
        public decimal IssueQty { get; set; } = 0;
        public virtual Status Status { get; set; } = null!;
        public bool IsIssued { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int? InputBy { get; set; } = 1;
        public DateTime InputDate { get; set; } = DateTime.Now;
        public int? ModifyBy { get; set; } = null!;
        public DateTime? ModifyDate { get; set; } = null!;
    }
}
