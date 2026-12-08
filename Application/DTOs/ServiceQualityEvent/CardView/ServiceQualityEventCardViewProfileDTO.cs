using DTOs;
namespace DTOs.ServiceQualityEvent.CardView
{
    public class ServiceQualityEventCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sqnumber
        /// </summary>
        public string Sqnumber { get; set; }

        /// <summary>
        /// Eventdate
        /// </summary>
        public DateTime Eventdate { get; set; }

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
        /// Sqcategoryid
        /// </summary>
        public Int32 Sqcategoryid { get; set; }

        /// <summary>
        /// Sqcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Sqcategoryid_IncidentCategoryIds { get; set; }

        /// <summary>
        /// Sqcategoryid_IncidentCategoryIds
        /// </summary>
        public string? Sqcategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Failuretype
        /// </summary>
        public string Failuretype { get; set; }

        /// <summary>
        /// Nonproductivehours
        /// </summary>
        public decimal Nonproductivehours { get; set; }

        /// <summary>
        /// Hourlyrate
        /// </summary>
        public decimal Hourlyrate { get; set; }

        /// <summary>
        /// Estimatedimpactcost
        /// </summary>
        public decimal? Estimatedimpactcost { get; set; }

        /// <summary>
        /// Rootcauseid
        /// </summary>
        public Int32? Rootcauseid { get; set; }

        /// <summary>
        /// Rootcauseid_RootCauseFactorIds
        /// </summary>
        public string? Rootcauseid_RootCauseFactorIds { get; set; }

        /// <summary>
        /// Rootcauseid_RootCauseFactorIds
        /// </summary>
        public string? Rootcauseid_RootCauseFactor { get; set; }

        /// <summary>
        /// Eventsummary
        /// </summary>
        public string? Eventsummary { get; set; }

        /// <summary>
        /// Sqstatus
        /// </summary>
        public string Sqstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
