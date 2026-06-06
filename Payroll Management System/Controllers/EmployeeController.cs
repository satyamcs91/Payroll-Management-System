using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Reflection.Emit;
using DevExtreme.AspNet;
using Payroll_Management_System.Models;

namespace Payroll_Management_System.Controllers
{
    public class EmployeeController : Controller
    {
        [Route("add-employee")]
        public IActionResult AddEmployee()
        {
            return View();
        }



        [Route("upload-emp")]
        public IActionResult UploadExcelFile(IFormFile file)
       {
            Uploader uploader = new Uploader();
            if (file == null || file.Length == 0)
            {
                ViewBag.Message = "Invalid file";
                return View("AddEmployee");
            }

            var filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            uploader.UploadExcelDataEmployee(filePath);

            ViewBag.Message = "File uploaded successfully";
            return View("AddEmployee");
        }

        [Route("manage-employee")]
        public async Task<IActionResult> ManageEmployee()
        {
            return View();

		}


        [Route("employees-detail")]
        public async Task<IActionResult> EmployeeDetail(int emplcode)
        {
            HttpClientHandler handler = new HttpClientHandler();
            // Ignore certificate errors (for development only!)
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

            using var httpClient = new HttpClient(handler);
            var response = await httpClient.GetAsync($"http://192.168.0.231:82/get-employee-detail?empcode={emplcode.ToString()}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(content);

            // Assuming the first object in the array contains the employee data
            var employee = data.FirstOrDefault();

            return View(employee);

        }
    }
}
