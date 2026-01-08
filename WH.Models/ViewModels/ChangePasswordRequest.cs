using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class ChangePasswordRequest
    {
        public int Id { get; set; }
        public string? NewPassword { get; set; } = string.Empty;
        public string? OldPassword { get; set; } = string.Empty;
        public int InputBy { get; set; } = 0;
    }
}
