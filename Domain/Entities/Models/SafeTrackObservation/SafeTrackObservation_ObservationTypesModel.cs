using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models.SafeTrackObservation
{
    /// <summary>
    /// Represents the mapping model for SafeTrackObservation and ObservationTypes checkbox relationship.
    /// </summary>
    public class SafeTrackObservation_ObservationTypesModel
    {
        /// <summary>
        /// Gets or sets the unique identifier for this mapping record.
        /// </summary>
        [Key]
        public int ID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to SafeTrackObservation.
        /// </summary>
        [Required]
        public Int32? SafeTrackObservationID { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to ObservationCategory.
        /// </summary>
        [Required]
        public Int32?  ObservationCategoryID { get; set; }

    }
}
