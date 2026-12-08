namespace DTOs.ChangeManagement.List
{
    public class ChangeManagementListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Mocnumber
        /// </summary>
        public string? Mocnumber { get; set; }

        /// <summary>
        /// Mocvariant
        /// </summary>
        public string? Mocvariant { get; set; }

        /// <summary>
        /// Requestdate
        /// </summary>
        public DateOnly? Requestdate { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32? Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Coordinatorempid
        /// </summary>
        public Int32? Coordinatorempid { get; set; }

        /// <summary>
        /// Coordinatorempid_EmployeeIds
        /// </summary>
        public string? Coordinatorempid_EmployeeIds { get; set; }

        /// <summary>
        /// Coordinatorempid_EmployeeIds
        /// </summary>
        public string? Coordinatorempid_Employee { get; set; }

        /// <summary>
        /// Changetitle
        /// </summary>
        public string? Changetitle { get; set; }

        /// <summary>
        /// Reasonforchange
        /// </summary>
        public string? Reasonforchange { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
