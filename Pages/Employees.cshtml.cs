using CompanyWeb.Models.CompanyDB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace CompanyWeb.Pages
{
    public class EmployeesModel : PageModel
    {
        private readonly CompanyContext _context;

        public List<Employee>? Employees { get; set; }

        public EmployeesModel(CompanyContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Employees = _context.Employees
                        .ToList();
        }
    }
}
