using DTOs;
namespace DTOs.PermitPrecautionLog.CardView
{
    public class PermitPrecautionLogCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Precautionid
        /// </summary>
        public Int32 Precautionid { get; set; }

        /// <summary>
        /// Precautionid_PermitPrecautionIds
        /// </summary>
        public string? Precautionid_PermitPrecautionIds { get; set; }

        /// <summary>
        /// Precautionid_PermitPrecautionIds
        /// </summary>
        public string? Precautionid_PermitPrecaution { get; set; }

        /// <summary>
        /// Ischecked
        /// </summary>
        public bool? Ischecked { get; set; }

        /// <summary>
        /// Verifiernotes
        /// </summary>
        public string Verifiernotes { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to PermitToWork.
        /// </summary>
        public Int32 PermitToWorkId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
