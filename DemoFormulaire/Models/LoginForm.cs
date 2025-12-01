using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DemoFormulaire.Models
{
    public class LoginForm
	{
		[DisplayName("Email : ")]
		[DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "L'email est obligatoire!")]
        [EmailAddress(ErrorMessage = "L'email fournit n'est pas valide")]
        public string Email { get; set; }

        [DisplayName("Mot de passe : ")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit faire au moins 8 caractères")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*\(\)_\-+=]).+$",
            ErrorMessage = "Le mot de passe doit contenir a moins une minuscule, au moins une majuscule, au moins un chiffre et au moins un caractère spécial")]
        public string PassWord { get; set; }
    }
}
