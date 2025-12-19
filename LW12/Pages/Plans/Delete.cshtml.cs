using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Plans
{
    /// <summary>
    /// модель страницы удаления тарифного плана
    /// </summary>
    public class DeleteModel : PageModel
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
        public DeleteModel(ApplicationDbContext context)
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

        /// <summary>
        /// обрабатывает POST-запрос удаления тарифа
        /// </summary>
        /// <param name="id">идентификатор тарифа</param>
        /// <returns>результат перенаправления</returns>
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan != null)
            {
                _context.Plans.Remove(plan);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
