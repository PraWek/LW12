using System.ComponentModel.DataAnnotations;

namespace CellularCompany.Models
{
    /// <summary>
    /// представляет клиента сотовой компании
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// уникальный идентификатор клиента
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// полное имя клиента
        /// </summary>
        [Required(ErrorMessage = "Имя обязательно")]
        [Display(Name = "ФИО")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// номер телефона клиента
        /// </summary>
        [Required(ErrorMessage = "Номер телефона обязателен")]
        [Display(Name = "Номер телефона")]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        [StringLength(20, ErrorMessage = "Номер телефона не должен превышать 20 символов")]
        public string PhoneNumber { get; set; } = string.Empty;

        /// <summary>
        /// адрес электронной почты клиента
        /// </summary>
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [StringLength(100, ErrorMessage = "Email не должен превышать 100 символов")]
        public string? Email { get; set; }

        /// <summary>
        /// дата регистрации клиента
        /// </summary>
        [Display(Name = "Дата регистрации")]
        [DataType(DataType.Date)]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// контракты клиента
        /// </summary>
        public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();
    }
}
