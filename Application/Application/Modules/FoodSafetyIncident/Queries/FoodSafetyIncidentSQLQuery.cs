namespace Application.Modules.FoodSafetyIncident.Queries
{
    public static class FoodSafetyIncidentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FoodSafetyIncident 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FoodSafetyIncident";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FoodSafetyIncident]
                      (
                          CreatedBy,
                         CreatedDate,
                         FscNumber,
                         ReportDate,
                         PlantId,
                         SiteId,
                         PatientName,
                         PatientCategory,
                         RoomNumber,
                         SymptomsSummary,
                         AllergiesNotes,
                         MedicDiagnosis,
                         FscStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FscNumber,
                         @ReportDate,
                         @PlantId,
                         @SiteId,
                         @PatientName,
                         @PatientCategory,
                         @RoomNumber,
                         @SymptomsSummary,
                         @AllergiesNotes,
                         @MedicDiagnosis,
                         @FscStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FoodSafetyIncident 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FscNumber = @FscNumber,
                  ReportDate = @ReportDate,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  PatientName = @PatientName,
                  PatientCategory = @PatientCategory,
                  RoomNumber = @RoomNumber,
                  SymptomsSummary = @SymptomsSummary,
                  AllergiesNotes = @AllergiesNotes,
                  MedicDiagnosis = @MedicDiagnosis,
                  FscStatus = @FscStatus 
               WHERE ID = @ID";

        #endregion

        #region FoodSafetyIncidentForm POST & PUT
        public static string CreateFoodSafetyIncidentForm => 
                    @"INSERT INTO [app].[FoodSafetyIncident]
                      (
                          FscNumber,
                        ReportDate,
                        PlantId,
                        SiteId,
                        PatientName,
                        PatientCategory,
                        RoomNumber,
                        SymptomsSummary,
                        AllergiesNotes,
                        MedicDiagnosis,
                        FscStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FscNumber,
                        @ReportDate,
                        @PlantId,
                        @SiteId,
                        @PatientName,
                        @PatientCategory,
                        @RoomNumber,
                        @SymptomsSummary,
                        @AllergiesNotes,
                        @MedicDiagnosis,
                        @FscStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFoodSafetyIncidentForm => 
                      @"UPDATE [app].FoodSafetyIncident 
                        SET 
                           FscNumber = @FscNumber,
                           ReportDate = @ReportDate,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           PatientName = @PatientName,
                           PatientCategory = @PatientCategory,
                           RoomNumber = @RoomNumber,
                           SymptomsSummary = @SymptomsSummary,
                           AllergiesNotes = @AllergiesNotes,
                           MedicDiagnosis = @MedicDiagnosis,
                           FscStatus = @FscStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FoodSafetyIncident]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FoodSafetyIncident.*,
                         FoodSafetyIncident.FscNumber,
                         FoodSafetyIncident.ReportDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         FoodSafetyIncident.PatientName,
                         FoodSafetyIncident.PatientCategory,
                         FoodSafetyIncident.RoomNumber
                    FROM [app].[FoodSafetyIncident] FoodSafetyIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON FoodSafetyIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON FoodSafetyIncident.SiteId = OperationalSite_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FoodSafetyIncident.ID)
                     FROM [app].[FoodSafetyIncident] FoodSafetyIncident
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON FoodSafetyIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON FoodSafetyIncident.SiteId = OperationalSite_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1030
        public static string BaseQuery_FoodSafetyIncidentListProfile => 
                  @"SELECT
                         DISTINCT FoodSafetyIncident.ID,
                         FoodSafetyIncident.FscNumber,
                         FoodSafetyIncident.ReportDate,
                         FoodSafetyIncident.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         FoodSafetyIncident.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         FoodSafetyIncident.PatientName,
                         FoodSafetyIncident.PatientCategory,
                         FoodSafetyIncident.RoomNumber
                    FROM [app].[FoodSafetyIncident] FoodSafetyIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON FoodSafetyIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON FoodSafetyIncident.SiteId = OperationalSite_alias2.ID
                    ";
        public static string CountQuery_FoodSafetyIncidentListProfile => 
                  @"SELECT COUNT(DISTINCT FoodSafetyIncident.ID)
                    FROM [app].[FoodSafetyIncident] FoodSafetyIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON FoodSafetyIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON FoodSafetyIncident.SiteId = OperationalSite_alias2.ID
                    ";
        #endregion

    }
}
