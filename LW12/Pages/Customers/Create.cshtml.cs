using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Customers
{
    /// <summary>
    /// модель страницы создания клиента
    /// </summary>
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные клиента
        /// </summary>
        [BindProperty]
        public Customer Customer { get; set; } = new();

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
            Customer.RegistrationDate = DateTime.UtcNow;
        }

        /// <summary>
        /// обрабатывает POST-запрос создания клиента
        /// </summary>
        /// <returns>результат перенаправления или страница с ошибками</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Customers.Add(Customer);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
