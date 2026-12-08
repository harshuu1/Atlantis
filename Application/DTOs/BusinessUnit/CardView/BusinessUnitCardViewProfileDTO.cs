using DTOs;
namespace DTOs.BusinessUnit.CardView
{
    public class BusinessUnitCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Bucode
        /// </summary>
        public string Bucode { get; set; }

        /// <summary>
        /// Buname
        /// </summary>
        public string Buname { get; set; }

        /// <summary>
        /// Companyid
        /// </summary>
        public Int32 Companyid { get; set; }

        /// <summary>
        /// Companyid_CompanyEntityIds
        /// </summary>
        public string? Companyid_CompanyEntityIds { get; set; }

        /// <summary>
        /// Companyid_CompanyEntityIds
        /// </summary>
        public string? Companyid_CompanyEntity { get; set; }

        /// <summary>
        /// Regionname
        /// </summary>
        public string Regionname { get; set; }

        /// <summary>
        /// Countryname
        /// </summary>
        public string Countryname { get; set; }

        /// <summary>
        /// Manageremail
        /// </summary>
        public string? Manageremail { get; set; }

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
