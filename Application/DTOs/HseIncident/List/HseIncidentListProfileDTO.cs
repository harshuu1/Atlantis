namespace DTOs.HseIncident.List
{
    public class HseIncidentListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Eventnumber
        /// </summary>
        public string? Eventnumber { get; set; }

        /// <summary>
        /// Eventdate
        /// </summary>
        public DateTime? Eventdate { get; set; }

        /// <summary>
        /// Summarytitle
        /// </summary>
        public string? Summarytitle { get; set; }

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
        /// Incidentcategoryid
        /// </summary>
        public Int32? Incidentcategoryid { get; set; }

        /// <summary>
        /// Incidentcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Incidentcategoryid_IncidentCategoryIds { get; set; }

        /// <summary>
        /// Incidentcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Incidentcategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
