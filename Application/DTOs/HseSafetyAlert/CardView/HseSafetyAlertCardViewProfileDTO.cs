using DTOs;
namespace DTOs.HseSafetyAlert.CardView
{
    public class HseSafetyAlertCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Alertcode
        /// </summary>
        public string Alertcode { get; set; }

        /// <summary>
        /// Alertdate
        /// </summary>
        public DateOnly Alertdate { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Alerttitle
        /// </summary>
        public string Alerttitle { get; set; }

        /// <summary>
        /// Targetbusinessunits
        /// </summary>
        public Int32? Targetbusinessunits { get; set; }

        /// <summary>
        /// Targetbusinessunits_BusinessUnitIds
        /// </summary>
        public string? Targetbusinessunits_BusinessUnitIds { get; set; }

        /// <summary>
        /// Targetbusinessunits_BusinessUnitIds
        /// </summary>
        public string? Targetbusinessunits_BusinessUnit { get; set; }

        /// <summary>
        /// Lessonslearned
        /// </summary>
        public string? Lessonslearned { get; set; }

        /// <summary>
        /// Recommendedcontrols
        /// </summary>
        public string Recommendedcontrols { get; set; }

        /// <summary>
        /// Ispublished
        /// </summary>
        public bool? Ispublished { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
