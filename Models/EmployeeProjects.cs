using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Models
{
    internal class EmployeeProjects
    {
        public int EmployeeId { get; set; }

        public int ProjectId { get; set; }

        public string Role { get; set; } = null!;

        public virtual Employee Employee { get; set; } = null!;

        public virtual Projects Project { get; set; } = null!;
    }
}
