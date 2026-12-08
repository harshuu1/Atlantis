using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.PermitToWork
{
    /// <summary>
    /// Represents the mapping model for PermitToWork and PrecautionsSelected checkbox relationship.
    /// </summary>
    public class PermitToWork_PrecautionsSelectedModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to PermitToWork.
        /// </summary>
        [Required]
        public Int32? PermitToWorkID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to PermitPrecaution.
        /// </summary>
        [Required]
        public Int32?  PermitPrecautionID { get; set; }

    }
}
