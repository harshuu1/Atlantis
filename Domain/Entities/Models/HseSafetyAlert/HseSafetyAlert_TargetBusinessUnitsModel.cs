using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.HseSafetyAlert
{
    /// <summary>
    /// Represents the mapping model for HseSafetyAlert and TargetBusinessUnits checkbox relationship.
    /// </summary>
    public class HseSafetyAlert_TargetBusinessUnitsModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to HseSafetyAlert.
        /// </summary>
        [Required]
        public Int32? HseSafetyAlertID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to BusinessUnit.
        /// </summary>
        [Required]
        public Int32?  BusinessUnitID { get; set; }

    }
}
