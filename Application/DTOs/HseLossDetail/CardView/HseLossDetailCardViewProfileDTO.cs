using DTOs;
namespace DTOs.HseLossDetail.CardView
{
    public class HseLossDetailCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Losscategory
        /// </summary>
        public string Losscategory { get; set; }

        /// <summary>
        /// Affecteditemorperson
        /// </summary>
        public string Affecteditemorperson { get; set; }

        /// <summary>
        /// Injuryordamagetype
        /// </summary>
        public string Injuryordamagetype { get; set; }

        /// <summary>
        /// Quantitylost
        /// </summary>
        public decimal Quantitylost { get; set; }

        /// <summary>
        /// Unitcost
        /// </summary>
        public decimal Unitcost { get; set; }

        /// <summary>
        /// Totallosscost
        /// </summary>
        public decimal? Totallosscost { get; set; }

        /// <summary>
        /// Remarks
        /// </summary>
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to HseIncident.
        /// </summary>
        public Int32 HseIncidentId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
