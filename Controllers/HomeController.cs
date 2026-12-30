using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HULibraryMvc.Models;
using HULibraryMvc.Services;

namespace HULibraryMvc.Controllers;

public class HomeController : Controller
{
    private readonly StudentStore _store;
    public HomeController(StudentStore store) => _store = store;

    public IActionResult Index()
    {
        ViewBag.TotalStudents = _store.TotalCount();
        ViewBag.ByDepartment = _store.CountByDepartment();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
