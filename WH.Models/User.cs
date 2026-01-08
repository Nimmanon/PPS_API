using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WH.Models
{
    public class User
    {
        public int Id { get; set; }
        public virtual Group Group { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
        public byte[] Token { get; set; } = Array.Empty<byte>();
        public bool IsActive { get; set; } = true;
        public bool IsFirstLogin { get; set; } = true;
        public string? RefCode { get; set; } = string.Empty;
        public int InputBy { get; set; } = 1;
        public DateTime InputDate { get; set; } = DateTime.Now;
        public int? ModifyBy { get; set; }
        public DateTime? ModifyDate { get; set; }
        public bool IsAdmin { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
