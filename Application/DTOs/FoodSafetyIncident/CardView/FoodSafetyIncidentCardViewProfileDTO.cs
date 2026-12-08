using DTOs;
namespace DTOs.FoodSafetyIncident.CardView
{
    public class FoodSafetyIncidentCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Fscnumber
        /// </summary>
        public string Fscnumber { get; set; }

        /// <summary>
        /// Reportdate
        /// </summary>
        public DateTime Reportdate { get; set; }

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
        /// Siteid
        /// </summary>
        public Int32 Siteid { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSiteIds { get; set; }

        /// <summary>
        /// Siteid_OperationalSiteIds
        /// </summary>
        public string? Siteid_OperationalSite { get; set; }

        /// <summary>
        /// Patientname
        /// </summary>
        public string Patientname { get; set; }

        /// <summary>
        /// Patientcategory
        /// </summary>
        public string Patientcategory { get; set; }

        /// <summary>
        /// Roomnumber
        /// </summary>
        public string? Roomnumber { get; set; }

        /// <summary>
        /// Symptomssummary
        /// </summary>
        public string Symptomssummary { get; set; }

        /// <summary>
        /// Allergiesnotes
        /// </summary>
        public string? Allergiesnotes { get; set; }

        /// <summary>
        /// Medicdiagnosis
        /// </summary>
        public string Medicdiagnosis { get; set; }

        /// <summary>
        /// Fscstatus
        /// </summary>
        public string Fscstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
