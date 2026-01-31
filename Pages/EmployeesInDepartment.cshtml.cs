using CompanyWeb.Models.CompanyDB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CompanyWeb.Pages
{
    public class EmployeesInDepartmentModel : PageModel
    {
        private readonly CompanyContext _context;

        public List<Department>? Department { get; set; }

        public EmployeesInDepartmentModel(CompanyContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Department = _context.Departments
                        .Include(d => d.Employees)
                        .ToList();
        }
    }
}
