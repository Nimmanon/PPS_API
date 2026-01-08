using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models
{
    public class Employee
    {
        public int Id { get; set; }      
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int EmployeeCode { get; set; }
        public bool IsActive { get; set; } = true;
        public int? InputBy { get; set; } = 1;
        public DateTime InputDate { get; set; } = DateTime.Now;
        public int? ModifyBy { get; set; } = null!;
        public DateTime? ModifyDate { get; set; } = null!;
    }
}
