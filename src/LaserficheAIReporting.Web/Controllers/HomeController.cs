using Microsoft.AspNetCore.Mvc;

namespace LaserficheAIReporting.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "ReportStudio");

    public IActionResult Error()
    {
        return View();
    }
}
