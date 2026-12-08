using DTOs;
namespace DTOs.ContractorFirm.CardView
{
    public class ContractorFirmCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Contractorcode
        /// </summary>
        public string Contractorcode { get; set; }

        /// <summary>
        /// Contractorname
        /// </summary>
        public string Contractorname { get; set; }

        /// <summary>
        /// Servicescope
        /// </summary>
        public string Servicescope { get; set; }

        /// <summary>
        /// Contactemail
        /// </summary>
        public string Contactemail { get; set; }

        /// <summary>
        /// Phoneno
        /// </summary>
        public string? Phoneno { get; set; }

        /// <summary>
        /// Safetyrating
        /// </summary>
        public int? Safetyrating { get; set; }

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
