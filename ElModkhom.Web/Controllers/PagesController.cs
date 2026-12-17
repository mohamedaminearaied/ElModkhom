using Microsoft.AspNetCore.Mvc;

namespace ElModkhom.Web.Controllers;

public class PagesController : Controller
{
    public IActionResult About() => View();
    public IActionResult Delivery() => View();
    public IActionResult Faq() => View();
}
