using DTOs;
namespace DTOs.EquipmentCategory.CardView
{
    public class EquipmentCategoryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Equipcatcode
        /// </summary>
        public string Equipcatcode { get; set; }

        /// <summary>
        /// Categoryname
        /// </summary>
        public string Categoryname { get; set; }

        /// <summary>
        /// Inspectioncycledays
        /// </summary>
        public int Inspectioncycledays { get; set; }

        /// <summary>
        /// Requirescalibration
        /// </summary>
        public bool? Requirescalibration { get; set; }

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
