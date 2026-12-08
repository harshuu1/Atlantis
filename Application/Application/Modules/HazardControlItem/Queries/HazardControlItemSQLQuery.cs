namespace Application.Modules.HazardControlItem.Queries
{
    public static class HazardControlItemSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].HazardControlItem 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HazardControlItem";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HazardControlItem]
                      (
                          RiskAssessmentId,
                         CreatedBy,
                         CreatedDate,
                         ActivityStep,
                         HazardDescription,
                         ExistingControls,
                         ProposedControls,
                         InitialLikelihood,
                         InitialSeverity,
                         InitialRiskRating,
                         ResidualLikelihood,
                         ResidualSeverity,
                         ResidualRiskRating
                      )
                      VALUES
                      (
                          @RiskAssessmentId,
                         @CreatedBy,
                         @CreatedDate,
                         @ActivityStep,
                         @HazardDescription,
                         @ExistingControls,
                         @ProposedControls,
                         @InitialLikelihood,
                         @InitialSeverity,
                         @InitialRiskRating,
                         @ResidualLikelihood,
                         @ResidualSeverity,
                         @ResidualRiskRating
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HazardControlItem 
               SET
                  RiskAssessmentId = @RiskAssessmentId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ActivityStep = @ActivityStep,
                  HazardDescription = @HazardDescription,
                  ExistingControls = @ExistingControls,
                  ProposedControls = @ProposedControls,
                  InitialLikelihood = @InitialLikelihood,
                  InitialSeverity = @InitialSeverity,
                  InitialRiskRating = @InitialRiskRating,
                  ResidualLikelihood = @ResidualLikelihood,
                  ResidualSeverity = @ResidualSeverity,
                  ResidualRiskRating = @ResidualRiskRating 
               WHERE ID = @ID";

        #endregion

        #region HazardControlItemForm POST & PUT
        public static string CreateHazardControlItemForm => 
                    @"INSERT INTO [app].[HazardControlItem]
                      (
                          ActivityStep,
                        HazardDescription,
                        ExistingControls,
                        ProposedControls,
                        InitialLikelihood,
                        InitialSeverity,
                        InitialRiskRating,
                        ResidualLikelihood,
                        ResidualSeverity,
                        ResidualRiskRating,
                        CreatedBy,
                        CreatedDate,
                        RiskAssessmentId
                      )
                      VALUES
                      (
                          @ActivityStep,
                        @HazardDescription,
                        @ExistingControls,
                        @ProposedControls,
                        @InitialLikelihood,
                        @InitialSeverity,
                        @InitialRiskRating,
                        @ResidualLikelihood,
                        @ResidualSeverity,
                        @ResidualRiskRating,
                        @CreatedBy,
                        @CreatedDate,
                        @RiskAssessmentId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHazardControlItemForm => 
                      @"UPDATE [app].HazardControlItem 
                        SET 
                           ActivityStep = @ActivityStep,
                           HazardDescription = @HazardDescription,
                           ExistingControls = @ExistingControls,
                           ProposedControls = @ProposedControls,
                           InitialLikelihood = @InitialLikelihood,
                           InitialSeverity = @InitialSeverity,
                           InitialRiskRating = @InitialRiskRating,
                           ResidualLikelihood = @ResidualLikelihood,
                           ResidualSeverity = @ResidualSeverity,
                           ResidualRiskRating = @ResidualRiskRating,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           RiskAssessmentId = @RiskAssessmentId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HazardControlItem]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HazardControlItem.*,
                         HazardControlItem.ActivityStep,
                         HazardControlItem.HazardDescription,
                         HazardControlItem.ExistingControls,
                         HazardControlItem.ProposedControls,
                         HazardControlItem.InitialLikelihood,
                         HazardControlItem.InitialSeverity,
                         HazardControlItem.InitialRiskRating
                    FROM [app].[HazardControlItem] HazardControlItem
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HazardControlItem.ID)
                     FROM [app].[HazardControlItem] HazardControlItem
                     
                     ";
        #endregion

        #region LIST PROFILE 1049
        public static string BaseQuery_HazardControlItemListProfile => 
                  @"SELECT
                         DISTINCT HazardControlItem.ID,
                         HazardControlItem.ActivityStep,
                         HazardControlItem.HazardDescription,
                         HazardControlItem.ExistingControls,
                         HazardControlItem.ProposedControls,
                         HazardControlItem.InitialLikelihood,
                         HazardControlItem.InitialSeverity,
                         HazardControlItem.InitialRiskRating
                    FROM [app].[HazardControlItem] HazardControlItem
                    
                    ";
        public static string CountQuery_HazardControlItemListProfile => 
                  @"SELECT COUNT(DISTINCT HazardControlItem.ID)
                    FROM [app].[HazardControlItem] HazardControlItem
                    
                    ";
        #endregion

    }
}
