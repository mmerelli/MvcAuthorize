using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MvcAuthorizeNetCore.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            //Faccio il logout per assicurarmi che se l'utente è già loggato venga disconnesso e ricominci l'iter autenticativo.
            await MakeLogout();

            return View();
        } 

       
        public async Task<IActionResult> Denuncia()
        {            
            var auth = User.Identity?.IsAuthenticated;
          
            if (auth != true)            
                return RedirectToAction("Index");            

            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await MakeLogout();
            return View();
        }


        private async Task MakeLogout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
       
    }
}
