using DTOs;
namespace DTOs.MeetingMinuteItem.CardView
{
    public class MeetingMinuteItemCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Itemorder
        /// </summary>
        public int Itemorder { get; set; }

        /// <summary>
        /// Discussiontopic
        /// </summary>
        public string Discussiontopic { get; set; }

        /// <summary>
        /// Decisionsummary
        /// </summary>
        public string Decisionsummary { get; set; }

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
        /// Targetdate
        /// </summary>
        public DateOnly Targetdate { get; set; }

        /// <summary>
        /// Actioncreated
        /// </summary>
        public bool? Actioncreated { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to SafetyMeeting.
        /// </summary>
        public Int32 SafetyMeetingId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
