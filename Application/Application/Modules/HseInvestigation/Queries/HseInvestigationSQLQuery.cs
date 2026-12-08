namespace Application.Modules.HseInvestigation.Queries
{
    public static class HseInvestigationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       HseInvestigation.*, 
                       STRING_AGG(CAST(ms_RootCauseFactors.ID AS VARCHAR), ',') AS RootCauseFactors_RootCauseFactorIds
                   FROM [app].HseInvestigation
                   
                   LEFT JOIN [app].HseInvestigation_RootCauseFactors msm_RootCauseFactors 
                        ON msm_RootCauseFactors.HseInvestigationID = HseInvestigation.ID

                   LEFT JOIN [app].RootCauseFactor ms_RootCauseFactors
                        ON ms_RootCauseFactors.ID = msm_RootCauseFactors.RootCauseFactorID
                   WHERE HseInvestigation.ID = @ID
                   GROUP BY HseInvestigation.ID, HseInvestigation.CreatedBy, HseInvestigation.ModifiedBy, HseInvestigation.CreatedDate, HseInvestigation.ModifiedDate, HseInvestigation.InvestigationNo, HseInvestigation.HseIncidentId, HseInvestigation.PlantId, HseInvestigation.TeamLeadEmpId, HseInvestigation.LifeSavingRuleBreach, HseInvestigation.ProbabilityRating, HseInvestigation.PotentialSeverity, HseInvestigation.InvestigationRiskScore, HseInvestigation.RootCauseNarrative, HseInvestigation.CapaRecommendations, HseInvestigation.InvestigationStatus, HseInvestigation.LeadSignOff, HseInvestigation.InvestigationNo, HseInvestigation.HseIncidentId, HseInvestigation.PlantId, HseInvestigation.TeamLeadEmpId, HseInvestigation.LifeSavingRuleBreach, HseInvestigation.ProbabilityRating, HseInvestigation.PotentialSeverity, HseInvestigation.InvestigationRiskScore, HseInvestigation.RootCauseNarrative, HseInvestigation.CapaRecommendations, HseInvestigation.InvestigationStatus, HseInvestigation.LeadSignOff";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HseInvestigation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HseInvestigation]
                      (
                          CreatedBy,
                         CreatedDate,
                         InvestigationNo,
                         HseIncidentId,
                         PlantId,
                         TeamLeadEmpId,
                         LifeSavingRuleBreach,
                         ProbabilityRating,
                         PotentialSeverity,
                         InvestigationRiskScore,
                         RootCauseNarrative,
                         CapaRecommendations,
                         InvestigationStatus,
                         LeadSignOff
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @InvestigationNo,
                         @HseIncidentId,
                         @PlantId,
                         @TeamLeadEmpId,
                         @LifeSavingRuleBreach,
                         @ProbabilityRating,
                         @PotentialSeverity,
                         @InvestigationRiskScore,
                         @RootCauseNarrative,
                         @CapaRecommendations,
                         @InvestigationStatus,
                         @LeadSignOff
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HseInvestigation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  InvestigationNo = @InvestigationNo,
                  HseIncidentId = @HseIncidentId,
                  PlantId = @PlantId,
                  TeamLeadEmpId = @TeamLeadEmpId,
                  LifeSavingRuleBreach = @LifeSavingRuleBreach,
                  ProbabilityRating = @ProbabilityRating,
                  PotentialSeverity = @PotentialSeverity,
                  InvestigationRiskScore = @InvestigationRiskScore,
                  RootCauseNarrative = @RootCauseNarrative,
                  CapaRecommendations = @CapaRecommendations,
                  InvestigationStatus = @InvestigationStatus,
                  LeadSignOff = @LeadSignOff 
               WHERE ID = @ID";

        #endregion

        #region HseInvestigationForm POST & PUT
        public static string CreateHseInvestigationForm => 
                    @"INSERT INTO [app].[HseInvestigation]
                      (
                          InvestigationNo,
                        HseIncidentId,
                        PlantId,
                        TeamLeadEmpId,
                        LifeSavingRuleBreach,
                        ProbabilityRating,
                        PotentialSeverity,
                        InvestigationRiskScore,
                        RootCauseNarrative,
                        CapaRecommendations,
                        InvestigationStatus,
                        LeadSignOff,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @InvestigationNo,
                        @HseIncidentId,
                        @PlantId,
                        @TeamLeadEmpId,
                        @LifeSavingRuleBreach,
                        @ProbabilityRating,
                        @PotentialSeverity,
                        @InvestigationRiskScore,
                        @RootCauseNarrative,
                        @CapaRecommendations,
                        @InvestigationStatus,
                        @LeadSignOff,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHseInvestigationForm => 
                      @"UPDATE [app].HseInvestigation 
                        SET 
                           InvestigationNo = @InvestigationNo,
                           HseIncidentId = @HseIncidentId,
                           PlantId = @PlantId,
                           TeamLeadEmpId = @TeamLeadEmpId,
                           LifeSavingRuleBreach = @LifeSavingRuleBreach,
                           ProbabilityRating = @ProbabilityRating,
                           PotentialSeverity = @PotentialSeverity,
                           InvestigationRiskScore = @InvestigationRiskScore,
                           RootCauseNarrative = @RootCauseNarrative,
                           CapaRecommendations = @CapaRecommendations,
                           InvestigationStatus = @InvestigationStatus,
                           LeadSignOff = @LeadSignOff,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HseInvestigation]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries HseInvestigation_RootCauseFactors
        public static string InsertHseInvestigation_RootCauseFactorsMappings => "INSERT INTO [app].[HseInvestigation_RootCauseFactors] (HseInvestigationID, [RootCauseFactorID]) VALUES (@HseInvestigationID, @RootCauseFactorID)";
        public static string DeleteHseInvestigation_RootCauseFactorsMappingsByHseInvestigationId => "DELETE FROM [app].[HseInvestigation_RootCauseFactors] WHERE HseInvestigationID = @HseInvestigationID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HseInvestigation.*,
                         HseInvestigation.InvestigationNo,
                         HseIncident_alias1.EventNumber AS HseIncidentId_HseIncident,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         Employee_alias3.FirstName AS TeamLeadEmpId_Employee,
                         HseInvestigation.LifeSavingRuleBreach,
                         HseInvestigation.ProbabilityRating,
                         HseInvestigation.PotentialSeverity
                    FROM [app].[HseInvestigation] HseInvestigation
                    LEFT JOIN [app].[HseIncident] HseIncident_alias1 
                        ON HseInvestigation.HseIncidentId = HseIncident_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON HseInvestigation.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON HseInvestigation.TeamLeadEmpId = Employee_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HseInvestigation.ID)
                     FROM [app].[HseInvestigation] HseInvestigation
                     LEFT JOIN [app].[HseIncident] HseIncident_alias1 
                        ON HseInvestigation.HseIncidentId = HseIncident_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON HseInvestigation.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON HseInvestigation.TeamLeadEmpId = Employee_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1019
        public static string BaseQuery_HseInvestigationListProfile => 
                  @"SELECT
                         DISTINCT HseInvestigation.ID,
                         HseInvestigation.InvestigationNo,
                         HseInvestigation.HseIncidentId,
                         HseIncident_alias1.EventNumber AS HseIncidentId_HseIncident,
                         HseInvestigation.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         HseInvestigation.TeamLeadEmpId,
                         Employee_alias3.FirstName AS TeamLeadEmpId_Employee,
                         HseInvestigation.LifeSavingRuleBreach,
                         HseInvestigation.ProbabilityRating,
                         HseInvestigation.PotentialSeverity
                    FROM [app].[HseInvestigation] HseInvestigation
                    LEFT JOIN [app].[HseIncident] HseIncident_alias1 
                            ON HseInvestigation.HseIncidentId = HseIncident_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON HseInvestigation.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON HseInvestigation.TeamLeadEmpId = Employee_alias3.ID
                    ";
        public static string CountQuery_HseInvestigationListProfile => 
                  @"SELECT COUNT(DISTINCT HseInvestigation.ID)
                    FROM [app].[HseInvestigation] HseInvestigation
                    LEFT JOIN [app].[HseIncident] HseIncident_alias1 
                            ON HseInvestigation.HseIncidentId = HseIncident_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON HseInvestigation.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON HseInvestigation.TeamLeadEmpId = Employee_alias3.ID
                    ";
        #endregion

    }
}
