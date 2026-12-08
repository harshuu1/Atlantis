using DTOs;
namespace DTOs.MedicalClinicLog.CardView
{
    public class MedicalClinicLogCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Lognumber
        /// </summary>
        public string Lognumber { get; set; }

        /// <summary>
        /// Visitdate
        /// </summary>
        public DateTime Visitdate { get; set; }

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
        /// Patientempid
        /// </summary>
        public Int32 Patientempid { get; set; }

        /// <summary>
        /// Patientempid_EmployeeIds
        /// </summary>
        public string? Patientempid_EmployeeIds { get; set; }

        /// <summary>
        /// Patientempid_EmployeeIds
        /// </summary>
        public string? Patientempid_Employee { get; set; }

        /// <summary>
        /// Relatedincidentid
        /// </summary>
        public Int32? Relatedincidentid { get; set; }

        /// <summary>
        /// Relatedincidentid_HseIncidentIds
        /// </summary>
        public string? Relatedincidentid_HseIncidentIds { get; set; }

        /// <summary>
        /// Relatedincidentid_HseIncidentIds
        /// </summary>
        public string? Relatedincidentid_HseIncident { get; set; }

        /// <summary>
        /// Visitcategory
        /// </summary>
        public string Visitcategory { get; set; }

        /// <summary>
        /// Diagnosisnotes
        /// </summary>
        public string Diagnosisnotes { get; set; }

        /// <summary>
        /// Treatmentgiven
        /// </summary>
        public string Treatmentgiven { get; set; }

        /// <summary>
        /// Dayslost
        /// </summary>
        public int Dayslost { get; set; }

        /// <summary>
        /// Fitforduty
        /// </summary>
        public bool? Fitforduty { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
