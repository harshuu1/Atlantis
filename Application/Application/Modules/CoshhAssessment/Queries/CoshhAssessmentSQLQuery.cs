namespace Application.Modules.CoshhAssessment.Queries
{
    public static class CoshhAssessmentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].CoshhAssessment 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].CoshhAssessment";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[CoshhAssessment]
                      (
                          CreatedBy,
                         CreatedDate,
                         CoshhCode,
                         SubstanceName,
                         PlantId,
                         WorkLocationId,
                         ActivityProcess,
                         Twa8HrLimit,
                         Stel15MinLimit,
                         HealthSurveillanceReq,
                         FirstAidProtocol,
                         SpillageDisposal,
                         RiskBandId,
                         AssessorEmpId,
                         ReviewDate,
                         CoshhStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CoshhCode,
                         @SubstanceName,
                         @PlantId,
                         @WorkLocationId,
                         @ActivityProcess,
                         @Twa8HrLimit,
                         @Stel15MinLimit,
                         @HealthSurveillanceReq,
                         @FirstAidProtocol,
                         @SpillageDisposal,
                         @RiskBandId,
                         @AssessorEmpId,
                         @ReviewDate,
                         @CoshhStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].CoshhAssessment 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CoshhCode = @CoshhCode,
                  SubstanceName = @SubstanceName,
                  PlantId = @PlantId,
                  WorkLocationId = @WorkLocationId,
                  ActivityProcess = @ActivityProcess,
                  Twa8HrLimit = @Twa8HrLimit,
                  Stel15MinLimit = @Stel15MinLimit,
                  HealthSurveillanceReq = @HealthSurveillanceReq,
                  FirstAidProtocol = @FirstAidProtocol,
                  SpillageDisposal = @SpillageDisposal,
                  RiskBandId = @RiskBandId,
                  AssessorEmpId = @AssessorEmpId,
                  ReviewDate = @ReviewDate,
                  CoshhStatus = @CoshhStatus 
               WHERE ID = @ID";

        #endregion

        #region CoshhAssessmentForm POST & PUT
        public static string CreateCoshhAssessmentForm => 
                    @"INSERT INTO [app].[CoshhAssessment]
                      (
                          CoshhCode,
                        SubstanceName,
                        PlantId,
                        WorkLocationId,
                        ActivityProcess,
                        Twa8HrLimit,
                        Stel15MinLimit,
                        HealthSurveillanceReq,
                        FirstAidProtocol,
                        SpillageDisposal,
                        RiskBandId,
                        AssessorEmpId,
                        ReviewDate,
                        CoshhStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CoshhCode,
                        @SubstanceName,
                        @PlantId,
                        @WorkLocationId,
                        @ActivityProcess,
                        @Twa8HrLimit,
                        @Stel15MinLimit,
                        @HealthSurveillanceReq,
                        @FirstAidProtocol,
                        @SpillageDisposal,
                        @RiskBandId,
                        @AssessorEmpId,
                        @ReviewDate,
                        @CoshhStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCoshhAssessmentForm => 
                      @"UPDATE [app].CoshhAssessment 
                        SET 
                           CoshhCode = @CoshhCode,
                           SubstanceName = @SubstanceName,
                           PlantId = @PlantId,
                           WorkLocationId = @WorkLocationId,
                           ActivityProcess = @ActivityProcess,
                           Twa8HrLimit = @Twa8HrLimit,
                           Stel15MinLimit = @Stel15MinLimit,
                           HealthSurveillanceReq = @HealthSurveillanceReq,
                           FirstAidProtocol = @FirstAidProtocol,
                           SpillageDisposal = @SpillageDisposal,
                           RiskBandId = @RiskBandId,
                           AssessorEmpId = @AssessorEmpId,
                           ReviewDate = @ReviewDate,
                           CoshhStatus = @CoshhStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[CoshhAssessment]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT CoshhAssessment.*,
                         CoshhAssessment.CoshhCode,
                         CoshhAssessment.SubstanceName,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         WorkLocation_alias2.LocationName AS WorkLocationId_WorkLocation,
                         CoshhAssessment.ActivityProcess,
                         CoshhAssessment.Twa8HrLimit,
                         CoshhAssessment.Stel15MinLimit
                    FROM [app].[CoshhAssessment] CoshhAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON CoshhAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias2 
                        ON CoshhAssessment.WorkLocationId = WorkLocation_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT CoshhAssessment.ID)
                     FROM [app].[CoshhAssessment] CoshhAssessment
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON CoshhAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias2 
                        ON CoshhAssessment.WorkLocationId = WorkLocation_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1029
        public static string BaseQuery_CoshhAssessmentListProfile => 
                  @"SELECT
                         DISTINCT CoshhAssessment.ID,
                         CoshhAssessment.CoshhCode,
                         CoshhAssessment.SubstanceName,
                         CoshhAssessment.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         CoshhAssessment.WorkLocationId,
                         WorkLocation_alias2.LocationName AS WorkLocationId_WorkLocation,
                         CoshhAssessment.ActivityProcess,
                         CoshhAssessment.Twa8HrLimit,
                         CoshhAssessment.Stel15MinLimit
                    FROM [app].[CoshhAssessment] CoshhAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON CoshhAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias2 
                            ON CoshhAssessment.WorkLocationId = WorkLocation_alias2.ID
                    ";
        public static string CountQuery_CoshhAssessmentListProfile => 
                  @"SELECT COUNT(DISTINCT CoshhAssessment.ID)
                    FROM [app].[CoshhAssessment] CoshhAssessment
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON CoshhAssessment.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias2 
                            ON CoshhAssessment.WorkLocationId = WorkLocation_alias2.ID
                    ";
        #endregion

    }
}
