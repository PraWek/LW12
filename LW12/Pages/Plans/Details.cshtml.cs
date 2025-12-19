using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Plans
{
    /// <summary>
    /// модель страницы просмотра тарифного плана
    /// </summary>
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные тарифного плана
        /// </summary>
        public Plan Plan { get; set; } = null!;

        /// <summary>
        /// инициализирует модель страницы
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// обрабатывает GET-запрос
        /// </summary>
        /// <param name="id">идентификатор тарифа</param>
        /// <returns>страница или NotFound</returns>
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan == null)
                return NotFound();

            Plan = plan;
            return Page();
        }
    }
}
