using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace bankapp.Controllers
{
    public class HomeController : Controller
    {
        

        [HttpGet]
        [Route("/")]
        [Route("home")]
        public ActionResult Index()
        {
            return Content("Welcome to the best bank");
        }

        [HttpGet]
        [Route("account-details")]
        public IActionResult Details()
        {
            var account =  new 
            { 
                accountNumber = 1001, 
                accountHolderName = "Example Name", 
                currentBalance = 500
            };

            return Json(account);

        }

        [HttpGet]
        [Route ("account-statement")]
        public IActionResult Statement()
        {
            return File("/results.pdf", "application/pdf");
        }

        [HttpGet]
        [Route("account-balance/{accountNumber}")]
        public IActionResult Balance(int accountNumber)
        {
            if (accountNumber <= 0)
            {
                return BadRequest("Account number must be greater than zero");
            }
           
            var account =  new 
            { 
                firstAccountNumber = 1001, 
                accountHolderName = "Example Name", 
                currentBalance = 500
            };

            if (account.firstAccountNumber != accountNumber){
                return NotFound("Account doesn't exist");
            }

            return Content(account.currentBalance.ToString());
        }
    }
}
