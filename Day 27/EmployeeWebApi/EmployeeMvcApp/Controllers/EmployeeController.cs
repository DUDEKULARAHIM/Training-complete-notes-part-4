using EmployeeMvcApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMvcApp.Controllers
{
    public class EmployeeController : Controller {
        static HttpClient client = new HttpClient() { BaseAddress = new Uri("http://localhost:5144/api/Employee/") };
        public async Task<ActionResult> Index() {
            string token = HttpContext.Session.GetString("token");
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            List<Employee>? employees = await client.GetFromJsonAsync<List<Employee>>("");
            return View(employees);
        }
        public async Task<ActionResult> Details(int id) {
            Employee? employee = await client.GetFromJsonAsync<Employee>(id.ToString());
            return View(employee);
        }
        public ActionResult Create() {
            Employee employee = new Employee();
            return View(employee);
        }
        [HttpPost]
        public async Task<ActionResult> Create(Employee employee) {
            try {
                await client.PostAsJsonAsync<Employee>("", employee);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Edit(int id) {
            Employee? employee = await client.GetFromJsonAsync<Employee>(id.ToString());
            return View(employee);
        }
        [HttpPost]
        public async Task<ActionResult> Edit(int id, Employee employee) {
            try {
                await client.PutAsJsonAsync<Employee>(id.ToString(), employee);
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
        public async Task<ActionResult> Delete(int id) {
            Employee? employee = await client.GetFromJsonAsync<Employee>(id.ToString());
            return View(employee);
        }
        [HttpPost]
        public async Task<ActionResult> Delete(int id, object x) {
            try {
                await client.DeleteAsync(id.ToString());
                return RedirectToAction(nameof(Index));
            }
            catch {
                return View();
            }
        }
    }
}
