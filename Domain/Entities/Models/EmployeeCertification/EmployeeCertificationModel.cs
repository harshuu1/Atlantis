using System;
using System.Collections.Generic;

namespace Entities.Models.EmployeeCertification
{
    /// <summary>
    /// Represents the data model for EmployeeCertification entity.
    /// </summary>
    public class EmployeeCertificationModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Certnumber text value.
        /// </summary>
        public string Certnumber { get; set; }

        /// <summary>
        /// Gets or sets the Certbarcode barcode value.
        /// </summary>
        public string? Certbarcode { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid identifier from Employee.
        /// </summary>
        public Int32 Employeeid { get; set; }

        /// <summary>
        /// Gets or sets the Employeeid display value from Employee.
        /// </summary>
        public string? Employeeid_Employee { get; set; }

        /// <summary>
        /// Gets or sets the Courseid identifier from TrainingCourse.
        /// </summary>
        public Int32 Courseid { get; set; }

        /// <summary>
        /// Gets or sets the Courseid display value from TrainingCourse.
        /// </summary>
        public string? Courseid_TrainingCourse { get; set; }

        /// <summary>
        /// Gets or sets the Plantid identifier from BusinessUnit.
        /// </summary>
        public Int32 Plantid { get; set; }

        /// <summary>
        /// Gets or sets the Plantid display value from BusinessUnit.
        /// </summary>
        public string? Plantid_BusinessUnit { get; set; }

        /// <summary>
        /// Gets or sets the Issuingbody text value.
        /// </summary>
        public string Issuingbody { get; set; }

        /// <summary>
        /// Gets or sets the Issuedate date/time value.
        /// </summary>
        public DateOnly Issuedate { get; set; }

        /// <summary>
        /// Gets or sets the Expirydate date/time value.
        /// </summary>
        public DateOnly Expirydate { get; set; }

        /// <summary>
        /// Gets or sets the Certstatus text value.
        /// </summary>
        public string Certstatus { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for EmployeeCertification entity with related data and hierarchical information.
    /// </summary>
    public class EmployeeCertificationReferenceResponse
    {

        /// <summary>
        /// Gets or sets the EmployeeCertification identifier.
        /// </summary>
        public Int32 EmployeeCertificationId { get; set; }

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
        /// Gets or sets the comma-separated names from EmployeeCertification.
        /// </summary>
      public string EmployeeCertificationNames { get; set; }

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
