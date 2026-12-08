using DTOs;
namespace DTOs.EmployeeCertification.CardView
{
    public class EmployeeCertificationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Certnumber
        /// </summary>
        public string Certnumber { get; set; }

        /// <summary>
        /// Certbarcode
        /// </summary>
        public string? Certbarcode { get; set; }

        /// <summary>
        /// Employeeid
        /// </summary>
        public Int32 Employeeid { get; set; }

        /// <summary>
        /// Employeeid_EmployeeIds
        /// </summary>
        public string? Employeeid_EmployeeIds { get; set; }

        /// <summary>
        /// Employeeid_EmployeeIds
        /// </summary>
        public string? Employeeid_Employee { get; set; }

        /// <summary>
        /// Courseid
        /// </summary>
        public Int32 Courseid { get; set; }

        /// <summary>
        /// Courseid_TrainingCourseIds
        /// </summary>
        public string? Courseid_TrainingCourseIds { get; set; }

        /// <summary>
        /// Courseid_TrainingCourseIds
        /// </summary>
        public string? Courseid_TrainingCourse { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Issuingbody
        /// </summary>
        public string Issuingbody { get; set; }

        /// <summary>
        /// Issuedate
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Expirydate
        /// </summary>
        public DateOnly Expirydate { get; set; }

        /// <summary>
        /// Certstatus
        /// </summary>
        public string Certstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
