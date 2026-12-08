using DTOs;
namespace DTOs.AuthorityDelegation.CardView
{
    public class AuthorityDelegationCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Delegationcode
        /// </summary>
        public string Delegationcode { get; set; }

        /// <summary>
        /// Fromempid
        /// </summary>
        public Int32 Fromempid { get; set; }

        /// <summary>
        /// Fromempid_EmployeeIds
        /// </summary>
        public string? Fromempid_EmployeeIds { get; set; }

        /// <summary>
        /// Fromempid_EmployeeIds
        /// </summary>
        public string? Fromempid_Employee { get; set; }

        /// <summary>
        /// Toempid
        /// </summary>
        public Int32 Toempid { get; set; }

        /// <summary>
        /// Toempid_EmployeeIds
        /// </summary>
        public string? Toempid_EmployeeIds { get; set; }

        /// <summary>
        /// Toempid_EmployeeIds
        /// </summary>
        public string? Toempid_Employee { get; set; }

        /// <summary>
        /// Modulescope
        /// </summary>
        public string Modulescope { get; set; }

        /// <summary>
        /// Validfrom
        /// </summary>
        public DateOnly Validfrom { get; set; }

        /// <summary>
        /// Validto
        /// </summary>
        public DateOnly Validto { get; set; }

        /// <summary>
        /// Isactive
        /// </summary>
        public bool? Isactive { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
