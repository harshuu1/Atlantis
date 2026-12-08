namespace DTOs.HseInvestigation.List
{
    public class HseInvestigationListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Investigationno
        /// </summary>
        public string? Investigationno { get; set; }

        /// <summary>
        /// Hseincidentid
        /// </summary>
        public Int32? Hseincidentid { get; set; }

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
        /// Teamleadempid
        /// </summary>
        public Int32? Teamleadempid { get; set; }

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
        public int? Probabilityrating { get; set; }

        /// <summary>
        /// Potentialseverity
        /// </summary>
        public int? Potentialseverity { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
