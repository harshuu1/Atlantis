using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.ChangeManagement
{
    /// <summary>
    /// Represents the mapping model for ChangeManagement and AffectedAreas checkbox relationship.
    /// </summary>
    public class ChangeManagement_AffectedAreasModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to ChangeManagement.
        /// </summary>
        [Required]
        public Int32? ChangeManagementID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to WorkLocation.
        /// </summary>
        [Required]
        public Int32?  WorkLocationID { get; set; }

    }
}
