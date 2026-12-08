using DTOs;
namespace DTOs.ActionPriority.CardView
{
    public class ActionPriorityCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Prioritycode
        /// </summary>
        public string Prioritycode { get; set; }

        /// <summary>
        /// Priorityname
        /// </summary>
        public string Priorityname { get; set; }

        /// <summary>
        /// Targetsladays
        /// </summary>
        public int Targetsladays { get; set; }

        /// <summary>
        /// Badgecolor
        /// </summary>
        public string? Badgecolor { get; set; }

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
