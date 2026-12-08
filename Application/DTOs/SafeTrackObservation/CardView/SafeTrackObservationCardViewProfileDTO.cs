using DTOs;
namespace DTOs.SafeTrackObservation.CardView
{
    public class SafeTrackObservationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Observationcode
        /// </summary>
        public string Observationcode { get; set; }

        /// <summary>
        /// Observeddate
        /// </summary>
        public DateTime Observeddate { get; set; }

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
        /// Observerempid
        /// </summary>
        public Int32 Observerempid { get; set; }

        /// <summary>
        /// Observerempid_EmployeeIds
        /// </summary>
        public string? Observerempid_EmployeeIds { get; set; }

        /// <summary>
        /// Observerempid_EmployeeIds
        /// </summary>
        public string? Observerempid_Employee { get; set; }

        /// <summary>
        /// Obscategoryid
        /// </summary>
        public Int32 Obscategoryid { get; set; }

        /// <summary>
        /// Obscategoryid_ObservationCategoryIds
        /// </summary>
        public string? Obscategoryid_ObservationCategoryIds { get; set; }

        /// <summary>
        /// Obscategoryid_ObservationCategoryIds
        /// </summary>
        public string? Obscategoryid_ObservationCategory { get; set; }

        /// <summary>
        /// Observationtypes
        /// </summary>
        public string? Observationtypes { get; set; }

        /// <summary>
        /// Observationtypes_ObservationCategoryIds
        /// </summary>
        public string? Observationtypes_ObservationCategoryIds { get; set; }

        /// <summary>
        /// Observationtypes_ObservationCategoryIds
        /// </summary>
        public string? Observationtypes_ObservationCategory { get; set; }

        /// <summary>
        /// Isunsafeact
        /// </summary>
        public bool? Isunsafeact { get; set; }

        /// <summary>
        /// Immediateactiontaken
        /// </summary>
        public string Immediateactiontaken { get; set; }

        /// <summary>
        /// Observationnotes
        /// </summary>
        public string? Observationnotes { get; set; }

        /// <summary>
        /// Obsstatus
        /// </summary>
        public string Obsstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
