using Kiemtra2.Models;

namespace Kiemtra2.Data
{
    public class sdata
    {
        public static List<Department> departments = new List<Department>
        {
            new Department {DepartmentId = 1, DepartmentName = "a", Location ="a", Budget =10000},
            new Department {DepartmentId = 2, DepartmentName = "b", Location ="b", Budget =10000}
        };
        public static List<Employee> employees = new List<Employee>
        {
            new Employee {EmployeeId = 1, Name = "a", Position ="a", Salary =10000, DepartmentId = 1},
            new Employee {EmployeeId = 2, Name = "a", Position ="a", Salary =10000, DepartmentId = 1},
            new Employee {EmployeeId = 3, Name = "a", Position ="a", Salary =10000, DepartmentId = 2},
            new Employee {EmployeeId = 4, Name = "a", Position ="a", Salary =10000, DepartmentId = 2},
        };

    }
}
