namespace DTOs.RootCauseFactor.List
{
    public class RootCauseFactorListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Factorcode
        /// </summary>
        public string? Factorcode { get; set; }

        /// <summary>
        /// Factorname
        /// </summary>
        public string? Factorname { get; set; }

        /// <summary>
        /// Causehierarchy
        /// </summary>
        public string? Causehierarchy { get; set; }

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
