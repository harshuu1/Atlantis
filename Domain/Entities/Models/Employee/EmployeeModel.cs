using System;
using System.Collections.Generic;

namespace Entities.Models.Employee
{
    /// <summary>
    /// Represents the data model for Employee entity.
    /// </summary>
    public class EmployeeModel:CommonFields
    {
        /// <summary>The primary key for the entity.</summary>
        public Int32 ID { get; set; }

        /// <summary>
        /// Gets or sets the Employeecode text value.
        /// </summary>
        public string Employeecode { get; set; }

        /// <summary>
        /// Gets or sets the Firstname text value.
        /// </summary>
        public string Firstname { get; set; }

        /// <summary>
        /// Gets or sets the Lastname text value.
        /// </summary>
        public string Lastname { get; set; }

        /// <summary>
        /// Gets or sets the Dateofbirth date/time value.
        /// </summary>
        public DateOnly Dateofbirth { get; set; }

        /// <summary>
        /// Gets or sets the Gender text value.
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid identifier from Department.
        /// </summary>
        public Int32 Departmentid { get; set; }

        /// <summary>
        /// Gets or sets the Departmentid display value from Department.
        /// </summary>
        public string? Departmentid_Department { get; set; }

        /// <summary>
        /// Gets or sets the Designationid identifier from Designation.
        /// </summary>
        public Int32 Designationid { get; set; }

        /// <summary>
        /// Gets or sets the Designationid display value from Designation.
        /// </summary>
        public string? Designationid_Designation { get; set; }

        /// <summary>
        /// Gets or sets the Dateofjoining date/time value.
        /// </summary>
        public DateOnly Dateofjoining { get; set; }

        /// <summary>
        /// Gets or sets the Employmenttype text value.
        /// </summary>
        public string Employmenttype { get; set; }

        /// <summary>
        /// Gets or sets the Employmentstatus text value.
        /// </summary>
        public string Employmentstatus { get; set; }

        /// <summary>
        /// Gets or sets the Workemail text value.
        /// </summary>
        public string Workemail { get; set; }

        /// <summary>
        /// Gets or sets the Phonenumber text value.
        /// </summary>
        public string Phonenumber { get; set; }

        /// <summary>
        /// Gets or sets the Address text value.
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Gets or sets the City text value.
        /// </summary>
        public string? City { get; set; }

        /// <summary>
        /// Gets or sets the Basicsalary money value.
        /// </summary>
        public decimal Basicsalary { get; set; }

        /// <summary>
        /// Gets or sets the Bankaccountnumber text value.
        /// </summary>
        public string? Bankaccountnumber { get; set; }

        /// <summary>
        /// Gets or sets the Bankname text value.
        /// </summary>
        public string? Bankname { get; set; }

        /// <summary>
        /// Gets or sets the Taxid text value.
        /// </summary>
        public string? Taxid { get; set; }

        /// <summary>
        /// Gets or sets the form identifier.
        /// </summary>
        public int FormId { get; set; }
    }

    /// <summary>
    /// Represents the reference response model for Employee entity with related data and hierarchical information.
    /// </summary>
    public class EmployeeReferenceResponse
    {

        /// <summary>
        /// Gets or sets the Employee identifier.
        /// </summary>
        public Int32 EmployeeId { get; set; }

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
        /// Gets or sets the comma-separated names from Employee.
        /// </summary>
      public string EmployeeNames { get; set; }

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
