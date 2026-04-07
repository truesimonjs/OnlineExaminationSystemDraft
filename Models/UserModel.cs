using System.ComponentModel.DataAnnotations;

namespace OnlineExaminationSystemDraft.Models
{
    public class UserModel
    {
        [Display(Name = "username")]
        [Required(ErrorMessage = "must pick a username")]
        public string? Username { get; set; }
        [Display(Name = "password")]
        [Required(ErrorMessage = "must pick a password")]
        [MinLength(8)]
        [FullfillsPasswordReq(ErrorMessage ="must contain upper case, lower case, and numbers")]
        public string? Password {  get; set; }
        
        [Display(Name = "password again")]
        [Required(ErrorMessage = "repeat your password")]
        [Compare(nameof(Password))]
        public string? Password2 {  get; set; }
        [Required(ErrorMessage = "must pick a city")]
        public string? City { get; set; }
        [EmailAddress(ErrorMessage = "must be a valid email")]
        public string? Email { get; set; }
        [Phone(ErrorMessage = "must be a valid phone number")]
        public string? PhoneNumber { get; set; }
        public UserModel()
        {

        }
        public UserModel(string username, string password, string city, string email, string phonenumber) 
        {
            this.Username = username;
            this.Password = password;
            this.City = city;
            this.Email = email;
            this.PhoneNumber = phonenumber;
        }
    }
}
