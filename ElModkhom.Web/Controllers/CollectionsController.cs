using ElModkhom.Web.Data;
using ElModkhom.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElModkhom.Web.Controllers;

/// <summary>A collection is a themed shelf; its page is the shop filtered by that collection.</summary>
public class CollectionsController : Controller
{
    public IActionResult Details(string id) => RedirectToAction("Index", "Products", new { collection = id });
}
