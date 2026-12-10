using Microsoft.AspNetCore.Mvc;

namespace Oficina.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
