using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ERPSystem_Dtos
{
    public class ChangePasswordDto
    {

        [Required(ErrorMessage ="Current Password Is Requried")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage ="new Password is Requried")]
        public string Password { get; set; }
        [Required(ErrorMessage ="Confirm Password is Requried")]
        [Compare("Password",ErrorMessage ="Password not Match")]
        public string ConfirmPassword { get; set; }
    }
}
