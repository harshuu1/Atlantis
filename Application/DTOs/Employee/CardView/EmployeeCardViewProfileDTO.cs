using DTOs;
namespace DTOs.Employee.CardView
{
    public class EmployeeCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Employeecode
        /// </summary>
        public string Employeecode { get; set; }

        /// <summary>
        /// Firstname
        /// </summary>
        public string Firstname { get; set; }

        /// <summary>
        /// Lastname
        /// </summary>
        public string Lastname { get; set; }

        /// <summary>
        /// Dateofbirth
        /// </summary>
        public DateOnly Dateofbirth { get; set; }

        /// <summary>
        /// Gender
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Departmentid
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_DepartmentIds { get; set; }

        /// <summary>
        /// Departmentid_DepartmentIds
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Designationid
        /// </summary>
        public Int32 Designationid { get; set; }

        /// <summary>
        /// Designationid_DesignationIds
        /// </summary>
        public string? Designationid_DesignationIds { get; set; }

        /// <summary>
        /// Designationid_DesignationIds
        /// </summary>
        public string? Designationid_Designation { get; set; }

        /// <summary>
        /// Dateofjoining
        /// </summary>
        public DateOnly Dateofjoining { get; set; }

        /// <summary>
        /// Employmenttype
        /// </summary>
        public string Employmenttype { get; set; }

        /// <summary>
        /// Employmentstatus
        /// </summary>
        public string Employmentstatus { get; set; }

        /// <summary>
        /// Workemail
        /// </summary>
        public string Workemail { get; set; }

        /// <summary>
        /// Phonenumber
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// City
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Basicsalary
        /// </summary>
        public decimal Basicsalary { get; set; }

        /// <summary>
        /// Bankaccountnumber
        /// </summary>
        public string? Bankaccountnumber { get; set; }

        /// <summary>
        /// Bankname
        /// </summary>
        public string? Bankname { get; set; }

        /// <summary>
        /// Taxid
        /// </summary>
        public string? Taxid { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
