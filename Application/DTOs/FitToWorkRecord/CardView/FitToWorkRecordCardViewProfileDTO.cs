using DTOs;
namespace DTOs.FitToWorkRecord.CardView
{
    public class FitToWorkRecordCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Ftwcode
        /// </summary>
        public string Ftwcode { get; set; }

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
        /// Screeningdate
        /// </summary>
        public DateOnly Screeningdate { get; set; }

        /// <summary>
        /// Validuntildate
        /// </summary>
        public DateOnly Validuntildate { get; set; }

        /// <summary>
        /// Medicalclearance
        /// </summary>
        public string Medicalclearance { get; set; }

        /// <summary>
        /// Tempcheckcelsius
        /// </summary>
        public decimal? Tempcheckcelsius { get; set; }

        /// <summary>
        /// Doctornotes
        /// </summary>
        public string? Doctornotes { get; set; }

        /// <summary>
        /// Iscleared
        /// </summary>
        public bool? Iscleared { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
