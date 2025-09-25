using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TodoProject.UI.Models.ViewModels;

namespace TodoProject.UI.Controllers
{
    public class TodoController : Controller
    {
        public readonly IHttpClientFactory _clientFactory;
        public TodoController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Dashboard()
        {
            List<TodoViewModel> viewModelList = new List<TodoViewModel>();

            //call AIP to pull from databse
            /*
             * To call API create constructore
             */
            using var client = _clientFactory.CreateClient("TodoApi");
            var responce = await client.GetFromJsonAsync<IEnumerable<TodoViewModel>>("api/Todo/getall");
            return View(responce);
        }
    }
}
