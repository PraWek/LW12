using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Plans
{
    /// <summary>
    /// модель страницы создания тарифного плана
    /// </summary>
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные тарифного плана
        /// </summary>
        [BindProperty]
        public Plan Plan { get; set; } = new();

        /// <summary>
        /// инициализирует модель страницы
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// обрабатывает GET-запрос
        /// </summary>
        public void OnGet()
        {
            Plan.IsActive = true;
        }

        /// <summary>
        /// обрабатывает POST-запрос создания тарифа
        /// </summary>
        /// <returns>результат перенаправления или страница с ошибками</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Plans.Add(Plan);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
