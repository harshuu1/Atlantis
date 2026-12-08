using DTOs;
namespace DTOs.TrainingCourse.CardView
{
    public class TrainingCourseCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Coursecode
        /// </summary>
        public string Coursecode { get; set; }

        /// <summary>
        /// Coursetitle
        /// </summary>
        public string Coursetitle { get; set; }

        /// <summary>
        /// Coursecategory
        /// </summary>
        public string Coursecategory { get; set; }

        /// <summary>
        /// Institutename
        /// </summary>
        public string? Institutename { get; set; }

        /// <summary>
        /// Validitymonths
        /// </summary>
        public int Validitymonths { get; set; }

        /// <summary>
        /// Standardfee
        /// </summary>
        public decimal? Standardfee { get; set; }

        /// <summary>
        /// Ismandatory
        /// </summary>
        public bool? Ismandatory { get; set; }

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
