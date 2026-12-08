using DTOs;
namespace DTOs.HseInvestigation.CardView
{
    public class HseInvestigationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Investigationno
        /// </summary>
        public string Investigationno { get; set; }

        /// <summary>
        /// Hseincidentid
        /// </summary>
        public Int32 Hseincidentid { get; set; }

        /// <summary>
        /// Hseincidentid_HseIncidentIds
        /// </summary>
        public string? Hseincidentid_HseIncidentIds { get; set; }

        /// <summary>
        /// Hseincidentid_HseIncidentIds
        /// </summary>
        public string? Hseincidentid_HseIncident { get; set; }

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
        /// Teamleadempid
        /// </summary>
        public Int32 Teamleadempid { get; set; }

        /// <summary>
        /// Teamleadempid_EmployeeIds
        /// </summary>
        public string? Teamleadempid_EmployeeIds { get; set; }

        /// <summary>
        /// Teamleadempid_EmployeeIds
        /// </summary>
        public string? Teamleadempid_Employee { get; set; }

        /// <summary>
        /// Lifesavingrulebreach
        /// </summary>
        public bool? Lifesavingrulebreach { get; set; }

        /// <summary>
        /// Probabilityrating
        /// </summary>
        public int Probabilityrating { get; set; }

        /// <summary>
        /// Potentialseverity
        /// </summary>
        public int Potentialseverity { get; set; }

        /// <summary>
        /// Investigationriskscore
        /// </summary>
        public int? Investigationriskscore { get; set; }

        /// <summary>
        /// Rootcausefactors
        /// </summary>
        public Int32? Rootcausefactors { get; set; }

        /// <summary>
        /// Rootcausefactors_RootCauseFactorIds
        /// </summary>
        public string? Rootcausefactors_RootCauseFactorIds { get; set; }

        /// <summary>
        /// Rootcausefactors_RootCauseFactorIds
        /// </summary>
        public string? Rootcausefactors_RootCauseFactor { get; set; }

        /// <summary>
        /// Rootcausenarrative
        /// </summary>
        public string? Rootcausenarrative { get; set; }

        /// <summary>
        /// Caparecommendations
        /// </summary>
        public string Caparecommendations { get; set; }

        /// <summary>
        /// Investigationstatus
        /// </summary>
        public string Investigationstatus { get; set; }
        /// LeadSignOff
        public byte[]? LeadSignOff { get; set; }
        private string? _LeadSignOffBase64;
        /// <summary>
        /// Gets or sets the LeadSignOff signature as Base64 encoded string for display.
        /// </summary>
        public string? LeadSignOffBase64
        {
            get => !string.IsNullOrEmpty(_LeadSignOffBase64) ? _LeadSignOffBase64 : (LeadSignOff != null ? $"data:image/png;base64,{Convert.ToBase64String(LeadSignOff)}" : null);
            set => _LeadSignOffBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
