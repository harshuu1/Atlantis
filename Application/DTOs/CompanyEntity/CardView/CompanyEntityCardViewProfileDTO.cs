using DTOs;
namespace DTOs.CompanyEntity.CardView
{
    public class CompanyEntityCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Companycode
        /// </summary>
        public string Companycode { get; set; }

        /// <summary>
        /// Companyname
        /// </summary>
        public string Companyname { get; set; }

        /// <summary>
        /// Industrysector
        /// </summary>
        public string Industrysector { get; set; }

        /// <summary>
        /// Tenantkey
        /// </summary>
        public string Tenantkey { get; set; }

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
