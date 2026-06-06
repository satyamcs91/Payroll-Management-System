namespace Payroll_Management_System.Models
{
    // Employee.cs

    public class EmployeeWrapper
    {
        public Employee Employee { get; set; }
        public CompanyDetails CompanyDetails { get; set; }
        public Allowance[] Allowances { get; set; }
        public Deduction[] Deductions { get; set; }
        public FinancialDetails FinancialDetails { get; set; }
        public BankAccountDetails BankAccountDetails { get; set; }
    }
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string Address { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string UIDNumber { get; set; }
        public string PANNumber { get; set; }
    }
    // CompanyDetails.cs
    public class CompanyDetails
    {
        public int EmployeeID { get; set; }
        public int DepartmentID { get; set; }
        public int DesignationID { get; set; }
        public DateTime DateOfJoining { get; set; }
        public bool IsActive { get; set; }
    }

    // Allowance.cs
    public class Allowance
    {
        public int EmployeeID { get; set; }
        public string AllowanceType { get; set; }
        public decimal Amount { get; set; }
    }

    // Deduction.cs
    public class Deduction
    {
        public int EmployeeID { get; set; }
        public string DeductionType { get; set; }
        public decimal Amount { get; set; }
    }

    // FinancialDetails.cs
    public class FinancialDetails
    {
        public int EmployeeID { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal TotalSalary { get; set; }
    }

    // BankAccountDetails.cs
    public class BankAccountDetails
    {
        public int EmployeeID { get; set; }
        public string AccountHolderName { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string BranchName { get; set; }
        public string BankCode { get; set; }
    }

}
