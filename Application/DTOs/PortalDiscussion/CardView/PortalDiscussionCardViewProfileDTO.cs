using DTOs;
namespace DTOs.PortalDiscussion.CardView
{
    public class PortalDiscussionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Topiccode
        /// </summary>
        public string Topiccode { get; set; }

        /// <summary>
        /// Topictitle
        /// </summary>
        public string Topictitle { get; set; }

        /// <summary>
        /// Posttype
        /// </summary>
        public string Posttype { get; set; }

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
        /// Authorempid
        /// </summary>
        public Int32 Authorempid { get; set; }

        /// <summary>
        /// Authorempid_EmployeeIds
        /// </summary>
        public string? Authorempid_EmployeeIds { get; set; }

        /// <summary>
        /// Authorempid_EmployeeIds
        /// </summary>
        public string? Authorempid_Employee { get; set; }

        /// <summary>
        /// Bodycontent
        /// </summary>
        public string? Bodycontent { get; set; }

        /// <summary>
        /// Posteddate
        /// </summary>
        public DateTime Posteddate { get; set; }

        /// <summary>
        /// Ispinned
        /// </summary>
        public bool? Ispinned { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
