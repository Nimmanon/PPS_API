using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class UserResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? LastName { get; set; } = "";       
        public virtual Group Group { get; set; } = null!;        
        public byte[] Token { get; set; } = Array.Empty<byte>();
        public bool IsActive { get; set; }
        public bool IsAdmin { get; set; } = false;
        public bool IsFirstLogin { get; set; } = true;
        public string? RefCode { get; set; } = string.Empty;
    }
}
