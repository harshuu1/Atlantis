using DTOs;
namespace DTOs.ChangeManagement.CardView
{
    public class ChangeManagementCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Mocnumber
        /// </summary>
        public string Mocnumber { get; set; }

        /// <summary>
        /// Mocvariant
        /// </summary>
        public string Mocvariant { get; set; }

        /// <summary>
        /// Requestdate
        /// </summary>
        public DateOnly Requestdate { get; set; }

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
        /// Coordinatorempid
        /// </summary>
        public Int32 Coordinatorempid { get; set; }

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
        public string Changetitle { get; set; }

        /// <summary>
        /// Reasonforchange
        /// </summary>
        public string Reasonforchange { get; set; }

        /// <summary>
        /// Impactreview
        /// </summary>
        public string? Impactreview { get; set; }

        /// <summary>
        /// Isreplacement
        /// </summary>
        public bool? Isreplacement { get; set; }

        /// <summary>
        /// Affectedareas
        /// </summary>
        public Int32? Affectedareas { get; set; }

        /// <summary>
        /// Affectedareas_WorkLocationIds
        /// </summary>
        public string? Affectedareas_WorkLocationIds { get; set; }

        /// <summary>
        /// Affectedareas_WorkLocationIds
        /// </summary>
        public string? Affectedareas_WorkLocation { get; set; }

        /// <summary>
        /// Riskmatrixid
        /// </summary>
        public Int32 Riskmatrixid { get; set; }

        /// <summary>
        /// Riskmatrixid_RiskMatrixBandIds
        /// </summary>
        public string? Riskmatrixid_RiskMatrixBandIds { get; set; }

        /// <summary>
        /// Riskmatrixid_RiskMatrixBandIds
        /// </summary>
        public string? Riskmatrixid_RiskMatrixBand { get; set; }

        /// <summary>
        /// Authorizerempid
        /// </summary>
        public Int32 Authorizerempid { get; set; }

        /// <summary>
        /// Authorizerempid_EmployeeIds
        /// </summary>
        public string? Authorizerempid_EmployeeIds { get; set; }

        /// <summary>
        /// Authorizerempid_EmployeeIds
        /// </summary>
        public string? Authorizerempid_Employee { get; set; }

        /// <summary>
        /// Mocstatus
        /// </summary>
        public string Mocstatus { get; set; }
        /// AuthorizerSignOff
        public byte[]? AuthorizerSignOff { get; set; }
        private string? _AuthorizerSignOffBase64;
        /// <summary>
        /// Gets or sets the AuthorizerSignOff signature as Base64 encoded string for display.
        /// </summary>
        public string? AuthorizerSignOffBase64
        {
            get => !string.IsNullOrEmpty(_AuthorizerSignOffBase64) ? _AuthorizerSignOffBase64 : (AuthorizerSignOff != null ? $"data:image/png;base64,{Convert.ToBase64String(AuthorizerSignOff)}" : null);
            set => _AuthorizerSignOffBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
