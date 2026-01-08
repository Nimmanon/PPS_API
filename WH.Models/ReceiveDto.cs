using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models
{
    public class ReceiveDto
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string Location { get; set; }
        public string Group { get; set; }
        public virtual Status Status { get; set; } = null!;
        public decimal Qty { get; set; }
        //public string Unit { get; set; }     
        public DateTime InputDate { get; set; }
        //public DateTime DueDate { get; set; }       
    }
}
