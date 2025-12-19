using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Plans
{
    /// <summary>
    /// модель страницы списка тарифных планов
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// список тарифных планов
        /// </summary>
        public IList<Plan> Plans { get; set; } = new List<Plan>();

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
            Plans = await _context.Plans.OrderBy(p => p.Name).ToListAsync();
        }
    }
}
