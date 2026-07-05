using System.ComponentModel.DataAnnotations;

namespace ERPSystem.Models
{
    public class RegistrationViewModel
    {


        [Required]
        [Display(Name="Employee Name")]
        [StringLength(50,ErrorMessage = "Name cannot be longer than 50 characters")]
        public String EmployeeName { get; set; }

        

        [Required]
        [Display(Name="Gender")]
        public string Gender { get; set; }

        [Required]
        [Display(Name ="Mobile Number")]
        public string MobileNumber { get; set; }

        [Required]
        [Display(Name = "Date Of Birth")]
        public DateTime BirthDate { get; set; }
        [Required]
        [Display(Name = "AlternateNumber")]
        public string AlternateNumber { get; set; }
        [Required]
        [Display(Name ="City ID")]
        public int CityId { get; set; }
        [Required]
        [Display(Name ="Employee Code")]
        public string EmployeeCode { get; set; }

        [Required]
        [Display(Name ="Profile Photo")]
        public IFormFile ProfilePhoto { get; set; }

        [Required]
        [Display(Name ="Branch Id")]
        public int BranchId {  get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage ="Confirm Password is requried")]
        [Compare("Password",ErrorMessage ="Password Are not Matching")]
        public string ConfirmPassword { get; set; }

        [Required]
        [Display(Name = "Username / Email")]
        public string Username { get; set; }
    }
}
