using DTOs;
namespace DTOs.PermitPrecaution.CardView
{
    public class PermitPrecautionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Precautioncode
        /// </summary>
        public string Precautioncode { get; set; }

        /// <summary>
        /// Precautiontitle
        /// </summary>
        public string Precautiontitle { get; set; }

        /// <summary>
        /// Precautiongroup
        /// </summary>
        public string Precautiongroup { get; set; }

        /// <summary>
        /// Permittypeid
        /// </summary>
        public Int32 Permittypeid { get; set; }

        /// <summary>
        /// Permittypeid_PermitTypeMasterIds
        /// </summary>
        public string? Permittypeid_PermitTypeMasterIds { get; set; }

        /// <summary>
        /// Permittypeid_PermitTypeMasterIds
        /// </summary>
        public string? Permittypeid_PermitTypeMaster { get; set; }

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
