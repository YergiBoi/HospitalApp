using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Areas.Doctor.Controllers;

[Area("Doctor")]
public class HomeController : Controller
{
    public IActionResult Index() => View();
}