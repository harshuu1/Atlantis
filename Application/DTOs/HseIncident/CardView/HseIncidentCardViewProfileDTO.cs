using DTOs;
namespace DTOs.HseIncident.CardView
{
    public class HseIncidentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Eventnumber
        /// </summary>
        public string Eventnumber { get; set; }

        /// <summary>
        /// Eventdate
        /// </summary>
        public DateTime Eventdate { get; set; }

        /// <summary>
        /// Summarytitle
        /// </summary>
        public string Summarytitle { get; set; }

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
        /// Incidentcategoryid
        /// </summary>
        public Int32 Incidentcategoryid { get; set; }

        /// <summary>
        /// Incidentcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Incidentcategoryid_IncidentCategoryIds { get; set; }

        /// <summary>
        /// Incidentcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Incidentcategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Reportedbyempid
        /// </summary>
        public Int32 Reportedbyempid { get; set; }

        /// <summary>
        /// Reportedbyempid_EmployeeIds
        /// </summary>
        public string? Reportedbyempid_EmployeeIds { get; set; }

        /// <summary>
        /// Reportedbyempid_EmployeeIds
        /// </summary>
        public string? Reportedbyempid_Employee { get; set; }

        /// <summary>
        /// Incidentdescription
        /// </summary>
        public string? Incidentdescription { get; set; }

        /// <summary>
        /// Immediateactions
        /// </summary>
        public string Immediateactions { get; set; }

        /// <summary>
        /// Severitylevel
        /// </summary>
        public int Severitylevel { get; set; }

        /// <summary>
        /// Likelihoodlevel
        /// </summary>
        public int Likelihoodlevel { get; set; }

        /// <summary>
        /// Calculatedriskscore
        /// </summary>
        public int? Calculatedriskscore { get; set; }

        /// <summary>
        /// Ishighpotential
        /// </summary>
        public bool? Ishighpotential { get; set; }

        /// <summary>
        /// Medicallogrequired
        /// </summary>
        public bool? Medicallogrequired { get; set; }

        /// <summary>
        /// Incidentstatus
        /// </summary>
        public string Incidentstatus { get; set; }
        /// ReporterSignature
        public byte[]? ReporterSignature { get; set; }
        private string? _ReporterSignatureBase64;
        /// <summary>
        /// Gets or sets the ReporterSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? ReporterSignatureBase64
        {
            get => !string.IsNullOrEmpty(_ReporterSignatureBase64) ? _ReporterSignatureBase64 : (ReporterSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(ReporterSignature)}" : null);
            set => _ReporterSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
