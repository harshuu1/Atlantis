using DTOs;
namespace DTOs.PermitToWork.CardView
{
    public class PermitToWorkCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Ptwnumber
        /// </summary>
        public string Ptwnumber { get; set; }

        /// <summary>
        /// Permitbarcode
        /// </summary>
        public string? Permitbarcode { get; set; }

        /// <summary>
        /// Permittypeid
        /// </summary>
        public Int32 Permittypeid { get; set; }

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
        /// Worklocationid
        /// </summary>
        public Int32 Worklocationid { get; set; }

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
        public Int32 Applicantempid { get; set; }

        /// <summary>
        /// Applicantempid_EmployeeIds
        /// </summary>
        public string? Applicantempid_EmployeeIds { get; set; }

        /// <summary>
        /// Applicantempid_EmployeeIds
        /// </summary>
        public string? Applicantempid_Employee { get; set; }

        /// <summary>
        /// Scopesummary
        /// </summary>
        public string Scopesummary { get; set; }

        /// <summary>
        /// Validfrom
        /// </summary>
        public DateTime Validfrom { get; set; }

        /// <summary>
        /// Validto
        /// </summary>
        public DateTime Validto { get; set; }

        /// <summary>
        /// Gastestrequired
        /// </summary>
        public bool? Gastestrequired { get; set; }

        /// <summary>
        /// Isolationverified
        /// </summary>
        public bool? Isolationverified { get; set; }

        /// <summary>
        /// Precautionsselected
        /// </summary>
        public Int32? Precautionsselected { get; set; }

        /// <summary>
        /// Precautionsselected_PermitPrecautionIds
        /// </summary>
        public string? Precautionsselected_PermitPrecautionIds { get; set; }

        /// <summary>
        /// Precautionsselected_PermitPrecautionIds
        /// </summary>
        public string? Precautionsselected_PermitPrecaution { get; set; }

        /// <summary>
        /// Ptwstatus
        /// </summary>
        public string Ptwstatus { get; set; }

        /// <summary>
        /// Closeoutremarks
        /// </summary>
        public string? Closeoutremarks { get; set; }
        /// IssuerSignature
        public byte[]? IssuerSignature { get; set; }
        private string? _IssuerSignatureBase64;
        /// <summary>
        /// Gets or sets the IssuerSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? IssuerSignatureBase64
        {
            get => !string.IsNullOrEmpty(_IssuerSignatureBase64) ? _IssuerSignatureBase64 : (IssuerSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(IssuerSignature)}" : null);
            set => _IssuerSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
