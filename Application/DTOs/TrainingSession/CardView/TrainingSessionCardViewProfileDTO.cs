using DTOs;
namespace DTOs.TrainingSession.CardView
{
    public class TrainingSessionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sessioncode
        /// </summary>
        public string Sessioncode { get; set; }

        /// <summary>
        /// Courseid
        /// </summary>
        public Int32 Courseid { get; set; }

        /// <summary>
        /// Courseid_TrainingCourseIds
        /// </summary>
        public string? Courseid_TrainingCourseIds { get; set; }

        /// <summary>
        /// Courseid_TrainingCourseIds
        /// </summary>
        public string? Courseid_TrainingCourse { get; set; }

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
        /// Instructorname
        /// </summary>
        public string Instructorname { get; set; }

        /// <summary>
        /// Sessiondate
        /// </summary>
        public DateOnly Sessiondate { get; set; }

        /// <summary>
        /// Durationhours
        /// </summary>
        public TimeSpan Durationhours { get; set; }

        /// <summary>
        /// Enrolledcount
        /// </summary>
        public int Enrolledcount { get; set; }

        /// <summary>
        /// Costperparticipant
        /// </summary>
        public decimal Costperparticipant { get; set; }

        /// <summary>
        /// Totalsessioncost
        /// </summary>
        public decimal? Totalsessioncost { get; set; }

        /// <summary>
        /// Sessionstatus
        /// </summary>
        public string Sessionstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
