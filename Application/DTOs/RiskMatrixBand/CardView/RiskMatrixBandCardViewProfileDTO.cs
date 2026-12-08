using DTOs;
namespace DTOs.RiskMatrixBand.CardView
{
    public class RiskMatrixBandCardViewProfileDTO : FormEventBaseDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Matrixcode
        /// </summary>
        public string Matrixcode { get; set; }

        /// <summary>
        /// Bandname
        /// </summary>
        public string Bandname { get; set; }

        /// <summary>
        /// Severityvalue
        /// </summary>
        public int Severityvalue { get; set; }

        /// <summary>
        /// Likelihoodvalue
        /// </summary>
        public int Likelihoodvalue { get; set; }

        /// <summary>
        /// Riskscorevalue
        /// </summary>
        public int? Riskscorevalue { get; set; }

        /// <summary>
        /// Bandcolor
        /// </summary>
        public string? Bandcolor { get; set; }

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
