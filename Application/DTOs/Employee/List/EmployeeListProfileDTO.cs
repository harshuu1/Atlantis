namespace DTOs.Employee.List
{
    public class EmployeeListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Employeecode
        /// </summary>
        public string? Employeecode { get; set; }

        /// <summary>
        /// Firstname
        /// </summary>
        public string? Firstname { get; set; }

        /// <summary>
        /// Lastname
        /// </summary>
        public string? Lastname { get; set; }

        /// <summary>
        /// Departmentid
        /// </summary>
        public Int32? Departmentid { get; set; }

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
        public Int32? Designationid { get; set; }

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
        public DateOnly? Dateofjoining { get; set; }

        /// <summary>
        /// Workemail
        /// </summary>
        public string? Workemail { get; set; }

        /// <summary>
        /// Basicsalary
        /// </summary>
        public decimal? Basicsalary { get; set; }

        /// <summary>
        /// Employmentstatus
        /// </summary>
        public string? Employmentstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
