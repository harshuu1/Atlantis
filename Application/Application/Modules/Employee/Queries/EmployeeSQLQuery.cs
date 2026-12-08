namespace Application.Modules.Employee.Queries
{
    public static class EmployeeSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Employee 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Employee";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Employee]
                      (
                          CreatedBy,
                         CreatedDate,
                         EmployeeCode,
                         FirstName,
                         LastName,
                         DateOfBirth,
                         Gender,
                         DepartmentId,
                         DesignationId,
                         DateOfJoining,
                         EmploymentType,
                         EmploymentStatus,
                         WorkEmail,
                         PhoneNumber,
                         Address,
                         City,
                         BasicSalary,
                         BankAccountNumber,
                         BankName,
                         TaxId
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EmployeeCode,
                         @FirstName,
                         @LastName,
                         @DateOfBirth,
                         @Gender,
                         @DepartmentId,
                         @DesignationId,
                         @DateOfJoining,
                         @EmploymentType,
                         @EmploymentStatus,
                         @WorkEmail,
                         @PhoneNumber,
                         @Address,
                         @City,
                         @BasicSalary,
                         @BankAccountNumber,
                         @BankName,
                         @TaxId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Employee 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EmployeeCode = @EmployeeCode,
                  FirstName = @FirstName,
                  LastName = @LastName,
                  DateOfBirth = @DateOfBirth,
                  Gender = @Gender,
                  DepartmentId = @DepartmentId,
                  DesignationId = @DesignationId,
                  DateOfJoining = @DateOfJoining,
                  EmploymentType = @EmploymentType,
                  EmploymentStatus = @EmploymentStatus,
                  WorkEmail = @WorkEmail,
                  PhoneNumber = @PhoneNumber,
                  Address = @Address,
                  City = @City,
                  BasicSalary = @BasicSalary,
                  BankAccountNumber = @BankAccountNumber,
                  BankName = @BankName,
                  TaxId = @TaxId 
               WHERE ID = @ID";

        #endregion

        #region EmployeeMasterForm POST & PUT
        public static string CreateEmployeeMasterForm => 
                    @"INSERT INTO [app].[Employee]
                      (
                          EmployeeCode,
                        FirstName,
                        LastName,
                        DateOfBirth,
                        Gender,
                        DepartmentId,
                        DesignationId,
                        DateOfJoining,
                        EmploymentType,
                        EmploymentStatus,
                        WorkEmail,
                        PhoneNumber,
                        Address,
                        City,
                        BasicSalary,
                        BankAccountNumber,
                        BankName,
                        TaxId,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EmployeeCode,
                        @FirstName,
                        @LastName,
                        @DateOfBirth,
                        @Gender,
                        @DepartmentId,
                        @DesignationId,
                        @DateOfJoining,
                        @EmploymentType,
                        @EmploymentStatus,
                        @WorkEmail,
                        @PhoneNumber,
                        @Address,
                        @City,
                        @BasicSalary,
                        @BankAccountNumber,
                        @BankName,
                        @TaxId,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateEmployeeMasterForm => 
                      @"UPDATE [app].Employee 
                        SET 
                           EmployeeCode = @EmployeeCode,
                           FirstName = @FirstName,
                           LastName = @LastName,
                           DateOfBirth = @DateOfBirth,
                           Gender = @Gender,
                           DepartmentId = @DepartmentId,
                           DesignationId = @DesignationId,
                           DateOfJoining = @DateOfJoining,
                           EmploymentType = @EmploymentType,
                           EmploymentStatus = @EmploymentStatus,
                           WorkEmail = @WorkEmail,
                           PhoneNumber = @PhoneNumber,
                           Address = @Address,
                           City = @City,
                           BasicSalary = @BasicSalary,
                           BankAccountNumber = @BankAccountNumber,
                           BankName = @BankName,
                           TaxId = @TaxId,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Employee]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Employee.*,
                         Employee.EmployeeCode,
                         Employee.FirstName,
                         Employee.LastName,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         Designation_alias2.DesignationTitle AS DesignationId_Designation,
                         Employee.DateOfJoining,
                         Employee.WorkEmail,
                         Employee.BasicSalary,
                         Employee.EmploymentStatus
                    FROM [app].[Employee] Employee
                    LEFT JOIN [app].[Department] Department_alias1 
                        ON Employee.DepartmentId = Department_alias1.ID
LEFT JOIN [app].[Designation] Designation_alias2 
                        ON Employee.DesignationId = Designation_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Employee.ID)
                     FROM [app].[Employee] Employee
                     LEFT JOIN [app].[Department] Department_alias1 
                        ON Employee.DepartmentId = Department_alias1.ID
LEFT JOIN [app].[Designation] Designation_alias2 
                        ON Employee.DesignationId = Designation_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 3
        public static string BaseQuery_EmployeeListProfile => 
                  @"SELECT
                         DISTINCT Employee.ID,
                         Employee.EmployeeCode,
                         Employee.FirstName,
                         Employee.LastName,
                         Employee.DepartmentId,
                         Department_alias1.DepartmentName AS DepartmentId_Department,
                         Employee.DesignationId,
                         Designation_alias2.DesignationTitle AS DesignationId_Designation,
                         Employee.DateOfJoining,
                         Employee.WorkEmail,
                         Employee.BasicSalary,
                         Employee.EmploymentStatus
                    FROM [app].[Employee] Employee
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON Employee.DepartmentId = Department_alias1.ID
LEFT JOIN [app].[Designation] Designation_alias2 
                            ON Employee.DesignationId = Designation_alias2.ID
                    ";
        public static string CountQuery_EmployeeListProfile => 
                  @"SELECT COUNT(DISTINCT Employee.ID)
                    FROM [app].[Employee] Employee
                    LEFT JOIN [app].[Department] Department_alias1 
                            ON Employee.DepartmentId = Department_alias1.ID
LEFT JOIN [app].[Designation] Designation_alias2 
                            ON Employee.DesignationId = Designation_alias2.ID
                    ";
        #endregion

    }
}
