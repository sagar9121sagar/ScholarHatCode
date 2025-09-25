using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using TodoProject.UI.Models.ViewModels;

namespace TodoProject.UI.Controllers
{
    public class LoginController : Controller
    {
        private readonly IHttpClientFactory _httpContex;

        public LoginController(IHttpClientFactory httpContext) 
        {
            this._httpContex = httpContext;


        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public  async Task<IActionResult> Login(LoginViewModel request)
        {
            if(ModelState.IsValid)
            {
                //Make Api call
                //Implemet another fun

                /* we can also use this approuch to call API. 
                 *  
                 * HttpClient client = new HttpClient();
                 * client.BaseAddress = new Uri("https:/localhost:7101/api/Todo/GetAll");
                 * client.GetAsync();
                 */

                using var client = _httpContex.CreateClient("TodoApi");  // It will create an object which is mentioned in Project.cs
                var responce = await client.GetFromJsonAsync<string>($"/api/Login?userName={request.Username}&password={request.Password}"); 
                                                                                        // will take User name and password
                if (responce != null)
                {
                    return RedirectToAction("Dashboard", "Todo");
                }
            }
            return View();
        }


        public IActionResult Register()
        {
            return View();
        }
    }
}
