using DTOs;
namespace DTOs.NonConformance.CardView
{
    public class NonConformanceCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Ncnumber
        /// </summary>
        public string Ncnumber { get; set; }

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
        /// Nccategoryid
        /// </summary>
        public Int32 Nccategoryid { get; set; }

        /// <summary>
        /// Nccategoryid_IncidentCategoryIds
        /// </summary>
        public string? Nccategoryid_IncidentCategoryIds { get; set; }

        /// <summary>
        /// Nccategoryid_IncidentCategoryIds
        /// </summary>
        public string? Nccategoryid_IncidentCategory { get; set; }

        /// <summary>
        /// Affectedsystem
        /// </summary>
        public string Affectedsystem { get; set; }

        /// <summary>
        /// Ownerempid
        /// </summary>
        public Int32 Ownerempid { get; set; }

        /// <summary>
        /// Ownerempid_EmployeeIds
        /// </summary>
        public string? Ownerempid_EmployeeIds { get; set; }

        /// <summary>
        /// Ownerempid_EmployeeIds
        /// </summary>
        public string? Ownerempid_Employee { get; set; }

        /// <summary>
        /// Possiblecauseid
        /// </summary>
        public Int32? Possiblecauseid { get; set; }

        /// <summary>
        /// Possiblecauseid_RootCauseFactorIds
        /// </summary>
        public string? Possiblecauseid_RootCauseFactorIds { get; set; }

        /// <summary>
        /// Possiblecauseid_RootCauseFactorIds
        /// </summary>
        public string? Possiblecauseid_RootCauseFactor { get; set; }

        /// <summary>
        /// Ncdescription
        /// </summary>
        public string? Ncdescription { get; set; }

        /// <summary>
        /// Immediatecontainment
        /// </summary>
        public string Immediatecontainment { get; set; }

        /// <summary>
        /// Ncstatus
        /// </summary>
        public string Ncstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
