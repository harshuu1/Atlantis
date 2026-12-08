using DTOs;
namespace DTOs.ObservationCategory.CardView
{
    public class ObservationCategoryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Obscode
        /// </summary>
        public string Obscode { get; set; }

        /// <summary>
        /// Obscategoryname
        /// </summary>
        public string Obscategoryname { get; set; }

        /// <summary>
        /// Obsclassification
        /// </summary>
        public string Obsclassification { get; set; }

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
