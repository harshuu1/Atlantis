namespace DTOs.HazardControlItem.List
{
    public class HazardControlItemListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Activitystep
        /// </summary>
        public string? Activitystep { get; set; }

        /// <summary>
        /// Hazarddescription
        /// </summary>
        public string? Hazarddescription { get; set; }

        /// <summary>
        /// Existingcontrols
        /// </summary>
        public string? Existingcontrols { get; set; }

        /// <summary>
        /// Proposedcontrols
        /// </summary>
        public string? Proposedcontrols { get; set; }

        /// <summary>
        /// Initiallikelihood
        /// </summary>
        public int? Initiallikelihood { get; set; }

        /// <summary>
        /// Initialseverity
        /// </summary>
        public int? Initialseverity { get; set; }

        /// <summary>
        /// Initialriskrating
        /// </summary>
        public int? Initialriskrating { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to RiskAssessment.
        /// </summary>
        public Int32 RiskAssessmentId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
