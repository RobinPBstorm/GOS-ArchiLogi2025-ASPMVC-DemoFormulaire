using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DemoFormulaire.Models
{
    public class RegisterForm
    {
        [DataType(DataType.Text)]
		[DisplayName("Username : ")]
		[Required(ErrorMessage = "Le username est obligatoire")]
		[MinLength(6, ErrorMessage = "Le username doit faire minimum {1} caracères")]
		public string Username { get; set; }

        [DataType(DataType.EmailAddress)]
		[DisplayName("Email : ")]
		[Required(ErrorMessage = "L'email est obligatoire!")]
		[EmailAddress(ErrorMessage = "L'email fournit n'est pas valide")]
		public string Email { get; set; }

        [DataType(DataType.Password)]
		[DisplayName("Mot de passe : ")]
		[MinLength(8, ErrorMessage = "Le mot de passe doit faire au moins 8 caractères")]
		[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*\(\)_\-+=]).+$",
			ErrorMessage = "Le mot de passe doit contenir a moins une minuscule, au moins une majuscule, au moins un chiffre et au moins un caractère spécial")]
		[Required(ErrorMessage = "Le mot de passe est obligatoire")]
		public string Password { get; set; }


		[Compare(nameof(Password), ErrorMessage = "La confirmation du mot de passe saisi différe de l'original!")]
        [DataType(DataType.Password)]
        [DisplayName("Confrmation du mot de passe : ")]
		[Required(ErrorMessage = "La confirmation du mot de passe est obligatoire")]
		public string ConfirmPassword { get; set; }

        [DataType(DataType.Date)]
		[DisplayName("Date de naissance : ")]
		[Required(ErrorMessage = "La date de naissance est obligatoire")]
		public DateTime BirthDate { get; set; }
    }
}
