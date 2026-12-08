namespace Application.Modules.RiskAssessment.Queries
{
    public static class RiskAssessmentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].RiskAssessment 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].RiskAssessment";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[RiskAssessment]
                      (
                          CreatedBy,
                         CreatedDate,
                         AssessmentCode,
                         MethodologyType,
                         DocumentRefNo,
                         PlantId,
                         SiteId,
                         AssessorEmpId,
                         AssessmentDate,
                         ReviewDueDate,
                         TaskScope,
                         InitialRiskScore,
                         ResidualRiskScore,
                         RiskReductionPct,
                         AlarpJustified,
                         AssessmentStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @AssessmentCode,
                         @MethodologyType,
                         @DocumentRefNo,
                         @PlantId,
                         @SiteId,
                         @AssessorEmpId,
                         @AssessmentDate,
                         @ReviewDueDate,
                         @TaskScope,
                         @InitialRiskScore,
                         @ResidualRiskScore,
                         @RiskReductionPct,
                         @AlarpJustified,
                         @AssessmentStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].RiskAssessment 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  AssessmentCode = @AssessmentCode,
                  MethodologyType = @MethodologyType,
                  DocumentRefNo = @DocumentRefNo,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  AssessorEmpId = @AssessorEmpId,
                  AssessmentDate = @AssessmentDate,
                  ReviewDueDate = @ReviewDueDate,
                  TaskScope = @TaskScope,
                  InitialRiskScore = @InitialRiskScore,
                  ResidualRiskScore = @ResidualRiskScore,
                  RiskReductionPct = @RiskReductionPct,
                  AlarpJustified = @AlarpJustified,
                  AssessmentStatus = @AssessmentStatus 
               WHERE ID = @ID";

        #endregion

        #region RiskAssessmentForm POST & PUT
        public static string CreateRiskAssessmentForm => 
                    @"INSERT INTO [app].[RiskAssessment]
                      (
                          AssessmentCode,
                        MethodologyType,
                        DocumentRefNo,
                        PlantId,
                        SiteId,
                        AssessorEmpId,
                        AssessmentDate,
                        ReviewDueDate,
                        TaskScope,
                        InitialRiskScore,
                        ResidualRiskScore,
                        RiskReductionPct,
                        AlarpJustified,
                        AssessmentStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @AssessmentCode,
                        @MethodologyType,
                        @DocumentRefNo,
                        @PlantId,
                        @SiteId,
                        @AssessorEmpId,
                        @AssessmentDate,
                        @ReviewDueDate,
                        @TaskScope,
                        @InitialRiskScore,
                        @ResidualRiskScore,
                        @RiskReductionPct,
                        @AlarpJustified,
                        @AssessmentStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateRiskAssessmentForm => 
                      @"UPDATE [app].RiskAssessment 
                        SET 
                           AssessmentCode = @AssessmentCode,
                           MethodologyType = @MethodologyType,
                           DocumentRefNo = @DocumentRefNo,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           AssessorEmpId = @AssessorEmpId,
                           AssessmentDate = @AssessmentDate,
                           ReviewDueDate = @ReviewDueDate,
                           TaskScope = @TaskScope,
                           InitialRiskScore = @InitialRiskScore,
                           ResidualRiskScore = @ResidualRiskScore,
                           RiskReductionPct = @RiskReductionPct,
                           AlarpJustified = @AlarpJustified,
                           AssessmentStatus = @AssessmentStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[RiskAssessment]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT RiskAssessment.*,
                         RiskAssessment.AssessmentCode,
                         RiskAssessment.MethodologyType,
                         RiskAssessment.DocumentRefNo,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         Employee_alias3.FirstName AS AssessorEmpId_Employee,
                         RiskAssessment.AssessmentDate
                    FROM [app].[RiskAssessment] RiskAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON RiskAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON RiskAssessment.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON RiskAssessment.AssessorEmpId = Employee_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT RiskAssessment.ID)
                     FROM [app].[RiskAssessment] RiskAssessment
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON RiskAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON RiskAssessment.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON RiskAssessment.AssessorEmpId = Employee_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1028
        public static string BaseQuery_RiskAssessmentListProfile => 
                  @"SELECT
                         DISTINCT RiskAssessment.ID,
                         RiskAssessment.AssessmentCode,
                         RiskAssessment.MethodologyType,
                         RiskAssessment.DocumentRefNo,
                         RiskAssessment.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         RiskAssessment.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         RiskAssessment.AssessorEmpId,
                         Employee_alias3.FirstName AS AssessorEmpId_Employee,
                         RiskAssessment.AssessmentDate
                    FROM [app].[RiskAssessment] RiskAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON RiskAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON RiskAssessment.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON RiskAssessment.AssessorEmpId = Employee_alias3.ID
                    ";
        public static string CountQuery_RiskAssessmentListProfile => 
                  @"SELECT COUNT(DISTINCT RiskAssessment.ID)
                    FROM [app].[RiskAssessment] RiskAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON RiskAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON RiskAssessment.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON RiskAssessment.AssessorEmpId = Employee_alias3.ID
                    ";
        #endregion

    }
}
