using DTOs;
namespace DTOs.MeetingCategory.CardView
{
    public class MeetingCategoryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Meetingtypecode
        /// </summary>
        public string Meetingtypecode { get; set; }

        /// <summary>
        /// Meetingtypename
        /// </summary>
        public string Meetingtypename { get; set; }

        /// <summary>
        /// Cadence
        /// </summary>
        public string Cadence { get; set; }

        /// <summary>
        /// Ishighlevel
        /// </summary>
        public bool? Ishighlevel { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
