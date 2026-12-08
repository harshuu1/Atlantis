using DTOs;
namespace DTOs.ChecklistQuestion.CardView
{
    public class ChecklistQuestionCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Questionorder
        /// </summary>
        public int Questionorder { get; set; }

        /// <summary>
        /// Sectiontitle
        /// </summary>
        public string Sectiontitle { get; set; }

        /// <summary>
        /// Questionprompt
        /// </summary>
        public string Questionprompt { get; set; }

        /// <summary>
        /// Responsetype
        /// </summary>
        public string Responsetype { get; set; }

        /// <summary>
        /// Weightscore
        /// </summary>
        public int Weightscore { get; set; }

        /// <summary>
        /// Mandatoryevidence
        /// </summary>
        public bool? Mandatoryevidence { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to ComplianceTemplate.
        /// </summary>
        public Int32 ComplianceTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
