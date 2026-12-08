namespace Application.Modules.HseSafetyAlert.Queries
{
    public static class HseSafetyAlertSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       HseSafetyAlert.*, 
                       STRING_AGG(CAST(ms_TargetBusinessUnits.ID AS VARCHAR), ',') AS TargetBusinessUnits_BusinessUnitIds
                   FROM [app].HseSafetyAlert
                   
                   LEFT JOIN [app].HseSafetyAlert_TargetBusinessUnits msm_TargetBusinessUnits 
                        ON msm_TargetBusinessUnits.HseSafetyAlertID = HseSafetyAlert.ID

                   LEFT JOIN [app].BusinessUnit ms_TargetBusinessUnits
                        ON ms_TargetBusinessUnits.ID = msm_TargetBusinessUnits.BusinessUnitID
                   WHERE HseSafetyAlert.ID = @ID
                   GROUP BY HseSafetyAlert.ID, HseSafetyAlert.CreatedBy, HseSafetyAlert.ModifiedBy, HseSafetyAlert.CreatedDate, HseSafetyAlert.ModifiedDate, HseSafetyAlert.AlertCode, HseSafetyAlert.AlertDate, HseSafetyAlert.PlantId, HseSafetyAlert.AlertTitle, HseSafetyAlert.LessonsLearned, HseSafetyAlert.RecommendedControls, HseSafetyAlert.IsPublished, HseSafetyAlert.AlertCode, HseSafetyAlert.AlertDate, HseSafetyAlert.PlantId, HseSafetyAlert.AlertTitle, HseSafetyAlert.LessonsLearned, HseSafetyAlert.RecommendedControls, HseSafetyAlert.IsPublished";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HseSafetyAlert";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HseSafetyAlert]
                      (
                          CreatedBy,
                         CreatedDate,
                         AlertCode,
                         AlertDate,
                         PlantId,
                         AlertTitle,
                         LessonsLearned,
                         RecommendedControls,
                         IsPublished
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AlertCode,
                         @AlertDate,
                         @PlantId,
                         @AlertTitle,
                         @LessonsLearned,
                         @RecommendedControls,
                         @IsPublished
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HseSafetyAlert 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AlertCode = @AlertCode,
                  AlertDate = @AlertDate,
                  PlantId = @PlantId,
                  AlertTitle = @AlertTitle,
                  LessonsLearned = @LessonsLearned,
                  RecommendedControls = @RecommendedControls,
                  IsPublished = @IsPublished 
               WHERE ID = @ID";

        #endregion

        #region HseSafetyAlertForm POST & PUT
        public static string CreateHseSafetyAlertForm => 
                    @"INSERT INTO [app].[HseSafetyAlert]
                      (
                          AlertCode,
                        AlertDate,
                        PlantId,
                        AlertTitle,
                        LessonsLearned,
                        RecommendedControls,
                        IsPublished,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AlertCode,
                        @AlertDate,
                        @PlantId,
                        @AlertTitle,
                        @LessonsLearned,
                        @RecommendedControls,
                        @IsPublished,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHseSafetyAlertForm => 
                      @"UPDATE [app].HseSafetyAlert 
                        SET 
                           AlertCode = @AlertCode,
                           AlertDate = @AlertDate,
                           PlantId = @PlantId,
                           AlertTitle = @AlertTitle,
                           LessonsLearned = @LessonsLearned,
                           RecommendedControls = @RecommendedControls,
                           IsPublished = @IsPublished,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HseSafetyAlert]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries HseSafetyAlert_TargetBusinessUnits
        public static string InsertHseSafetyAlert_TargetBusinessUnitsMappings => "INSERT INTO [app].[HseSafetyAlert_TargetBusinessUnits] (HseSafetyAlertID, [BusinessUnitID]) VALUES (@HseSafetyAlertID, @BusinessUnitID)";
        public static string DeleteHseSafetyAlert_TargetBusinessUnitsMappingsByHseSafetyAlertId => "DELETE FROM [app].[HseSafetyAlert_TargetBusinessUnits] WHERE HseSafetyAlertID = @HseSafetyAlertID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HseSafetyAlert.*,
                         HseSafetyAlert.AlertCode,
                         HseSafetyAlert.AlertDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         HseSafetyAlert.AlertTitle,
                         HseSafetyAlert.RecommendedControls,
                         HseSafetyAlert.IsPublished
                    FROM [app].[HseSafetyAlert] HseSafetyAlert
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON HseSafetyAlert.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HseSafetyAlert.ID)
                     FROM [app].[HseSafetyAlert] HseSafetyAlert
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON HseSafetyAlert.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1021
        public static string BaseQuery_HseSafetyAlertListProfile => 
                  @"SELECT
                         DISTINCT HseSafetyAlert.ID,
                         HseSafetyAlert.AlertCode,
                         HseSafetyAlert.AlertDate,
                         HseSafetyAlert.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         HseSafetyAlert.AlertTitle,
                         HseSafetyAlert.RecommendedControls,
                         HseSafetyAlert.IsPublished
                    FROM [app].[HseSafetyAlert] HseSafetyAlert
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON HseSafetyAlert.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_HseSafetyAlertListProfile => 
                  @"SELECT COUNT(DISTINCT HseSafetyAlert.ID)
                    FROM [app].[HseSafetyAlert] HseSafetyAlert
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON HseSafetyAlert.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
