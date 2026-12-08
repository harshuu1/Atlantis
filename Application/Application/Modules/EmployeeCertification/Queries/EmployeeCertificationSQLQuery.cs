namespace Application.Modules.EmployeeCertification.Queries
{
    public static class EmployeeCertificationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].EmployeeCertification 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].EmployeeCertification";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[EmployeeCertification]
                      (
                          CreatedBy,
                         CreatedDate,
                         CertNumber,
                         CertBarcode,
                         EmployeeId,
                         CourseId,
                         PlantId,
                         IssuingBody,
                         IssueDate,
                         ExpiryDate,
                         CertStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CertNumber,
                         @CertBarcode,
                         @EmployeeId,
                         @CourseId,
                         @PlantId,
                         @IssuingBody,
                         @IssueDate,
                         @ExpiryDate,
                         @CertStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].EmployeeCertification 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CertNumber = @CertNumber,
                  CertBarcode = @CertBarcode,
                  EmployeeId = @EmployeeId,
                  CourseId = @CourseId,
                  PlantId = @PlantId,
                  IssuingBody = @IssuingBody,
                  IssueDate = @IssueDate,
                  ExpiryDate = @ExpiryDate,
                  CertStatus = @CertStatus 
               WHERE ID = @ID";

        #endregion

        #region EmployeeCertificationForm POST & PUT
        public static string CreateEmployeeCertificationForm => 
                    @"INSERT INTO [app].[EmployeeCertification]
                      (
                          CertNumber,
                        CertBarcode,
                        EmployeeId,
                        CourseId,
                        PlantId,
                        IssuingBody,
                        IssueDate,
                        ExpiryDate,
                        CertStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CertNumber,
                        @CertBarcode,
                        @EmployeeId,
                        @CourseId,
                        @PlantId,
                        @IssuingBody,
                        @IssueDate,
                        @ExpiryDate,
                        @CertStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateEmployeeCertificationForm => 
                      @"UPDATE [app].EmployeeCertification 
                        SET 
                           CertNumber = @CertNumber,
                           CertBarcode = @CertBarcode,
                           EmployeeId = @EmployeeId,
                           CourseId = @CourseId,
                           PlantId = @PlantId,
                           IssuingBody = @IssuingBody,
                           IssueDate = @IssueDate,
                           ExpiryDate = @ExpiryDate,
                           CertStatus = @CertStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[EmployeeCertification]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT EmployeeCertification.*,
                         EmployeeCertification.CertNumber,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         TrainingCourse_alias2.CourseTitle AS CourseId_TrainingCourse,
                         BusinessUnit_alias3.BuName AS PlantId_BusinessUnit,
                         EmployeeCertification.IssuingBody,
                         EmployeeCertification.IssueDate,
                         EmployeeCertification.ExpiryDate
                    FROM [app].[EmployeeCertification] EmployeeCertification
                    LEFT JOIN [app].[Employee] Employee_alias1 
                        ON EmployeeCertification.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias2 
                        ON EmployeeCertification.CourseId = TrainingCourse_alias2.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias3 
                        ON EmployeeCertification.PlantId = BusinessUnit_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT EmployeeCertification.ID)
                     FROM [app].[EmployeeCertification] EmployeeCertification
                     LEFT JOIN [app].[Employee] Employee_alias1 
                        ON EmployeeCertification.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias2 
                        ON EmployeeCertification.CourseId = TrainingCourse_alias2.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias3 
                        ON EmployeeCertification.PlantId = BusinessUnit_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1034
        public static string BaseQuery_EmployeeCertificationListProfile => 
                  @"SELECT
                         DISTINCT EmployeeCertification.ID,
                         EmployeeCertification.CertNumber,
                         EmployeeCertification.EmployeeId,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         EmployeeCertification.CourseId,
                         TrainingCourse_alias2.CourseTitle AS CourseId_TrainingCourse,
                         EmployeeCertification.PlantId,
                         BusinessUnit_alias3.BuName AS PlantId_BusinessUnit,
                         EmployeeCertification.IssuingBody,
                         EmployeeCertification.IssueDate,
                         EmployeeCertification.ExpiryDate
                    FROM [app].[EmployeeCertification] EmployeeCertification
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON EmployeeCertification.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias2 
                            ON EmployeeCertification.CourseId = TrainingCourse_alias2.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias3 
                            ON EmployeeCertification.PlantId = BusinessUnit_alias3.ID
                    ";
        public static string CountQuery_EmployeeCertificationListProfile => 
                  @"SELECT COUNT(DISTINCT EmployeeCertification.ID)
                    FROM [app].[EmployeeCertification] EmployeeCertification
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON EmployeeCertification.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias2 
                            ON EmployeeCertification.CourseId = TrainingCourse_alias2.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias3 
                            ON EmployeeCertification.PlantId = BusinessUnit_alias3.ID
                    ";
        #endregion

    }
}
