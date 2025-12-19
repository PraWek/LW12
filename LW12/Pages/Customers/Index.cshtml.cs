using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Customers
{
    /// <summary>
    /// модель страницы списка клиентов
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// список клиентов
        /// </summary>
        public IList<Customer> Customers { get; set; } = new List<Customer>();

        /// <summary>
        /// инициализирует модель страницы
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// обрабатывает GET-запрос
        /// </summary>
        public async Task OnGetAsync()
        {
            Customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
        }
    }
}
