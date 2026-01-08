using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models
{
    public class Status
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Value { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int? InputBy { get; set; } = 1;
        public DateTime InputDate { get; set; } = DateTime.Now;
        public int? ModifyBy { get; set; } = null!;
        public DateTime? ModifyDate { get; set; } = null!;
    }
}
