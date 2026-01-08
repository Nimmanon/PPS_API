using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class AuthResponse
    {
        public int Id { get; set; }
        public virtual Group Group { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expire { get; set; }
        public bool IsFirstLogin { get; set; } = true;
        public string? RefCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
