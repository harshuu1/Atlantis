using DTOs;
namespace DTOs.OperationalMetricsSheet.CardView
{
    public class OperationalMetricsSheetCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Sheetcode
        /// </summary>
        public string Sheetcode { get; set; }

        /// <summary>
        /// Reportingperiod
        /// </summary>
        public DateOnly Reportingperiod { get; set; }

        /// <summary>
        /// Sheetgranularity
        /// </summary>
        public string Sheetgranularity { get; set; }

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
        /// Headcount
        /// </summary>
        public int Headcount { get; set; }

        /// <summary>
        /// Manhoursworked
        /// </summary>
        public decimal Manhoursworked { get; set; }

        /// <summary>
        /// Kilometersdriven
        /// </summary>
        public decimal Kilometersdriven { get; set; }

        /// <summary>
        /// Recordablecases
        /// </summary>
        public int Recordablecases { get; set; }

        /// <summary>
        /// Losttimecases
        /// </summary>
        public int Losttimecases { get; set; }

        /// <summary>
        /// Calculatedltifr
        /// </summary>
        public decimal? Calculatedltifr { get; set; }

        /// <summary>
        /// Calculatedtrcf
        /// </summary>
        public decimal? Calculatedtrcf { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
