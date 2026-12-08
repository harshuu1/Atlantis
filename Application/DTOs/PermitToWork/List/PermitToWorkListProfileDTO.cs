namespace DTOs.PermitToWork.List
{
    public class PermitToWorkListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Ptwnumber
        /// </summary>
        public string? Ptwnumber { get; set; }

        /// <summary>
        /// Permittypeid
        /// </summary>
        public Int32? Permittypeid { get; set; }

        /// <summary>
        /// Permittypeid_PermitTypeMasterIds
        /// </summary>
        public string? Permittypeid_PermitTypeMasterIds { get; set; }

        /// <summary>
        /// Permittypeid_PermitTypeMasterIds
        /// </summary>
        public string? Permittypeid_PermitTypeMaster { get; set; }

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
        /// Worklocationid
        /// </summary>
        public Int32? Worklocationid { get; set; }

        /// <summary>
        /// Worklocationid_WorkLocationIds
        /// </summary>
        public string? Worklocationid_WorkLocationIds { get; set; }

        /// <summary>
        /// Worklocationid_WorkLocationIds
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Contractorid
        /// </summary>
        public Int32? Contractorid { get; set; }

        /// <summary>
        /// Contractorid_ContractorFirmIds
        /// </summary>
        public string? Contractorid_ContractorFirmIds { get; set; }

        /// <summary>
        /// Contractorid_ContractorFirmIds
        /// </summary>
        public string? Contractorid_ContractorFirm { get; set; }

        /// <summary>
        /// Applicantempid
        /// </summary>
        public Int32? Applicantempid { get; set; }

        /// <summary>
        /// Applicantempid_EmployeeIds
        /// </summary>
        public string? Applicantempid_EmployeeIds { get; set; }

        /// <summary>
        /// Applicantempid_EmployeeIds
        /// </summary>
        public string? Applicantempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
