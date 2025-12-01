using DemoFormulaire.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.RegularExpressions;

namespace DemoFormulaire.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginForm form)
        {
            // ValidationForm(form, ModelState);
            ModelState.AddModelError("","En fait, non!");
            if (!ModelState.IsValid)
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }

        // Validation manuelle
        //private static void ValidationForm(LoginForm form, ModelStateDictionary modelState)
        //{
        //    modelState.Clear();
        //    if (string.IsNullOrWhiteSpace(form.Email))
        //    {
        //        modelState.AddModelError(nameof(form.Email), "L'email est requis");
        //    }

        //    if (string.IsNullOrWhiteSpace(form.PassWord))
        //    {
        //        modelState.AddModelError(nameof(form.PassWord), "Le mot de passe est requis");
        //    }

        //    if (form.PassWord is not null && form.PassWord.Length < 8)
        //    {
        //        modelState.AddModelError(nameof(form.PassWord), "Le mot de passe doit faire au moins 8 caractères");
        //    }
        //    if (form.PassWord is not null &&
        //        !Regex.IsMatch(form.PassWord,
        //        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[!@#$%^&*\(\)_\-+=]).+$"))
        //    {
        //        modelState.AddModelError(nameof(form.PassWord), "Le mot de passe doit contenir a moins une minuscule, au moins une majuscule, au moins un chiffre et au moins un caractère spécial");
        //    }
        //}

        public IActionResult RegisterHtmlHelper()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterHtmlHelper(RegisterForm register)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
        public IActionResult RegisterTagHelper()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterTagHelper(RegisterForm register)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
