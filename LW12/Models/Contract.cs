using System.ComponentModel.DataAnnotations;

namespace CellularCompany.Models
{
    /// <summary>
    /// представляет контракт между клиентом и компанией
    /// </summary>
    public class Contract
    {
        /// <summary>
        /// уникальный идентификатор контракта
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// номер контракта
        /// </summary>
        [Required(ErrorMessage = "Номер контракта обязателен")]
        [Display(Name = "Номер контракта")]
        [StringLength(20, ErrorMessage = "Номер контракта не должен превышать 20 символов")]
        public string ContractNumber { get; set; } = string.Empty;

        /// <summary>
        /// идентификатор клиента
        /// </summary>
        [Required(ErrorMessage = "Клиент обязателен")]
        [Display(Name = "Клиент")]
        public int CustomerId { get; set; }

        /// <summary>
        /// клиент контракта
        /// </summary>
        public virtual Customer? Customer { get; set; }

        /// <summary>
        /// идентификатор тарифного плана
        /// </summary>
        [Required(ErrorMessage = "Тарифный план обязателен")]
        [Display(Name = "Тарифный план")]
        public int PlanId { get; set; }

        /// <summary>
        /// тарифный план контракта
        /// </summary>
        public virtual Plan? Plan { get; set; }

        /// <summary>
        /// дата начала контракта
        /// </summary>
        [Required(ErrorMessage = "Дата начала обязательна")]
        [Display(Name = "Дата начала")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// дата окончания контракта
        /// </summary>
        [Display(Name = "Дата окончания")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// признак активности контракта
        /// </summary>
        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;
    }
}
