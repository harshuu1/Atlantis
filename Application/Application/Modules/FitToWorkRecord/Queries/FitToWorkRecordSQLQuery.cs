namespace Application.Modules.FitToWorkRecord.Queries
{
    public static class FitToWorkRecordSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FitToWorkRecord 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FitToWorkRecord";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FitToWorkRecord]
                      (
                          CreatedBy,
                         CreatedDate,
                         FtwCode,
                         EmployeeId,
                         PlantId,
                         ScreeningDate,
                         ValidUntilDate,
                         MedicalClearance,
                         TempCheckCelsius,
                         DoctorNotes,
                         IsCleared
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FtwCode,
                         @EmployeeId,
                         @PlantId,
                         @ScreeningDate,
                         @ValidUntilDate,
                         @MedicalClearance,
                         @TempCheckCelsius,
                         @DoctorNotes,
                         @IsCleared
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FitToWorkRecord 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FtwCode = @FtwCode,
                  EmployeeId = @EmployeeId,
                  PlantId = @PlantId,
                  ScreeningDate = @ScreeningDate,
                  ValidUntilDate = @ValidUntilDate,
                  MedicalClearance = @MedicalClearance,
                  TempCheckCelsius = @TempCheckCelsius,
                  DoctorNotes = @DoctorNotes,
                  IsCleared = @IsCleared 
               WHERE ID = @ID";

        #endregion

        #region FitToWorkRecordForm POST & PUT
        public static string CreateFitToWorkRecordForm => 
                    @"INSERT INTO [app].[FitToWorkRecord]
                      (
                          FtwCode,
                        EmployeeId,
                        PlantId,
                        ScreeningDate,
                        ValidUntilDate,
                        MedicalClearance,
                        TempCheckCelsius,
                        DoctorNotes,
                        IsCleared,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FtwCode,
                        @EmployeeId,
                        @PlantId,
                        @ScreeningDate,
                        @ValidUntilDate,
                        @MedicalClearance,
                        @TempCheckCelsius,
                        @DoctorNotes,
                        @IsCleared,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFitToWorkRecordForm => 
                      @"UPDATE [app].FitToWorkRecord 
                        SET 
                           FtwCode = @FtwCode,
                           EmployeeId = @EmployeeId,
                           PlantId = @PlantId,
                           ScreeningDate = @ScreeningDate,
                           ValidUntilDate = @ValidUntilDate,
                           MedicalClearance = @MedicalClearance,
                           TempCheckCelsius = @TempCheckCelsius,
                           DoctorNotes = @DoctorNotes,
                           IsCleared = @IsCleared,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FitToWorkRecord]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FitToWorkRecord.*,
                         FitToWorkRecord.FtwCode,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         FitToWorkRecord.ScreeningDate,
                         FitToWorkRecord.ValidUntilDate,
                         FitToWorkRecord.MedicalClearance,
                         FitToWorkRecord.TempCheckCelsius
                    FROM [app].[FitToWorkRecord] FitToWorkRecord
                    LEFT JOIN [app].[Employee] Employee_alias1 
                        ON FitToWorkRecord.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON FitToWorkRecord.PlantId = BusinessUnit_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FitToWorkRecord.ID)
                     FROM [app].[FitToWorkRecord] FitToWorkRecord
                     LEFT JOIN [app].[Employee] Employee_alias1 
                        ON FitToWorkRecord.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON FitToWorkRecord.PlantId = BusinessUnit_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1038
        public static string BaseQuery_FitToWorkRecordListProfile => 
                  @"SELECT
                         DISTINCT FitToWorkRecord.ID,
                         FitToWorkRecord.FtwCode,
                         FitToWorkRecord.EmployeeId,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         FitToWorkRecord.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         FitToWorkRecord.ScreeningDate,
                         FitToWorkRecord.ValidUntilDate,
                         FitToWorkRecord.MedicalClearance,
                         FitToWorkRecord.TempCheckCelsius
                    FROM [app].[FitToWorkRecord] FitToWorkRecord
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON FitToWorkRecord.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON FitToWorkRecord.PlantId = BusinessUnit_alias2.ID
                    ";
        public static string CountQuery_FitToWorkRecordListProfile => 
                  @"SELECT COUNT(DISTINCT FitToWorkRecord.ID)
                    FROM [app].[FitToWorkRecord] FitToWorkRecord
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON FitToWorkRecord.EmployeeId = Employee_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON FitToWorkRecord.PlantId = BusinessUnit_alias2.ID
                    ";
        #endregion

    }
}
