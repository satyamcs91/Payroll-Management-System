using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExcelDataReader;
using Microsoft.Data.SqlClient;
using SelectPdf;
using System.Data;

namespace Payroll_Management_System
{
    public class Uploader
    {
        public void UploadExcelData(string file)
        {
            var attendanceList = new List<AttendanceModel>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using (var stream = System.IO.File.Open(file, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {

                    while (reader.Read())
                    {
                        var attendance = new AttendanceModel
                        {
                            EmployeeCode = reader.GetValue(0).ToString(),
                            LogDate = reader.GetValue(1).ToString(),
                            LogTime = reader.GetValue(2).ToString(),
                            Direction = reader.GetValue(3).ToString(),
                            Location = reader.GetValue(4).ToString(),
                            Type = reader.GetValue(5).ToString(),
                            Remarks = reader.GetValue(6).ToString(),
                        };

                        attendanceList.Add(attendance);

                    }
                    attendanceList.RemoveAt(0);
                    InsertDataIntoSqlServer(attendanceList);
                }
            }
        }

        public void UploadExcelDataEmployee(string file)
        {
            var employeeList = new List<Employee>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using (var stream = System.IO.File.Open(file, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    bool isFirstRow = true;
                    while (reader.Read())
                    {
                        if (isFirstRow)
                        {
                            isFirstRow = false;
                            continue; // Skip the first row
                        }

                        if (reader.IsDBNull(0)) // Check if the first column of the current row is null, indicating an empty row
                        {
                            break; // Exit the loop if the row is empty
                        }

                        var employee = new Employee
                        {
                            ThumbCode = reader.GetValue(0)?.ToString(),
                            EmployeeCode = reader.GetValue(1)?.ToString(),
                            DeviceCode = reader.GetValue(2)?.ToString(),
                            EmployeeName = reader.GetValue(3)?.ToString(),
                            Company = reader.GetValue(4)?.ToString(),
                            Department = reader.GetValue(5)?.ToString(),
                            Designation = reader.GetValue(6)?.ToString(),
                            Location = reader.GetValue(7)?.ToString(),
                            Category = reader.GetValue(8)?.ToString(),
                            Gender = reader.GetValue(9)?.ToString(),
                            DateOfJoining = Convert.ToDateTime(reader.GetValue(10)?.ToString()),
                            DateOfConfirmation = reader.GetValue(11) != null ? Convert.ToDateTime(reader.GetValue(11).ToString()) : DateTime.MinValue,
                            DateOfBirth = reader.GetValue(12) != null ? Convert.ToDateTime(reader.GetValue(12).ToString()) : DateTime.MinValue,
                            RFCardNo = reader.GetValue(13)?.ToString(),
                            UIDorAadharNo = reader.GetValue(14)?.ToString(),
                            PANNo = reader.GetValue(15)?.ToString(),
                            Status = reader.GetValue(16)?.ToString(),
                            DateOfResignation = reader.GetValue(17) != null ? Convert.ToDateTime(reader.GetValue(17).ToString()) : DateTime.MinValue,
                            ShiftTiming = reader.GetValue(18)?.ToString(),
                            CurrentSalary = reader.GetValue(19) != null ? Convert.ToDouble(reader.GetValue(19).ToString()) : 0.0,
                            LeavePay = reader.GetValue(20) != null ? Convert.ToDouble(reader.GetValue(20).ToString()) : 0.0,
                            Rejoin1 = reader.GetValue(21) != null ? Convert.ToDateTime(reader.GetValue(21).ToString()) : DateTime.MinValue,
                            Rejoin2 = reader.GetValue(22) != null ? Convert.ToDateTime(reader.GetValue(22).ToString()) : DateTime.MinValue,
                            BankName = reader.GetValue(23)?.ToString(),
                            BankAccount = reader.GetValue(24)?.ToString(),
                            BankIFSC = reader.GetValue(25)?.ToString(),
                            BankHolderName = reader.GetValue(26)?.ToString(),
                            MobileNo = reader.GetValue(27)?.ToString(),
                            FatherOrHusbandName = reader.GetValue(28)?.ToString(),
                            MotherName = reader.GetValue(29)?.ToString(),
                            SpouseName = reader.GetValue(30)?.ToString(),
                            CurrentAddress = reader.GetValue(31)?.ToString(),
                            PermanentAddress = reader.GetValue(32)?.ToString(),
                            ModeOfPayment = reader.GetValue(33)?.ToString(),
                            ESI_NO = reader.GetValue(34)?.ToString(),
                            UANorPFNo = reader.GetValue(35)?.ToString(),
                            EmailID = reader.GetValue(36)?.ToString(),
                            Remark = reader.GetValue(37)?.ToString(),
                            Photo = reader.GetValue(38)?.ToString(),
                            SalaryStructure = reader.GetValue(39)?.ToString()
                        };
                        employeeList.Add(employee);
                    };
                }
                InsertDataIntoSqlServerEmployee(employeeList);
            }
        }







        private T GetValueOrNull<T>(IExcelDataReader reader, int columnIndex)
    {
        object value = reader.GetValue(columnIndex);
        return value != null && value != DBNull.Value ? (T)value : default(T);
    }

  
        private DateTime? ParseDateTime(string dateTimeString)
    {
        if (!string.IsNullOrWhiteSpace(dateTimeString) && DateTime.TryParse(dateTimeString, out DateTime result))
        {
            return result;
        }
        return null;
    }

  
        private decimal? ParseDecimal(string decimalString)
    {
        if (!string.IsNullOrWhiteSpace(decimalString) && decimal.TryParse(decimalString, out decimal result))
        {
            return result;
        }
        return null;
    }
  
        private void InsertDataIntoSqlServer(List<AttendanceModel> attendanceList)
    {
        using (var connection = new SqlConnection("server=164.52.223.163;database=EventManagement;User Id=sa;Password=Poxo@1234;TrustServerCertificate=True;"))
        {
            connection.Open();

            foreach (var attendance in attendanceList)
            {
                using (var command = new SqlCommand("INSERT INTO Attendance VALUES (@EmployeeCode, @LogDate, @LogTime, @Direction, @Location, @Type, @Remarks)", connection))
                {
                    command.Parameters.AddWithValue("@EmployeeCode", attendance.EmployeeCode);
                    command.Parameters.AddWithValue("@LogDate", Convert.ToDateTime(attendance.LogDate));
                    command.Parameters.AddWithValue("@LogTime", attendance.LogTime);
                    command.Parameters.AddWithValue("@Direction", attendance.Direction);
                    command.Parameters.AddWithValue("@Location", attendance.Location);
                    command.Parameters.AddWithValue("@Type", attendance.Type);
                    command.Parameters.AddWithValue("@Remarks", attendance.Remarks);

                    command.ExecuteNonQuery();
                }
            }
        }
    }

   
        private void InsertDataIntoSqlServerEmployee(List<Employee> employeeList)
    {
        using (var connection = new SqlConnection("server=164.52.223.163;database=EventManagement;User Id=sa;Password=Poxo@1234;TrustServerCertificate=True;"))
        {
            connection.Open();

            foreach (var employee in employeeList)
            {
                    using (var command = new SqlCommand("INSERT INTO EmployeeDetails (ThumbCode, EmployeeCode, DeviceCode, EmployeeName, Company, Department, Designation, " +
                         "Location, Category, Gender, DateOfJoining, DateOfConfirmation, DateOfBirth, RFCardNo, UIDorAadharNo, PANNo, Status, DateOfResignation, ShiftTiming," +
                         " CurrentSalary, LeavePay, Rejoin1, Rejoin2, BankName, BankAccount, BankIFSC, BankHolderName, MobileNo, FatherOrHusbandName, MotherName, SpouseName, " +
                         "CurrentAddress, PermanentAddress, ModeOfPayment, ESI_NO, UANorPFNo, EmailID, Remark, Photo, SalaryStructure) " +
                         "VALUES (@ThumbCode, @EmployeeCode, @DeviceCode, @EmployeeName, @Company, @Department, @Designation, @Location, @Category, @Gender, @DateOfJoining, " +
                         "@DateOfConfirmation, @DateOfBirth, @RFCardNo, @UIDorAadharNo, @PANNo, @Status, @DateOfResignation, @ShiftTiming, @CurrentSalary, @LeavePay, " +
                         "@Rejoin1, @Rejoin2, @BankName, @BankAccount, @BankIFSC, @BankHolderName, @MobileNo, @FatherOrHusbandName, @MotherName, @SpouseName, " +
                         "@CurrentAddress, @PermanentAddress, @ModeOfPayment, @ESI_NO, @UANorPFNo, @EmailID, @Remark, @Photo, @SalaryStructure)", connection))
                    {
                        command.Parameters.AddWithValue("@ThumbCode", employee.ThumbCode ?? "na");
                        command.Parameters.AddWithValue("@EmployeeCode", employee.EmployeeCode ?? "na");
                        command.Parameters.AddWithValue("@DeviceCode", employee.DeviceCode ?? "na");
                        command.Parameters.AddWithValue("@EmployeeName", employee.EmployeeName ?? "na");
                        command.Parameters.AddWithValue("@Company", employee.Company ?? "na");
                        command.Parameters.AddWithValue("@Department", employee.Department ?? "na");
                        command.Parameters.AddWithValue("@Designation", employee.Designation ?? "na");
                        command.Parameters.AddWithValue("@Location", employee.Location ?? "na");
                        command.Parameters.AddWithValue("@Category", employee.Category ?? "na");
                        command.Parameters.AddWithValue("@Gender", employee.Gender ?? "na");
                        command.Parameters.AddWithValue("@DateOfJoining", employee.DateOfJoining);
                        command.Parameters.AddWithValue("@DateOfConfirmation", employee.DateOfConfirmation);
                        command.Parameters.AddWithValue("@DateOfBirth", employee.DateOfBirth);
                        command.Parameters.AddWithValue("@RFCardNo", employee.RFCardNo ?? "na");
                        command.Parameters.AddWithValue("@UIDorAadharNo", employee.UIDorAadharNo ?? "na");
                        command.Parameters.AddWithValue("@PANNo", employee.PANNo ?? "na");
                        command.Parameters.AddWithValue("@Status", employee.Status ?? "na");
                        command.Parameters.AddWithValue("@DateOfResignation", employee.DateOfResignation);
                        command.Parameters.AddWithValue("@ShiftTiming", employee.ShiftTiming ?? "na");
                        command.Parameters.AddWithValue("@CurrentSalary", employee.CurrentSalary);
                        command.Parameters.AddWithValue("@LeavePay", employee.LeavePay);
                        command.Parameters.AddWithValue("@Rejoin1", employee.Rejoin1);
                        command.Parameters.AddWithValue("@Rejoin2", employee.Rejoin2);
                        command.Parameters.AddWithValue("@BankName", employee.BankName ?? "na");
                        command.Parameters.AddWithValue("@BankAccount", employee.BankAccount ?? "na");
                        command.Parameters.AddWithValue("@BankIFSC", employee.BankIFSC ?? "na");
                        command.Parameters.AddWithValue("@BankHolderName", employee.BankHolderName ?? "na");
                        command.Parameters.AddWithValue("@MobileNo", employee.MobileNo ?? "na");
                        command.Parameters.AddWithValue("@FatherOrHusbandName", employee.FatherOrHusbandName ?? "na");
                        command.Parameters.AddWithValue("@MotherName", employee.MotherName ?? "na");
                        command.Parameters.AddWithValue("@SpouseName", employee.SpouseName ?? "na");
                        command.Parameters.AddWithValue("@CurrentAddress", employee.CurrentAddress ?? "na");
                        command.Parameters.AddWithValue("@PermanentAddress", employee.PermanentAddress ?? "na");
                        command.Parameters.AddWithValue("@ModeOfPayment", employee.ModeOfPayment ?? "na");
                        command.Parameters.AddWithValue("@ESI_NO", employee.ESI_NO ?? "na");
                        command.Parameters.AddWithValue("@UANorPFNo", employee.UANorPFNo ?? "na");
                        command.Parameters.AddWithValue("@EmailID", employee.EmailID ?? "na");
                        command.Parameters.AddWithValue("@Remark", employee.Remark ?? "na");
                        command.Parameters.AddWithValue("@Photo", employee.Photo ?? "na");
                        command.Parameters.AddWithValue("@SalaryStructure", employee.SalaryStructure ?? "na");

                        command.ExecuteNonQuery();
                    }
                }
        }
    }


   
        public DataTable FetchData(string procedureName, List<SqlParameter> parameters)
    {
        DataTable dataTable = new DataTable();

        string connectionString = "server=164.52.223.163;database=Poxostage;User Id=sa;Password=Poxo@1234;TrustServerCertificate=True;";

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters.ToArray());
                }

                try
                {
                    connection.Open();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception to a logging system or log file
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        return dataTable;
    }
  
        public byte[] GeneratePdf(string empcode)
        {
            
            var htmlContent = "<html><body><h1>Employee- "+ empcode + "</h1></body></html>";      
            HtmlToPdf converter = new HtmlToPdf();       
            PdfDocument document = converter.ConvertHtmlString(htmlContent);   
            byte[] pdfBytes = document.Save();   
            document.Close();
       
            return pdfBytes;
        }


    }



    public class AttendanceModel
    {
        public string EmployeeCode { get; set; }
        public string LogDate { get; set; }
        public string LogTime { get; set; }
        public string Direction { get; set; }
        public string Location { get; set; }
        public string Type { get; set; }
        public string Remarks { get; set; }
    }
   
    public class Employee
    {
        public string ThumbCode { get; set; }
        public string EmployeeCode { get; set; }
        public string DeviceCode { get; set; }
        public string EmployeeName { get; set; }
        public string Company { get; set; }
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfJoining { get; set; }
        public DateTime DateOfConfirmation { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string RFCardNo { get; set; }
        public string UIDorAadharNo { get; set; }
        public string PANNo { get; set; }
        public string Status { get; set; }
        public DateTime DateOfResignation { get; set; }
        public string ShiftTiming { get; set; }
        public double CurrentSalary { get; set; }
        public double LeavePay { get; set; }
        public DateTime Rejoin1 { get; set; }
        public DateTime Rejoin2 { get; set; }
        public string BankName { get; set; }
        public string BankAccount { get; set; }
        public string BankIFSC { get; set; }
        public string BankHolderName { get; set; }
        public string MobileNo { get; set; }
        public string FatherOrHusbandName { get; set; }
        public string MotherName { get; set; }
        public string SpouseName { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string ModeOfPayment { get; set; }
        public string ESI_NO { get; set; }
        public string UANorPFNo { get; set; }
        public string EmailID { get; set; }
        public string Remark { get; set; }
        public string Photo { get; set; }
        public string SalaryStructure { get; set; }
    }

}




