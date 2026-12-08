using DTOs;
namespace DTOs.TrainingParticipant.CardView
{
    public class TrainingParticipantCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Employeeid
        /// </summary>
        public Int32 Employeeid { get; set; }

        /// <summary>
        /// Employeeid_EmployeeIds
        /// </summary>
        public string? Employeeid_EmployeeIds { get; set; }

        /// <summary>
        /// Employeeid_EmployeeIds
        /// </summary>
        public string? Employeeid_Employee { get; set; }

        /// <summary>
        /// Attendancestatus
        /// </summary>
        public string Attendancestatus { get; set; }

        /// <summary>
        /// Assessmentscore
        /// </summary>
        public decimal Assessmentscore { get; set; }

        /// <summary>
        /// Passedflag
        /// </summary>
        public bool? Passedflag { get; set; }

        /// <summary>
        /// Certificateissued
        /// </summary>
        public bool? Certificateissued { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to TrainingSession.
        /// </summary>
        public Int32 TrainingSessionId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
