using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.HseInvestigation
{
    /// <summary>
    /// Represents the mapping model for HseInvestigation and RootCauseFactors checkbox relationship.
    /// </summary>
    public class HseInvestigation_RootCauseFactorsModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to HseInvestigation.
        /// </summary>
        [Required]
        public Int32? HseInvestigationID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to RootCauseFactor.
        /// </summary>
        [Required]
        public Int32?  RootCauseFactorID { get; set; }

    }
}
