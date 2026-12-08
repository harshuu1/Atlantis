using DTOs;
namespace DTOs.ChecklistResponse.CardView
{
    public class ChecklistResponseCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Questionref
        /// </summary>
        public string Questionref { get; set; }

        /// <summary>
        /// Selectedanswer
        /// </summary>
        public string Selectedanswer { get; set; }

        /// <summary>
        /// Compliancescore
        /// </summary>
        public int Compliancescore { get; set; }

        /// <summary>
        /// Findingnotes
        /// </summary>
        public string? Findingnotes { get; set; }

        /// <summary>
        /// Actionrequired
        /// </summary>
        public bool? Actionrequired { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to ComplianceExecution.
        /// </summary>
        public Int32 ComplianceExecutionId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
