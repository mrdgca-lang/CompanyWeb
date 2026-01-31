using CompanyWeb.Models.CompanyDB;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CompanyWeb.Pages
{
    public class DepartmentsModel : PageModel
    {
        private readonly CompanyContext _context;

        public List<Department>? Departments { get; set; }

        public DepartmentsModel(CompanyContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
            Departments = _context.Departments
                            .ToList();
        }
    }
}
