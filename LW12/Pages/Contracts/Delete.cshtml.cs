using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Contracts
{
    /// <summary>
    /// модель страницы удаления контракта
    /// </summary>
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные контракта
        /// </summary>
        public Contract Contract { get; set; } = null!;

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
        /// <param name="id">идентификатор контракта</param>
        /// <returns>страница или NotFound</returns>
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var contract = await _context.Contracts
                .Include(c => c.Customer)
                .Include(c => c.Plan)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contract == null)
                return NotFound();

            Contract = contract;
            return Page();
        }

        /// <summary>
        /// обрабатывает POST-запрос удаления контракта
        /// </summary>
        /// <param name="id">идентификатор контракта</param>
        /// <returns>результат перенаправления</returns>
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var contract = await _context.Contracts.FindAsync(id);
            if (contract != null)
            {
                _context.Contracts.Remove(contract);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
