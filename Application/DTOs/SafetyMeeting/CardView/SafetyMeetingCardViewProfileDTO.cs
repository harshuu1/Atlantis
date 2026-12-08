using DTOs;
namespace DTOs.SafetyMeeting.CardView
{
    public class SafetyMeetingCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Meetingcode
        /// </summary>
        public string Meetingcode { get; set; }

        /// <summary>
        /// Meetingcategoryid
        /// </summary>
        public Int32 Meetingcategoryid { get; set; }

        /// <summary>
        /// Meetingcategoryid_MeetingCategoryIds
        /// </summary>
        public string? Meetingcategoryid_MeetingCategoryIds { get; set; }

        /// <summary>
        /// Meetingcategoryid_MeetingCategoryIds
        /// </summary>
        public string? Meetingcategoryid_MeetingCategory { get; set; }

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
        /// Meetingdate
        /// </summary>
        public DateTime Meetingdate { get; set; }

        /// <summary>
        /// Venuelocationid
        /// </summary>
        public Int32 Venuelocationid { get; set; }

        /// <summary>
        /// Venuelocationid_WorkLocationIds
        /// </summary>
        public string? Venuelocationid_WorkLocationIds { get; set; }

        /// <summary>
        /// Venuelocationid_WorkLocationIds
        /// </summary>
        public string? Venuelocationid_WorkLocation { get; set; }

        /// <summary>
        /// Chairempid
        /// </summary>
        public Int32 Chairempid { get; set; }

        /// <summary>
        /// Chairempid_EmployeeIds
        /// </summary>
        public string? Chairempid_EmployeeIds { get; set; }

        /// <summary>
        /// Chairempid_EmployeeIds
        /// </summary>
        public string? Chairempid_Employee { get; set; }

        /// <summary>
        /// Meetingtitle
        /// </summary>
        public string Meetingtitle { get; set; }

        /// <summary>
        /// Minutessummary
        /// </summary>
        public string? Minutessummary { get; set; }

        /// <summary>
        /// Ishighlevelmom
        /// </summary>
        public bool? Ishighlevelmom { get; set; }

        /// <summary>
        /// Meetingstatus
        /// </summary>
        public string Meetingstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
