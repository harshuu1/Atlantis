using DTOs;
namespace DTOs.IncidentCategory.CardView
{
    public class IncidentCategoryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Categorycode
        /// </summary>
        public string Categorycode { get; set; }

        /// <summary>
        /// Categoryname
        /// </summary>
        public string Categoryname { get; set; }

        /// <summary>
        /// Moduledomain
        /// </summary>
        public string Moduledomain { get; set; }

        /// <summary>
        /// Defaulthipo
        /// </summary>
        public bool? Defaulthipo { get; set; }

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
