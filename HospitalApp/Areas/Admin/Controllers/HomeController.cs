using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller
{
    public IActionResult Index() => View();
}