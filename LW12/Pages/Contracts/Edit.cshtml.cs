using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Contracts
{
    /// <summary>
    /// модель страницы редактирования контракта
    /// </summary>
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные контракта
        /// </summary>
        [BindProperty]
        public Contract Contract { get; set; } = null!;

        /// <summary>
        /// список клиентов для выбора
        /// </summary>
        public SelectList CustomerList { get; set; } = null!;

        /// <summary>
        /// список тарифов для выбора
        /// </summary>
        public SelectList PlanList { get; set; } = null!;

        /// <summary>
        /// инициализирует модель страницы
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public EditModel(ApplicationDbContext context)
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
            var contract = await _context.Contracts.FindAsync(id);
            if (contract == null)
                return NotFound();

            Contract = contract;
            await LoadSelectListsAsync();
            return Page();
        }

        /// <summary>
        /// обрабатывает POST-запрос обновления контракта
        /// </summary>
        /// <returns>результат перенаправления или страница с ошибками</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                return Page();
            }

            _context.Attach(Contract).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Contracts.AnyAsync(c => c.Id == Contract.Id))
                    return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }

        /// <summary>
        /// загружает списки для выпадающих меню
        /// </summary>
        private async Task LoadSelectListsAsync()
        {
            var customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
            var plans = await _context.Plans.OrderBy(p => p.Name).ToListAsync();

            CustomerList = new SelectList(customers, "Id", "FullName");
            PlanList = new SelectList(plans, "Id", "Name");
        }
    }
}
