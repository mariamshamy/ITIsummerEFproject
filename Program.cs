
using project.Data;
using project.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;
using System.Collections.Generic;

namespace problrm
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            bool invalid = true;
            do
            {
                Console.WriteLine("Enter \n 1 to Add\n 2 to Display\n 3 to exit\n 4 to Update\n 5 to Delete\n");
                int option = int.Parse(Console.ReadLine());
                if (option == 1)
                {

                    bool v = true;
                    do
                    {
                        Console.WriteLine("Enter \n 1 to Add Employee\n 2 to Add Department\n 3 to Add project");
                        int table = int.Parse(Console.ReadLine());
                        switch (table)
                        {
                            case 1:
                                v = false;
                                Console.WriteLine("enter the employee data: \n first name: ");
                                string fname = Console.ReadLine();
                                Console.WriteLine(" last name: ");
                                string lname = Console.ReadLine();
                                Console.WriteLine("DepartmentID");
                                int depId = int.Parse(Console.ReadLine());

                                AddEmp(fname, lname, depId);
                                break;
                            case 2:
                                v = false;
                                Console.WriteLine("enter department name: ");
                                string depname = Console.ReadLine();
                                AddDep(depname);
                                break;
                            case 3:
                                v = false;
                                Console.WriteLine("enter project data: \n project name:");
                                string projname = Console.ReadLine();
                                Console.WriteLine(" startDate (dateformat: 2025-09-08): ");
                                var st = DateOnly.Parse(Console.ReadLine());
                                Console.WriteLine("EndDate (dateformat: 2025-09-08): ");
                                var end = DateOnly.Parse(Console.ReadLine());
                                
                                addproj(projname, st, end);
                                break;
                        }
                    } while (v);
                }
                else if (option == 2)
                {
                    bool v = true;
                    do
                    {
                        Console.WriteLine("Enter \n 1 to Display Employee\n 2 to Display Department\n 3 to Display project");
                        int table = int.Parse(Console.ReadLine());

                        switch (table)
                        {
                            case 1:
                                v = false;
                                using (var db = new CompanyDbContext1())
                                {
                                    var list = db.Employees
                                                 .Include(d => d.Department)
                                                 .Include(x => x.EmployeeProjects)
                                                 .ThenInclude(ep => ep.Project)
                                                 .OrderBy(e => e.EmployeeId)
                                                 .ToList();

                                    foreach (var e in list) 
                                    {
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                        Console.WriteLine($"Employee Id: {e.EmployeeId} |full name: {e.FirstName} {e.LastName} |department id: {e.DepartmentId} |department name: {e.Department.Name}");                                        
                                        foreach (var p in e.EmployeeProjects)
                                        {
                                            Console.WriteLine($"Project Id: {p.ProjectId} |Project name: {p.Project.Name} |Role: {p.Role}");
                                        }
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                    }
                                }
                                break;
                            case 2:
                                v = false;
                                using (var db = new CompanyDbContext1())
                                {
                                    var list = db.Departments
                                                 .OrderBy(d => d.DepartmentId)
                                                 .Include(d => d.Employees)
                                                 .ToList();

                                    foreach (var d in list)
                                    {
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                        Console.WriteLine($"Department Id :{d.DepartmentId} |Department name: {d.Name}");
                                        foreach (var e in d.Employees)
                                        {
                                            Console.WriteLine($"Employee Id :{e.EmployeeId} |full name: {e.FirstName} {e.LastName}");
                                        }
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                    }
                                }
                                break;
                            case 3:
                                v = false;
                                using (var db = new CompanyDbContext1())
                                {
                                    var list = db.Projects
                                                 .Include(d => d.EmployeeProjects)
                                                 .ThenInclude(ep => ep.Employee)
                                                 .OrderBy(d => d.ProjectId)
                                                 .ToList();

                                    foreach (var d in list)
                                    {
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                        Console.WriteLine($"project Id :{d.ProjectId} |project name: {d.Name} |StartDate: {d.StartDate} |EndDate: {d.EndDate}");
                                        foreach (var e in d.EmployeeProjects)
                                        {
                                            Console.WriteLine($"Employee Id :{e.EmployeeId} |full name: {e.Employee.FirstName} {e.Employee.LastName} |Role: {e.Role}");
                                        }
                                        Console.WriteLine("------------------------------------------------------------------------------------");
                                    }
                                }
                                break;
                        }
                    } while (v);
                }
                else if (option == 4)
                {
                    bool v = true;
                    do
                    {
                        Console.WriteLine("Enter \n 1 to Update Employee\n 2 to Update Department\n 3 to Update project");
                        int table = int.Parse(Console.ReadLine());
                        switch (table)
                        {
                            case 1:
                                v = false;
                                bool empChoise = true;
                                do
                                {
                                    Console.WriteLine("Enter \n 1 to Update in Employee data" +
                                        "\n 2 to Assign Employee to Department " +
                                        "\n 3 to Assign Employee To Project " +
                                        "\n 4 to Remove Employee From Project");

                                    int chos = int.Parse(Console.ReadLine());
                                    switch (chos)
                                    {
                                        case 1:
                                            empChoise = false;

                                            Console.WriteLine("enter the ID of Employee");
                                            int eid = int.Parse(Console.ReadLine());
                                            Console.WriteLine("enter the new data \n first name: ");
                                            string fname = Console.ReadLine();
                                            Console.WriteLine("last name");
                                            string lname = Console.ReadLine();
                                            Console.WriteLine("department id");
                                            int depid = int.Parse(Console.ReadLine());

                                            updateEmp(eid, fname, lname, depid);
                                            break;
                                        case 2:
                                            empChoise = false;

                                            Console.WriteLine("enter the ID of Employee");
                                            eid = int.Parse(Console.ReadLine());
                                            Console.WriteLine("enter the ID of Department");
                                            int departid = int.Parse(Console.ReadLine());

                                            assignEmpToDep(eid, departid);
                                            break;
                                        case 3:
                                            empChoise = false;

                                            Console.WriteLine("enter the ID of Employee");
                                            eid = int.Parse(Console.ReadLine());
                                            Console.WriteLine("enter the ID of Project");
                                            int projID = int.Parse(Console.ReadLine());
                                            Console.WriteLine("enter the Role ");
                                            string role = Console.ReadLine();

                                            assignEmpToProj(eid, projID, role);
                                            break;
                                        case 4:
                                            empChoise = false;

                                            Console.WriteLine("enter the ID of Employee");
                                            eid = int.Parse(Console.ReadLine());
                                            Console.WriteLine("enter the ID of Project");
                                            projID = int.Parse(Console.ReadLine());

                                            removeEmpFromProj(eid, projID);
                                            break;
                                    }
                                } while (empChoise);
                                break;
                            case 2:
                                v = false;

                                Console.WriteLine("enter the ID of Department");
                                int id = int.Parse(Console.ReadLine());
                                Console.WriteLine("enter the new data \n Department name: ");
                                string name = Console.ReadLine();

                                updateDep(id, name);
                                break;
                            case 3:
                                v = false;

                                Console.WriteLine("enter the ID of Project");
                                id = int.Parse(Console.ReadLine());
                                Console.WriteLine("enter the new data \n Project name: ");
                                name = Console.ReadLine();
                                Console.WriteLine("start date: ");
                                DateOnly st = DateOnly.Parse(Console.ReadLine());
                                Console.WriteLine("end date: ");
                                DateOnly end = DateOnly.Parse(Console.ReadLine());

                                updateProj(id, name,st,end);
                                break;
                        }
                    } while (v);
                }
                else if (option == 5)
                {
                    bool v = true;
                    do
                    {
                        Console.WriteLine("Enter \n 1 to Delete Employee\n 2 to Delete Department\n 3 to Delete project");
                        int table = int.Parse(Console.ReadLine());
                        switch (table)
                        {
                            case 1:
                                v = false;

                                Console.WriteLine("enter the ID of Employee");
                                int id = int.Parse(Console.ReadLine());

                                deleteEmp(id);
                                break;
                            case 2:
                                v = false;

                                Console.WriteLine("enter the ID of Department");
                                id = int.Parse(Console.ReadLine());

                                deleteDep(id);
                                break;
                            case 3:
                                v = false;

                                Console.WriteLine("enter the ID of Project");
                                id = int.Parse(Console.ReadLine());

                                deleteProj(id);
                                break;
                        }
                    } while (v);
                }
                else invalid = false;
            } while (invalid);
        }
        public static void AddEmp(string f, string l, int depid)
        {
            using (var db = new CompanyDbContext1())
            {
                var emp = new Employee
                {
                    FirstName = f,
                    LastName = l,
                    DepartmentId = depid
                };

                db.Employees.Add(emp);
                db.SaveChanges();

                Console.WriteLine("Employee added successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
        public static void deleteEmp(int id)
        {
            using (var context = new CompanyDbContext1())
            {
                var emp = context.Employees
                .Where(e => e.EmployeeId == id)
                .FirstOrDefault();
                if (emp != null)
                {
                    context.Employees.Remove(emp);
                    context.SaveChanges();
                    Console.WriteLine("Employee Removed successfully");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
                else
                {
                    Console.WriteLine("Employee not found");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
            }
        }
        public static void updateEmp(int id, string f, string l, int depid)
        {
            using (var context = new CompanyDbContext1())
            {
                var emp = context.Employees
                .Where(e => e.EmployeeId == id)
                .FirstOrDefault();

                if (emp != null)
                {
                    emp.FirstName = f;
                    emp.LastName = l;
                    emp.DepartmentId = depid;

                    context.SaveChanges();
                    Console.WriteLine("Employee Updated successfully");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
                else
                {
                    Console.WriteLine("Employee not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
            }
        }
        public static void assignEmpToDep(int empId, int depId)
        {
            using var db = new CompanyDbContext1();
            {
                var emp = db.Employees
                    .FirstOrDefault(e => e.EmployeeId == empId);

                if (emp is null) 
                {
                    Console.WriteLine("Employee not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }
                if (!db.Departments.Any(d => d.DepartmentId == depId)) 
                {
                    Console.WriteLine("Department not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }

                emp.DepartmentId = depId;
                db.SaveChanges();
                Console.WriteLine("Assignment done successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
        public static void assignEmpToProj(int empId, int projectId, string role)
        {
            using var db = new CompanyDbContext1();
            {

                if (!db.Employees.Any(e => e.EmployeeId == empId))
                {
                    Console.WriteLine("Employee not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }
                if (!db.Projects.Any(p => p.ProjectId == projectId)) 
                {
                    Console.WriteLine("Project not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }

                bool exists = db.EmployeeProjects.Any(ep => ep.EmployeeId == empId && ep.ProjectId == projectId);
                if (exists)
                { 
                    Console.WriteLine("Already assigned.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }

                EmployeeProjects link = new EmployeeProjects
                {
                    EmployeeId = empId, ProjectId = projectId, Role = role 
                };

                db.EmployeeProjects.Add(link);
                db.SaveChanges();
                Console.WriteLine("Assignment done successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
        public static void removeEmpFromProj(int empId, int projectId)
        {
            using var db = new CompanyDbContext1();
            {
                var link = db.EmployeeProjects.FirstOrDefault(ep => ep.EmployeeId == empId && ep.ProjectId == projectId);

                if (link is null)
                {
                    Console.WriteLine("Assignment not found.");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                    return;
                }
                else
                {
                    db.EmployeeProjects.Remove(link);
                    db.SaveChanges();
                    Console.WriteLine("Assignment done successfully");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
            } 
        }
        public static void AddDep(string name)
        {
            using (var db = new CompanyDbContext1())
            {
                var department = new Department
                {
                    Name= name
                };

                db.Departments.Add(department);
                db.SaveChanges();

                Console.WriteLine("Department added successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
        public static void deleteDep(int id)
        {
            using (var context = new CompanyDbContext1())
            {
                var dep = context.Departments
                .Include(d => d.Employees)
                .Where(d => d.DepartmentId == id)
                .FirstOrDefault();
                if (dep != null)
                {
                    if (dep.Employees.Any())
                    {
                        Console.WriteLine("Can not delete this Department because it has related employees.");
                        Console.WriteLine("---------------------------------------------------------------------------------------");
                    }
                    else
                    {
                        context.Departments.Remove(dep);
                        context.SaveChanges();
                        Console.WriteLine("Department Removed successfully");
                        Console.WriteLine("---------------------------------------------------------------------------------------");
                    }
                }
                else
                {
                    Console.WriteLine("Department not found");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
            }
        }
        public static void updateDep(int id, string name)
        {
            using (var context = new CompanyDbContext1())
            {
                var dep = context.Departments
                               .Where(d => d.DepartmentId == id)
                               .FirstOrDefault();
                if (dep != null)
                {
                    dep.Name = name;
                }

                context.SaveChanges();
                Console.WriteLine("Department Updated successfully");
                Console.WriteLine("---------------------------------------------------------------------------------");
            }
        }
        public static void addproj(string projname, DateOnly st, DateOnly end)
        {
            using (var db = new CompanyDbContext1())
            {
                var project = new Projects
                {
                    Name = projname,
                    EndDate = end,
                    StartDate = st
                };
                db.Projects.Add(project);
                db.SaveChanges();

                Console.WriteLine("project added successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
        public static void deleteProj(int id)
        {
            using (var context = new CompanyDbContext1())
            {
                var proj = context.Projects
                .Where(d => d.ProjectId == id)
                .FirstOrDefault();
                if (proj != null)
                {
                    context.Projects.Remove(proj);
                    context.SaveChanges();
                    Console.WriteLine("project Removed successfully");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
                else
                {
                    Console.WriteLine("project not found");
                    Console.WriteLine("---------------------------------------------------------------------------------------");
                }
            }
        }
        public static void updateProj(int id, string name, DateOnly st, DateOnly end)
        {
            using (var context = new CompanyDbContext1())
            {
                var proj = context.Projects
                .Where(d => d.ProjectId == id)
                .FirstOrDefault();
                if (proj != null)
                {
                    proj.Name=name;
                    proj.StartDate = st;
                    proj.EndDate = end;
                }

                context.SaveChanges();
                Console.WriteLine("project updated successfully");
                Console.WriteLine("---------------------------------------------------------------------------------------");
            }
        }
    }
}
