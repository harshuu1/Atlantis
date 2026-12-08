namespace DTOs.ComplianceExecution.List
{
    public class ComplianceExecutionListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Executioncode
        /// </summary>
        public string? Executioncode { get; set; }

        /// <summary>
        /// Templateid
        /// </summary>
        public Int32? Templateid { get; set; }

        /// <summary>
        /// Templateid_ComplianceTemplateIds
        /// </summary>
        public string? Templateid_ComplianceTemplateIds { get; set; }

        /// <summary>
        /// Templateid_ComplianceTemplateIds
        /// </summary>
        public string? Templateid_ComplianceTemplate { get; set; }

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
        /// Siteid
        /// </summary>
        public Int32? Siteid { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSiteIds { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSite { get; set; }

        /// <summary>
        /// Auditorempid
        /// </summary>
        public Int32? Auditorempid { get; set; }

        /// <summary>
        /// Auditorempid_EmployeeIds
        /// </summary>
        public string? Auditorempid_EmployeeIds { get; set; }

        /// <summary>
        /// Auditorempid_EmployeeIds
        /// </summary>
        public string? Auditorempid_Employee { get; set; }

        /// <summary>
        /// Approverempid
        /// </summary>
        public Int32? Approverempid { get; set; }

        /// <summary>
        /// Approverempid_EmployeeIds
        /// </summary>
        public string? Approverempid_EmployeeIds { get; set; }

        /// <summary>
        /// Approverempid_EmployeeIds
        /// </summary>
        public string? Approverempid_Employee { get; set; }

        /// <summary>
        /// Scheduleddate
        /// </summary>
        public DateOnly? Scheduleddate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
