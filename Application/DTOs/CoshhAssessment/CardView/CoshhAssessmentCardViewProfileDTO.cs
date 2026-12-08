using DTOs;
namespace DTOs.CoshhAssessment.CardView
{
    public class CoshhAssessmentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Coshhcode
        /// </summary>
        public string Coshhcode { get; set; }

        /// <summary>
        /// Substancename
        /// </summary>
        public string Substancename { get; set; }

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
        /// Activityprocess
        /// </summary>
        public string Activityprocess { get; set; }

        /// <summary>
        /// Twa8hrlimit
        /// </summary>
        public decimal Twa8hrlimit { get; set; }

        /// <summary>
        /// Stel15minlimit
        /// </summary>
        public decimal Stel15minlimit { get; set; }

        /// <summary>
        /// Healthsurveillancereq
        /// </summary>
        public bool? Healthsurveillancereq { get; set; }

        /// <summary>
        /// Firstaidprotocol
        /// </summary>
        public string? Firstaidprotocol { get; set; }

        /// <summary>
        /// Spillagedisposal
        /// </summary>
        public string Spillagedisposal { get; set; }

        /// <summary>
        /// Riskbandid
        /// </summary>
        public Int32 Riskbandid { get; set; }

        /// <summary>
        /// Riskbandid_RiskMatrixBandIds
        /// </summary>
        public string? Riskbandid_RiskMatrixBandIds { get; set; }

        /// <summary>
        /// Riskbandid_RiskMatrixBandIds
        /// </summary>
        public string? Riskbandid_RiskMatrixBand { get; set; }

        /// <summary>
        /// Assessorempid
        /// </summary>
        public Int32 Assessorempid { get; set; }

        /// <summary>
        /// Assessorempid_EmployeeIds
        /// </summary>
        public string? Assessorempid_EmployeeIds { get; set; }

        /// <summary>
        /// Assessorempid_EmployeeIds
        /// </summary>
        public string? Assessorempid_Employee { get; set; }

        /// <summary>
        /// Reviewdate
        /// </summary>
        public DateOnly Reviewdate { get; set; }

        /// <summary>
        /// Coshhstatus
        /// </summary>
        public string Coshhstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
