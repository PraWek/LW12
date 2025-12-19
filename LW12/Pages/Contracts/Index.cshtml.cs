using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Contracts
{
    /// <summary>
    /// модель страницы списка контрактов
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// список контрактов
        /// </summary>
        public IList<Contract> Contracts { get; set; } = new List<Contract>();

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
            Contracts = await _context.Contracts
                .Include(c => c.Customer)
                .Include(c => c.Plan)
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();
        }
    }
}
