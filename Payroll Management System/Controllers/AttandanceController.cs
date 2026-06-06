using Microsoft.AspNetCore.Mvc;

namespace Payroll_Management_System.Controllers
{
    public class AttandanceController : Controller
    {
        [Route("attandance")]
        public IActionResult Attandance()
        {
            return View();
        }

        [Route("upload-attandance")]
        public IActionResult UploadExcelFile(IFormFile file)
        {
            Uploader uploader = new Uploader();
            if (file == null || file.Length == 0)
            {
                ViewBag.Message = "Invalid file";
                return View("Attandance");
            }

            var filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            uploader.UploadExcelData(filePath);

            ViewBag.Message = "File uploaded successfully";
            return View("Attandance");
        }
    }
}
