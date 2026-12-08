namespace Application.Modules.MedicalClinicLog.Queries
{
    public static class MedicalClinicLogSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].MedicalClinicLog 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].MedicalClinicLog";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[MedicalClinicLog]
                      (
                          CreatedBy,
                         CreatedDate,
                         LogNumber,
                         VisitDate,
                         PlantId,
                         PatientEmpId,
                         RelatedIncidentId,
                         VisitCategory,
                         DiagnosisNotes,
                         TreatmentGiven,
                         DaysLost,
                         FitForDuty
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @LogNumber,
                         @VisitDate,
                         @PlantId,
                         @PatientEmpId,
                         @RelatedIncidentId,
                         @VisitCategory,
                         @DiagnosisNotes,
                         @TreatmentGiven,
                         @DaysLost,
                         @FitForDuty
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].MedicalClinicLog 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  LogNumber = @LogNumber,
                  VisitDate = @VisitDate,
                  PlantId = @PlantId,
                  PatientEmpId = @PatientEmpId,
                  RelatedIncidentId = @RelatedIncidentId,
                  VisitCategory = @VisitCategory,
                  DiagnosisNotes = @DiagnosisNotes,
                  TreatmentGiven = @TreatmentGiven,
                  DaysLost = @DaysLost,
                  FitForDuty = @FitForDuty 
               WHERE ID = @ID";

        #endregion

        #region MedicalClinicLogForm POST & PUT
        public static string CreateMedicalClinicLogForm => 
                    @"INSERT INTO [app].[MedicalClinicLog]
                      (
                          LogNumber,
                        VisitDate,
                        PlantId,
                        PatientEmpId,
                        RelatedIncidentId,
                        VisitCategory,
                        DiagnosisNotes,
                        TreatmentGiven,
                        DaysLost,
                        FitForDuty,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @LogNumber,
                        @VisitDate,
                        @PlantId,
                        @PatientEmpId,
                        @RelatedIncidentId,
                        @VisitCategory,
                        @DiagnosisNotes,
                        @TreatmentGiven,
                        @DaysLost,
                        @FitForDuty,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateMedicalClinicLogForm => 
                      @"UPDATE [app].MedicalClinicLog 
                        SET 
                           LogNumber = @LogNumber,
                           VisitDate = @VisitDate,
                           PlantId = @PlantId,
                           PatientEmpId = @PatientEmpId,
                           RelatedIncidentId = @RelatedIncidentId,
                           VisitCategory = @VisitCategory,
                           DiagnosisNotes = @DiagnosisNotes,
                           TreatmentGiven = @TreatmentGiven,
                           DaysLost = @DaysLost,
                           FitForDuty = @FitForDuty,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[MedicalClinicLog]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT MedicalClinicLog.*,
                         MedicalClinicLog.LogNumber,
                         MedicalClinicLog.VisitDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         Employee_alias2.FirstName AS PatientEmpId_Employee,
                         HseIncident_alias3.EventNumber AS RelatedIncidentId_HseIncident,
                         MedicalClinicLog.VisitCategory,
                         MedicalClinicLog.DiagnosisNotes
                    FROM [app].[MedicalClinicLog] MedicalClinicLog
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON MedicalClinicLog.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON MedicalClinicLog.PatientEmpId = Employee_alias2.ID
LEFT JOIN [app].[HseIncident] HseIncident_alias3 
                        ON MedicalClinicLog.RelatedIncidentId = HseIncident_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT MedicalClinicLog.ID)
                     FROM [app].[MedicalClinicLog] MedicalClinicLog
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON MedicalClinicLog.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON MedicalClinicLog.PatientEmpId = Employee_alias2.ID
LEFT JOIN [app].[HseIncident] HseIncident_alias3 
                        ON MedicalClinicLog.RelatedIncidentId = HseIncident_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1020
        public static string BaseQuery_MedicalClinicLogListProfile => 
                  @"SELECT
                         DISTINCT MedicalClinicLog.ID,
                         MedicalClinicLog.LogNumber,
                         MedicalClinicLog.VisitDate,
                         MedicalClinicLog.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         MedicalClinicLog.PatientEmpId,
                         Employee_alias2.FirstName AS PatientEmpId_Employee,
                         MedicalClinicLog.RelatedIncidentId,
                         HseIncident_alias3.EventNumber AS RelatedIncidentId_HseIncident,
                         MedicalClinicLog.VisitCategory,
                         MedicalClinicLog.DiagnosisNotes
                    FROM [app].[MedicalClinicLog] MedicalClinicLog
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON MedicalClinicLog.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON MedicalClinicLog.PatientEmpId = Employee_alias2.ID
LEFT JOIN [app].[HseIncident] HseIncident_alias3 
                            ON MedicalClinicLog.RelatedIncidentId = HseIncident_alias3.ID
                    ";
        public static string CountQuery_MedicalClinicLogListProfile => 
                  @"SELECT COUNT(DISTINCT MedicalClinicLog.ID)
                    FROM [app].[MedicalClinicLog] MedicalClinicLog
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON MedicalClinicLog.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON MedicalClinicLog.PatientEmpId = Employee_alias2.ID
LEFT JOIN [app].[HseIncident] HseIncident_alias3 
                            ON MedicalClinicLog.RelatedIncidentId = HseIncident_alias3.ID
                    ";
        #endregion

    }
}
