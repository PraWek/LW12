using Microsoft.AspNetCore.Mvc.RazorPages;
using CellularCompany.Data;

namespace CellularCompany.Pages
{
    /// <summary>
    /// модель главной страницы
    /// </summary>
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// количество клиентов
        /// </summary>
        public int CustomerCount { get; set; }

        /// <summary>
        /// количество тарифных планов
        /// </summary>
        public int PlanCount { get; set; }

        /// <summary>
        /// количество контрактов
        /// </summary>
        public int ContractCount { get; set; }

        /// <summary>
        /// инициализирует модель главной страницы
        /// </summary>
        /// <param name="context">контекст базы данных</param>
        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// обрабатывает GET-запрос
        /// </summary>
        public void OnGet()
        {
            CustomerCount = _context.Customers.Count();
            PlanCount = _context.Plans.Count();
            ContractCount = _context.Contracts.Count();
        }
    }
}
