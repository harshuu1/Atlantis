namespace DTOs.OperationalMetricsSheet.List
{
    public class OperationalMetricsSheetListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sheetcode
        /// </summary>
        public string? Sheetcode { get; set; }

        /// <summary>
        /// Reportingperiod
        /// </summary>
        public DateOnly? Reportingperiod { get; set; }

        /// <summary>
        /// Sheetgranularity
        /// </summary>
        public string? Sheetgranularity { get; set; }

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
        /// Headcount
        /// </summary>
        public int? Headcount { get; set; }

        /// <summary>
        /// Manhoursworked
        /// </summary>
        public decimal? Manhoursworked { get; set; }

        /// <summary>
        /// Kilometersdriven
        /// </summary>
        public decimal? Kilometersdriven { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
