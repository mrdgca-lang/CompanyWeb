using CompanyWeb.Models.CompanyDB;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;


namespace CompanyWeb.Pages
{
    public class EmployeesByDepartmentModel : PageModel
    {
        private readonly CompanyContext _context;

        public List<DepartmentEmployeeCount>? EmployeesDep { get; set; }
        //public List<Department>? Department { get; set; }

        public EmployeesByDepartmentModel(CompanyContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            EmployeesDep = _context.Departments
                            .Select(d => new DepartmentEmployeeCount
                            {
                                DepartmentName = d.DepartmentName,
                                EmployeeCount = d.Employees.Count()
                            })
                            .ToList();
        }

        public class DepartmentEmployeeCount
        {
            public string? DepartmentName { get; set; }
            public int? EmployeeCount { get; set; }
        }
    }
}
