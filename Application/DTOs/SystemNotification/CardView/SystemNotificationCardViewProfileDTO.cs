using DTOs;
namespace DTOs.SystemNotification.CardView
{
    public class SystemNotificationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Noticecode
        /// </summary>
        public string Noticecode { get; set; }

        /// <summary>
        /// Noticetitle
        /// </summary>
        public string Noticetitle { get; set; }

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
        /// Targetsites
        /// </summary>
        public Int32? Targetsites { get; set; }

        /// <summary>
        /// Targetsites_OperationalSiteIds
        /// </summary>
        public string? Targetsites_OperationalSiteIds { get; set; }

        /// <summary>
        /// Targetsites_OperationalSiteIds
        /// </summary>
        public string? Targetsites_OperationalSite { get; set; }

        /// <summary>
        /// Severitylevel
        /// </summary>
        public string Severitylevel { get; set; }

        /// <summary>
        /// Messagebody
        /// </summary>
        public string Messagebody { get; set; }

        /// <summary>
        /// Sentat
        /// </summary>
        public DateTime Sentat { get; set; }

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
