using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WH.Models.ViewModels
{
    public class UserSearch
    {
        public virtual MasterListVM? Organize { get; set; } = null!;
        public virtual MasterListVM? Group { get; set; } = null!;
    }
}
