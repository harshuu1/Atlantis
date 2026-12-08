namespace Application.Modules.ChangeManagement.Queries
{
    public static class ChangeManagementSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       ChangeManagement.*, 
                       STRING_AGG(CAST(ms_AffectedAreas.ID AS VARCHAR), ',') AS AffectedAreas_WorkLocationIds
                   FROM [app].ChangeManagement
                   
                   LEFT JOIN [app].ChangeManagement_AffectedAreas msm_AffectedAreas 
                        ON msm_AffectedAreas.ChangeManagementID = ChangeManagement.ID

                   LEFT JOIN [app].WorkLocation ms_AffectedAreas
                        ON ms_AffectedAreas.ID = msm_AffectedAreas.WorkLocationID
                   WHERE ChangeManagement.ID = @ID
                   GROUP BY ChangeManagement.ID, ChangeManagement.CreatedBy, ChangeManagement.ModifiedBy, ChangeManagement.CreatedDate, ChangeManagement.ModifiedDate, ChangeManagement.MocNumber, ChangeManagement.MocVariant, ChangeManagement.RequestDate, ChangeManagement.PlantId, ChangeManagement.CoordinatorEmpId, ChangeManagement.ChangeTitle, ChangeManagement.ReasonForChange, ChangeManagement.ImpactReview, ChangeManagement.IsReplacement, ChangeManagement.RiskMatrixId, ChangeManagement.AuthorizerEmpId, ChangeManagement.MocStatus, ChangeManagement.AuthorizerSignOff, ChangeManagement.MocNumber, ChangeManagement.MocVariant, ChangeManagement.RequestDate, ChangeManagement.PlantId, ChangeManagement.CoordinatorEmpId, ChangeManagement.ChangeTitle, ChangeManagement.ReasonForChange, ChangeManagement.ImpactReview, ChangeManagement.IsReplacement, ChangeManagement.RiskMatrixId, ChangeManagement.AuthorizerEmpId, ChangeManagement.MocStatus, ChangeManagement.AuthorizerSignOff";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ChangeManagement";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ChangeManagement]
                      (
                          CreatedBy,
                         CreatedDate,
                         MocNumber,
                         MocVariant,
                         RequestDate,
                         PlantId,
                         CoordinatorEmpId,
                         ChangeTitle,
                         ReasonForChange,
                         ImpactReview,
                         IsReplacement,
                         RiskMatrixId,
                         AuthorizerEmpId,
                         MocStatus,
                         AuthorizerSignOff
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @MocNumber,
                         @MocVariant,
                         @RequestDate,
                         @PlantId,
                         @CoordinatorEmpId,
                         @ChangeTitle,
                         @ReasonForChange,
                         @ImpactReview,
                         @IsReplacement,
                         @RiskMatrixId,
                         @AuthorizerEmpId,
                         @MocStatus,
                         @AuthorizerSignOff
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ChangeManagement 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MocNumber = @MocNumber,
                  MocVariant = @MocVariant,
                  RequestDate = @RequestDate,
                  PlantId = @PlantId,
                  CoordinatorEmpId = @CoordinatorEmpId,
                  ChangeTitle = @ChangeTitle,
                  ReasonForChange = @ReasonForChange,
                  ImpactReview = @ImpactReview,
                  IsReplacement = @IsReplacement,
                  RiskMatrixId = @RiskMatrixId,
                  AuthorizerEmpId = @AuthorizerEmpId,
                  MocStatus = @MocStatus,
                  AuthorizerSignOff = @AuthorizerSignOff 
               WHERE ID = @ID";

        #endregion

        #region ChangeManagementForm POST & PUT
        public static string CreateChangeManagementForm => 
                    @"INSERT INTO [app].[ChangeManagement]
                      (
                          MocNumber,
                        MocVariant,
                        RequestDate,
                        PlantId,
                        CoordinatorEmpId,
                        ChangeTitle,
                        ReasonForChange,
                        ImpactReview,
                        IsReplacement,
                        RiskMatrixId,
                        AuthorizerEmpId,
                        MocStatus,
                        AuthorizerSignOff,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @MocNumber,
                        @MocVariant,
                        @RequestDate,
                        @PlantId,
                        @CoordinatorEmpId,
                        @ChangeTitle,
                        @ReasonForChange,
                        @ImpactReview,
                        @IsReplacement,
                        @RiskMatrixId,
                        @AuthorizerEmpId,
                        @MocStatus,
                        @AuthorizerSignOff,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateChangeManagementForm => 
                      @"UPDATE [app].ChangeManagement 
                        SET 
                           MocNumber = @MocNumber,
                           MocVariant = @MocVariant,
                           RequestDate = @RequestDate,
                           PlantId = @PlantId,
                           CoordinatorEmpId = @CoordinatorEmpId,
                           ChangeTitle = @ChangeTitle,
                           ReasonForChange = @ReasonForChange,
                           ImpactReview = @ImpactReview,
                           IsReplacement = @IsReplacement,
                           RiskMatrixId = @RiskMatrixId,
                           AuthorizerEmpId = @AuthorizerEmpId,
                           MocStatus = @MocStatus,
                           AuthorizerSignOff = @AuthorizerSignOff,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ChangeManagement]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries ChangeManagement_AffectedAreas
        public static string InsertChangeManagement_AffectedAreasMappings => "INSERT INTO [app].[ChangeManagement_AffectedAreas] (ChangeManagementID, [WorkLocationID]) VALUES (@ChangeManagementID, @WorkLocationID)";
        public static string DeleteChangeManagement_AffectedAreasMappingsByChangeManagementId => "DELETE FROM [app].[ChangeManagement_AffectedAreas] WHERE ChangeManagementID = @ChangeManagementID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ChangeManagement.*,
                         ChangeManagement.MocNumber,
                         ChangeManagement.MocVariant,
                         ChangeManagement.RequestDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         Employee_alias2.FirstName AS CoordinatorEmpId_Employee,
                         ChangeManagement.ChangeTitle,
                         ChangeManagement.ReasonForChange
                    FROM [app].[ChangeManagement] ChangeManagement
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ChangeManagement.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON ChangeManagement.CoordinatorEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ChangeManagement.ID)
                     FROM [app].[ChangeManagement] ChangeManagement
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ChangeManagement.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON ChangeManagement.CoordinatorEmpId = Employee_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1027
        public static string BaseQuery_ChangeManagementListProfile => 
                  @"SELECT
                         DISTINCT ChangeManagement.ID,
                         ChangeManagement.MocNumber,
                         ChangeManagement.MocVariant,
                         ChangeManagement.RequestDate,
                         ChangeManagement.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         ChangeManagement.CoordinatorEmpId,
                         Employee_alias2.FirstName AS CoordinatorEmpId_Employee,
                         ChangeManagement.ChangeTitle,
                         ChangeManagement.ReasonForChange
                    FROM [app].[ChangeManagement] ChangeManagement
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ChangeManagement.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON ChangeManagement.CoordinatorEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery_ChangeManagementListProfile => 
                  @"SELECT COUNT(DISTINCT ChangeManagement.ID)
                    FROM [app].[ChangeManagement] ChangeManagement
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ChangeManagement.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON ChangeManagement.CoordinatorEmpId = Employee_alias2.ID
                    ";
        #endregion

    }
}
