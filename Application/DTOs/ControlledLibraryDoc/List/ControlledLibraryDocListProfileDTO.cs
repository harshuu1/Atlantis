namespace DTOs.ControlledLibraryDoc.List
{
    public class ControlledLibraryDocListProfileDTO
    {
        public Int32 ID { get; set; }

        /// <summary>
        /// Docnumber
        /// </summary>
        public string? Docnumber { get; set; }

        /// <summary>
        /// Doctitle
        /// </summary>
        public string? Doctitle { get; set; }

        /// <summary>
        /// Doccategory
        /// </summary>
        public string? Doccategory { get; set; }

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
        /// Versionno
        /// </summary>
        public string? Versionno { get; set; }

        /// <summary>
        /// Effectivedate
        /// </summary>
        public DateOnly? Effectivedate { get; set; }

        /// <summary>
        /// Reviewdate
        /// </summary>
        public DateOnly? Reviewdate { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }
}
