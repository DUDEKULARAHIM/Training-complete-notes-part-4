using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeMvcApp.Models;

namespace EmployeeMvcApp.Controllers;

public class HomeController : Controller
{
    static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5144/api/Auth/") };
    public async Task<IActionResult> Index()
    {
        //string username = User.Identity.Name;
        string username = "ramesh@cts.com";
        //string role = User.Claims.ToArray()[4].Value;
        string role = "Admin";
        string secretKey = "I am Bond, James Bond. I am the best spy in the world. I am invincible.";
        string token = await client.GetStringAsync($"{username}/{role}/{secretKey}");
        HttpContext.Session.SetString("token", token);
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
