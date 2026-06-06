using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Data;

namespace Payroll_Management_System.Controllers
{
    public class PayrollController : Controller
    {
        [Route("payslip")]
        public IActionResult GetPayslip()
        {
            return View();
        }

        [Route("allowance")]
        public IActionResult Allowance()
        {
            return View();
        }

        [Route("deduction")]
        public IActionResult Deduction()
        {
            return View();
        }

        [Route("manage-shift")]
        public IActionResult ManageShift()
        {
            return View();
        }

        [Route("formula")]
        public IActionResult Formula()
        {
            return View();
        }

        [Route("pre-salary")]
        public IActionResult PreSalary()
        {
            return View();
        }

        [Route("lop")]
        public IActionResult LOP()
        {
            return View();
        }


        [HttpGet]
        [Route("get-salary")]
        public IActionResult GetSalary(int year, int month)
        {
            Uploader uploader = new Uploader();
            var Params = new List<SqlParameter>()
                {
                    new SqlParameter("@Year", SqlDbType.Int) { Value = year },
                    new SqlParameter("@Month", SqlDbType.Int) { Value = month },

                };
            DataTable dataTable = uploader.FetchData("calculatesalary", Params);
            var data = JsonConvert.SerializeObject(dataTable, Formatting.Indented);
            return Ok(data);
        }

        [HttpGet]
        [Route("salary-payslip-pdf")]
        public IActionResult Salaryslip(string Empcode)
        {
            Uploader uploader = new Uploader();
            var pdfBytes = uploader.GeneratePdf(Empcode);
            return File(pdfBytes, "application/pdf", "salaryslip.pdf");
        }
    }
}
