using Microsoft.AspNetCore.Mvc;

namespace CustomerMasterAPIWithJquery.Controllers
{
    public class CustomerMasterJW : Controller
    {
        public IActionResult Customer()
        {
            return View();
        }
    }
}
