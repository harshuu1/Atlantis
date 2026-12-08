namespace DTOs.CoshhAssessment.List
{
    public class CoshhAssessmentListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Coshhcode
        /// </summary>
        public string? Coshhcode { get; set; }

        /// <summary>
        /// Substancename
        /// </summary>
        public string? Substancename { get; set; }

        /// <summary>
        /// Plantid
        /// </summary>
        public Int32? Plantid { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnitIds { get; set; }

        /// <summary>
        /// Plantid_BusinessUnitIds
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Worklocationid
        /// </summary>
        public Int32? Worklocationid { get; set; }

        /// <summary>
        /// Worklocationid_WorkLocationIds
        /// </summary>
        public string? Worklocationid_WorkLocationIds { get; set; }

        /// <summary>
        /// Worklocationid_WorkLocationIds
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Activityprocess
        /// </summary>
        public string? Activityprocess { get; set; }

        /// <summary>
        /// Twa8hrlimit
        /// </summary>
        public decimal? Twa8hrlimit { get; set; }

        /// <summary>
        /// Stel15minlimit
        /// </summary>
        public decimal? Stel15minlimit { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
