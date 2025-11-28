using Consumer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http;

namespace Consumer.Controllers
{
    public class HomeController : Controller
    {
       // view : all tasks
       //Home/Index
        public async Task<IActionResult> Index()
        {
            HttpClient client = new HttpClient();
            var Response = await client.GetAsync("http://localhost:5287/api/TaskItem");

            if (Response.IsSuccessStatusCode)
            {
                var TaskItem = await Response.Content.ReadAsAsync<List<TaskItem>>();
                return View(TaskItem);
            }
            return BadRequest();
        
        }

       
    }
}
