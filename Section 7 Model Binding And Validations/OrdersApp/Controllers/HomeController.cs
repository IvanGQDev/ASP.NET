using Microsoft.AspNetCore.Mvc;
using OrdersApp.Models;

namespace OrdersApp.Controllers
{
    public class HomeController : Controller
    {
        [HttpPost]
        [Route("/order")]
        public ActionResult Index(Order order)
        {
            if (!ModelState.IsValid)
            {
                string errors = string.Join("\n",
                ModelState.Values.SelectMany(value =>
                value.Errors).Select(err => 
                err.ErrorMessage));

                return BadRequest(errors);
            }
            return Content($"{order}");
        }

    }
}
