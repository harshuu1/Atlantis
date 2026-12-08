using System;
using System.Collections.Generic;

namespace Entities.Models.PermitToWork
{
    /// <summary>
    /// Represents the data model for PermitToWork entity.
    /// </summary>
    public class PermitToWorkModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Ptwnumber text value.
        /// </summary>
        public string Ptwnumber { get; set; }

        /// <summary>
        /// Gets or sets the Permitbarcode barcode value.
        /// </summary>
        public string? Permitbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Permittypeid identifier from PermitTypeMaster.
        /// </summary>
        public Int32 Permittypeid { get; set; }

        /// <summary>
        /// Gets or sets the Permittypeid display value from PermitTypeMaster.
        /// </summary>
        public string? Permittypeid_PermitTypeMaster { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Siteid identifier from OperationalSite.
        /// </summary>
        public Int32 Siteid { get; set; }

        /// <summary>
        /// Gets or sets the Siteid display value from OperationalSite.
        /// </summary>
        public string? Siteid_OperationalSite { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid identifier from WorkLocation.
        /// </summary>
        public Int32 Worklocationid { get; set; }

        /// <summary>
        /// Gets or sets the Worklocationid display value from WorkLocation.
        /// </summary>
        public string? Worklocationid_WorkLocation { get; set; }

        /// <summary>
        /// Gets or sets the Contractorid identifier from ContractorFirm.
        /// </summary>
        public Int32? Contractorid { get; set; }

        /// <summary>
        /// Gets or sets the Contractorid display value from ContractorFirm.
        /// </summary>
        public string? Contractorid_ContractorFirm { get; set; }

        /// <summary>
        /// Gets or sets the Applicantempid identifier from Employee.
        /// </summary>
        public Int32 Applicantempid { get; set; }

        /// <summary>
        /// Gets or sets the Applicantempid display value from Employee.
        /// </summary>
        public string? Applicantempid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Scopesummary text value.
        /// </summary>
        public string Scopesummary { get; set; }

        /// <summary>
        /// Gets or sets the Validfrom date/time value.
        /// </summary>
        public DateTime Validfrom { get; set; }

        /// <summary>
        /// Gets or sets the Validto date/time value.
        /// </summary>
        public DateTime Validto { get; set; }

        /// <summary>
        /// Gets or sets the Gastestrequired boolean value.
        /// </summary>
        public bool Gastestrequired { get; set; }

        /// <summary>
        /// Gets or sets the Isolationverified boolean value.
        /// </summary>
        public bool Isolationverified { get; set; }

        /// <summary>
        /// Gets or sets the Precautionsselected values from PermitPrecaution.
        /// </summary>
        public string? Precautionsselected_PermitPrecaution { get; set; }
        /// <summary>
        /// Gets or sets the comma-separated IDs for Precautionsselected from PermitPrecaution.
        /// </summary>
        public string? Precautionsselected_PermitPrecautionIds { get; set; }

        /// <summary>
        /// Gets or sets the Ptwstatus text value.
        /// </summary>
        public string Ptwstatus { get; set; }

        /// <summary>
        /// Gets or sets the Closeoutremarks text value.
        /// </summary>
        public string? Closeoutremarks { get; set; }

        /// <summary>
        /// Gets or sets the IssuerSignature signature as byte array.
        /// </summary>
        public byte[]? IssuerSignature { get; set; }

        private string? _IssuerSignatureBase64;
        /// <summary>
        /// Gets or sets the IssuerSignature signature as Base64 encoded string for display.
        /// </summary>
        public string? IssuerSignatureBase64
        {
            get => !string.IsNullOrEmpty(_IssuerSignatureBase64) ? _IssuerSignatureBase64 : (IssuerSignature != null ? $"data:image/png;base64,{Convert.ToBase64String(IssuerSignature)}" : null);
            set => _IssuerSignatureBase64 = value;
        }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PermitToWork entity with related data and hierarchical information.
    /// </summary>
    public class PermitToWorkReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PermitToWork identifier.
        /// </summary>
        public Int32 PermitToWorkId { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier for hierarchical relationships.
        /// </summary>
       public Int32 ParentIdColumn { get; set; }

        /// <summary>
        /// Gets or sets the list of document names associated with this entity.
        /// </summary>
       public List<string> DocumentName { get; set; } = new();

        /// <summary>
        /// Gets or sets a value indicating whether this is a parent table.
        /// </summary>
       public bool IsParentTable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this entity has child references.
        /// </summary>
       public bool HasChildReferences { get; set; }

        /// <summary>
        /// Gets or sets the list of child table names.
        /// </summary>
       public List<string> ChildTableNames { get; set; } = new();

        /// <summary>
        /// Gets or sets the comma-separated names from .
        /// </summary>
      public string Names { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from PermitToWork.
        /// </summary>
      public string PermitToWorkNames { get; set; }

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their associated name lists.
        /// </summary>
       public Dictionary<string, List<string>> NamesByTable { get; set; } = new();

        /// <summary>
        /// Gets or sets the dictionary mapping table names to their additional item counts.
        /// </summary>
       public Dictionary<string, int> MoreCountByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the list of parent field names
        /// </summary>
       public Dictionary<string, List<string>> ParentFieldByTable { get; set; } = new();
        /// <summary>
        /// Gets or sets the dictionary that maps each related table name to the display column name
        /// </summary>
       public Dictionary<string, string> DisplayColumnByTable { get; set; }
    }
}
