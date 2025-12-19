using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;
using CellularCompany.Models;

namespace CellularCompany.Pages.Customers
{
    /// <summary>
    /// модель страницы удаления клиента
    /// </summary>
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// данные клиента
        /// </summary>
        public Customer Customer { get; set; } = null!;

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
        /// <param name="id">идентификатор клиента</param>
        /// <returns>страница или NotFound</returns>
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound();

            Customer = customer;
            return Page();
        }

        /// <summary>
        /// обрабатывает POST-запрос удаления клиента
        /// </summary>
        /// <param name="id">идентификатор клиента</param>
        /// <returns>результат перенаправления</returns>
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("./Index");
        }
    }
}
