using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CellularCompany.Models
{
    /// <summary>
    /// представляет тарифный план сотовой компании
    /// </summary>
    public class Plan
    {
        /// <summary>
        /// уникальный идентификатор тарифного плана
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// название тарифного плана
        /// </summary>
        [Required(ErrorMessage = "Название плана обязательно")]
        [Display(Name = "Название")]
        [StringLength(50, ErrorMessage = "Название не должно превышать 50 символов")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// описание тарифного плана
        /// </summary>
        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
        public string? Description { get; set; }

        /// <summary>
        /// ежемесячная стоимость тарифа в рублях
        /// </summary>
        [Required(ErrorMessage = "Цена обязательна")]
        [Display(Name = "Цена (руб/мес)")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100000, ErrorMessage = "Цена должна быть от 0 до 100000")]
        public decimal MonthlyPrice { get; set; }

        /// <summary>
        /// количество минут в тарифе
        /// </summary>
        [Display(Name = "Минуты")]
        [Range(0, 100000, ErrorMessage = "Минуты должны быть от 0 до 100000")]
        public int Minutes { get; set; }

        /// <summary>
        /// количество гигабайт интернет-трафика
        /// </summary>
        [Display(Name = "Интернет (ГБ)")]
        [Range(0, 1000, ErrorMessage = "Интернет должен быть от 0 до 1000 ГБ")]
        public int DataGb { get; set; }

        /// <summary>
        /// количество SMS в тарифе
        /// </summary>
        [Display(Name = "SMS")]
        [Range(0, 10000, ErrorMessage = "SMS должны быть от 0 до 10000")]
        public int Sms { get; set; }

        /// <summary>
        /// признак активности тарифного плана
        /// </summary>
        [Display(Name = "Активен")]
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// контракты с данным тарифом
        /// </summary>
        public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
