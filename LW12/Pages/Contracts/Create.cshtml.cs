using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Contracts
{
    /// <summary>
    /// модель страницы создания контракта
    /// </summary>
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные контракта
        /// </summary>
        [BindProperty]
        public Contract Contract { get; set; } = new();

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
        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// обрабатывает GET-запрос
        /// </summary>
        public async Task OnGetAsync()
        {
            await LoadSelectListsAsync();
            Contract.StartDate = DateTime.UtcNow;
            Contract.IsActive = true;
        }

        /// <summary>
        /// обрабатывает POST-запрос создания контракта
        /// </summary>
        /// <returns>результат перенаправления или страница с ошибками</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadSelectListsAsync();
                return Page();
            }

            _context.Contracts.Add(Contract);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        /// <summary>
        /// загружает списки для выпадающих меню
        /// </summary>
        private async Task LoadSelectListsAsync()
        {
            var customers = await _context.Customers.OrderBy(c => c.FullName).ToListAsync();
            var plans = await _context.Plans.Where(p => p.IsActive).OrderBy(p => p.Name).ToListAsync();

            CustomerList = new SelectList(customers, "Id", "FullName");
            PlanList = new SelectList(plans, "Id", "Name");
        }
    }
}
