using System.ComponentModel.DataAnnotations;

namespace CoreIdentitiy_2.Models.AppUsers.RequestModels
{
    public class UserRegisterRequestModel
    {

        [Required(ErrorMessage="Kullanıcı ismi alanı zorunludur")]
        public string UserName { get; set; }


        [Required(ErrorMessage = "Parola  alanı zorunludur")]

        [MinLength(3,ErrorMessage ="Minimum 3 karakter girilmelidir")]
        public string Password { get; set; }

        [Compare("Password",ErrorMessage ="Parolalar uyuşmuyor")]
        public string ConfirmPassword { get; set; }
        [EmailAddress(ErrorMessage ="Email adres formatına uygun giriş yapınız")]
        public string Email { get; set; }
    }
}
