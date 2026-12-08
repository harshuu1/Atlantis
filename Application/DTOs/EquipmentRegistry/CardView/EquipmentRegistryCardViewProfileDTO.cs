using DTOs;
namespace DTOs.EquipmentRegistry.CardView
{
    public class EquipmentRegistryCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Equipmentcode
        /// </summary>
        public string Equipmentcode { get; set; }

        /// <summary>
        /// Assetbarcode
        /// </summary>
        public string? Assetbarcode { get; set; }

        /// <summary>
        /// Equipmentname
        /// </summary>
        public string Equipmentname { get; set; }

        /// <summary>
        /// Categoryid
        /// </summary>
        public Int32 Categoryid { get; set; }

        /// <summary>
        /// Categoryid_EquipmentCategoryIds
        /// </summary>
        public string? Categoryid_EquipmentCategoryIds { get; set; }

        /// <summary>
        /// Categoryid_EquipmentCategoryIds
        /// </summary>
        public string? Categoryid_EquipmentCategory { get; set; }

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
        /// Siteid
        /// </summary>
        public Int32 Siteid { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSiteIds { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSite { get; set; }

        /// <summary>
        /// Serialnumber
        /// </summary>
        public string Serialnumber { get; set; }

        /// <summary>
        /// Lastinspectiondate
        /// </summary>
        public DateOnly Lastinspectiondate { get; set; }

        /// <summary>
        /// Nextduedate
        /// </summary>
        public DateOnly Nextduedate { get; set; }

        /// <summary>
        /// Compliancestatus
        /// </summary>
        public string Compliancestatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
