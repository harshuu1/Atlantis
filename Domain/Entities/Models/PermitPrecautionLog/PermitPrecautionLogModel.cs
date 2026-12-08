using System;
using System.Collections.Generic;

namespace Entities.Models.PermitPrecautionLog
{
    /// <summary>
    /// Represents the data model for PermitPrecautionLog entity.
    /// </summary>
    public class PermitPrecautionLogModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Precautionid identifier from PermitPrecaution.
        /// </summary>
        public Int32 Precautionid { get; set; }

        /// <summary>
        /// Gets or sets the Precautionid display value from PermitPrecaution.
        /// </summary>
        public string? Precautionid_PermitPrecaution { get; set; }

        /// <summary>
        /// Gets or sets the Ischecked boolean value.
        /// </summary>
        public bool Ischecked { get; set; }

        /// <summary>
        /// Gets or sets the Verifiernotes text value.
        /// </summary>
        public string Verifiernotes { get; set; }

        /// <summary>
        /// Gets or sets the foreign key reference to PermitToWork.
        /// </summary>
        public Int32 PermitToWorkId { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for PermitPrecautionLog entity with related data and hierarchical information.
    /// </summary>
    public class PermitPrecautionLogReferenceResponse
    {

        /// <summary>
        /// Gets or sets the PermitPrecautionLog identifier.
        /// </summary>
        public Int32 PermitPrecautionLogId { get; set; }

      /// <summary>
    /// Gets or sets the name from PermitPrecaution.
     /// </summary>
    public string PermitPrecautionName { get; set; }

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
        /// Gets or sets the comma-separated names from PermitPrecaution.
        /// </summary>
      public string PermitPrecautionNames { get; set; }

        /// <summary>
        /// Gets or sets the comma-separated names from PermitPrecautionLog.
        /// </summary>
      public string PermitPrecautionLogNames { get; set; }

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
