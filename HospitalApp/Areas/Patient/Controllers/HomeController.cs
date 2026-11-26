using Microsoft.AspNetCore.Mvc;

namespace HospitalApp.Areas.Patient.Controllers;

[Area("Patient")]
public class HomeController : Controller
{
    public IActionResult Index() => View();
}