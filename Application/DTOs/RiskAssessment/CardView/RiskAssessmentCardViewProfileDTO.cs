using DTOs;
namespace DTOs.RiskAssessment.CardView
{
    public class RiskAssessmentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Assessmentcode
        /// </summary>
        public string Assessmentcode { get; set; }

        /// <summary>
        /// Methodologytype
        /// </summary>
        public string Methodologytype { get; set; }

        /// <summary>
        /// Documentrefno
        /// </summary>
        public string? Documentrefno { get; set; }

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
        /// Assessmentdate
        /// </summary>
        public DateOnly Assessmentdate { get; set; }

        /// <summary>
        /// Reviewduedate
        /// </summary>
        public DateOnly Reviewduedate { get; set; }

        /// <summary>
        /// Taskscope
        /// </summary>
        public string Taskscope { get; set; }

        /// <summary>
        /// Initialriskscore
        /// </summary>
        public int Initialriskscore { get; set; }

        /// <summary>
        /// Residualriskscore
        /// </summary>
        public int Residualriskscore { get; set; }

        /// <summary>
        /// Riskreductionpct
        /// </summary>
        public decimal? Riskreductionpct { get; set; }

        /// <summary>
        /// Alarpjustified
        /// </summary>
        public bool? Alarpjustified { get; set; }

        /// <summary>
        /// Assessmentstatus
        /// </summary>
        public string Assessmentstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
