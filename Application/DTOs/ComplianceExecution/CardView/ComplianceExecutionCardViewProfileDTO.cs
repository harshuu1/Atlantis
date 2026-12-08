using DTOs;
namespace DTOs.ComplianceExecution.CardView
{
    public class ComplianceExecutionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Executioncode
        /// </summary>
        public string Executioncode { get; set; }

        /// <summary>
        /// Templateid
        /// </summary>
        public Int32 Templateid { get; set; }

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
        /// Siteid
        /// </summary>
        public Int32 Siteid { get; set; }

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
        public Int32 Auditorempid { get; set; }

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
        public Int32 Approverempid { get; set; }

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
        public DateOnly Scheduleddate { get; set; }

        /// <summary>
        /// Completeddate
        /// </summary>
        public DateOnly? Completeddate { get; set; }

        /// <summary>
        /// Questionschecked
        /// </summary>
        public int Questionschecked { get; set; }

        /// <summary>
        /// Questionscompliant
        /// </summary>
        public int Questionscompliant { get; set; }

        /// <summary>
        /// Compliancepercent
        /// </summary>
        public decimal? Compliancepercent { get; set; }

        /// <summary>
        /// Executionstatus
        /// </summary>
        public string Executionstatus { get; set; }
        /// AuditorSignature
        public byte[]? AuditorSignature { get; set; }
        private string? _AuditorSignatureBase64;
        /// <summary>
        /// Gets or sets the AuditorSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? AuditorSignatureBase64
        {
            get => !string.IsNullOrEmpty(_AuditorSignatureBase64) ? _AuditorSignatureBase64 : (AuditorSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(AuditorSignature)}" : null);
            set => _AuditorSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
