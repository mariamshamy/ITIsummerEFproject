using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Models
{
    internal class Projects
    {

        public int ProjectId { get; set; }

        public string Name { get; set; } = null!;

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public virtual ICollection<EmployeeProjects> EmployeeProjects { get; set; } = new List<EmployeeProjects>();
    }
}
