using DTOs;
namespace DTOs.ComplianceTemplate.CardView
{
    public class ComplianceTemplateCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Templatecode
        /// </summary>
        public string Templatecode { get; set; }

        /// <summary>
        /// Templatetitle
        /// </summary>
        public string Templatetitle { get; set; }

        /// <summary>
        /// Templatedomain
        /// </summary>
        public string Templatedomain { get; set; }

        /// <summary>
        /// Passthresholdpct
        /// </summary>
        public decimal Passthresholdpct { get; set; }

        /// <summary>
        /// Totalweightpoints
        /// </summary>
        public int Totalweightpoints { get; set; }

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
