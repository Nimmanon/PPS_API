using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class RegisterRequest
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public virtual Group Group { get; set; } = null!;
        public virtual MasterListVM? Organize { get; set; } = null!;
        public virtual MasterListVM? Company { get; set; } = null!;
    }
}
