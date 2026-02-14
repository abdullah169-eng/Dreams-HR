using Dreams.HR.DAL.Model;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Dreams.HR.PL.Models.Employee
{
    public class EmployeeViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name Is Required!")]
        public string Name { get; set; }
        [Range(25, 60, ErrorMessage = "Age Should be Between 25 and 60")]
        public int? Age { get; set; }
        [RegularExpression(@"^[0-9]{1,3}-[A-Za-z]{3,10}-[A-Za-z]{3,10}-[A-Za-z]{3,10}$",
                           ErrorMessage = "Address Should be like 123-Street-City-County")]
        public string Address { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Salary Is Required!")]
        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        [DisplayName("Hiring Date")]
        public DateTime HiringDate { get; set; }
        public int? WorkForId { get; set; }
        public Department? WorkFor { get; set; }
        public string? ImageName { get; set; }
        public IFormFile? Image {  get; set; }
    }
}
