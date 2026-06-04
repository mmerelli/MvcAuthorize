using Newtonsoft.Json;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcAuthorize.Controllers
{ 
    [Authorize]
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public ActionResult Index()
        {
            //Effettua il SingOut se tante volte fosse rimasta
            //aperta un session precedente
            FormsAuthentication.SignOut();
             
            return View();
        }

        [AllowAnonymous]
        public ActionResult Spid()
        {
            //Simulo accesso spid
            if (Request.Form["op"] == "1")
            {
                var user = new UserModel
                {
                    CodiceFiscale = "MRLMRC80C17H501T",
                    Nome = "Mirco",
                    Cognome = "Merelli",
                    DataNascita = new System.DateTime(1980, 3, 17),
                    Timestamp = System.DateTime.Now
                };

                string userJson = JsonConvert.SerializeObject(user);
                 
                //creo il cookie auth
                FormsAuthentication.SetAuthCookie(userJson, false);
                return RedirectToAction("Denuncia", "Home" );
            }
            
            
            return View();
        }

        
        public ActionResult Denuncia()
        {

            return View();
        }
    }
}