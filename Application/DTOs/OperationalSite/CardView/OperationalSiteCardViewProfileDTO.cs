using DTOs;
namespace DTOs.OperationalSite.CardView
{
    public class OperationalSiteCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sitecode
        /// </summary>
        public string Sitecode { get; set; }

        /// <summary>
        /// Sitename
        /// </summary>
        public string Sitename { get; set; }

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
        /// Sitetype
        /// </summary>
        public string Sitetype { get; set; }

        /// <summary>
        /// Geocoordinates
        /// </summary>
        public string? Geocoordinates { get; set; }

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
