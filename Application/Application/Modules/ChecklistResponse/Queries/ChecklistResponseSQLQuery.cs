namespace Application.Modules.ChecklistResponse.Queries
{
    public static class ChecklistResponseSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ChecklistResponse 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ChecklistResponse";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ChecklistResponse]
                      (
                          ComplianceExecutionId,
                         CreatedBy,
                         CreatedDate,
                         QuestionRef,
                         SelectedAnswer,
                         ComplianceScore,
                         FindingNotes,
                         ActionRequired
                      )
                      VALUES
                      (
                          @ComplianceExecutionId,
                         @CreatedBy,
                         @CreatedDate,
                         @QuestionRef,
                         @SelectedAnswer,
                         @ComplianceScore,
                         @FindingNotes,
                         @ActionRequired
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ChecklistResponse 
               SET
                  ComplianceExecutionId = @ComplianceExecutionId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  QuestionRef = @QuestionRef,
                  SelectedAnswer = @SelectedAnswer,
                  ComplianceScore = @ComplianceScore,
                  FindingNotes = @FindingNotes,
                  ActionRequired = @ActionRequired 
               WHERE ID = @ID";

        #endregion

        #region ChecklistResponseForm POST & PUT
        public static string CreateChecklistResponseForm => 
                    @"INSERT INTO [app].[ChecklistResponse]
                      (
                          QuestionRef,
                        SelectedAnswer,
                        ComplianceScore,
                        FindingNotes,
                        ActionRequired,
                        CreatedBy,
                        CreatedDate,
                        ComplianceExecutionId
                      )
                      VALUES
                      (
                          @QuestionRef,
                        @SelectedAnswer,
                        @ComplianceScore,
                        @FindingNotes,
                        @ActionRequired,
                        @CreatedBy,
                        @CreatedDate,
                        @ComplianceExecutionId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateChecklistResponseForm => 
                      @"UPDATE [app].ChecklistResponse 
                        SET 
                           QuestionRef = @QuestionRef,
                           SelectedAnswer = @SelectedAnswer,
                           ComplianceScore = @ComplianceScore,
                           FindingNotes = @FindingNotes,
                           ActionRequired = @ActionRequired,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           ComplianceExecutionId = @ComplianceExecutionId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ChecklistResponse]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ChecklistResponse.*,
                         ChecklistResponse.QuestionRef,
                         ChecklistResponse.SelectedAnswer,
                         ChecklistResponse.ComplianceScore,
                         ChecklistResponse.FindingNotes,
                         ChecklistResponse.ActionRequired
                    FROM [app].[ChecklistResponse] ChecklistResponse
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ChecklistResponse.ID)
                     FROM [app].[ChecklistResponse] ChecklistResponse
                     
                     ";
        #endregion

        #region LIST PROFILE 1047
        public static string BaseQuery_ChecklistResponseListProfile => 
                  @"SELECT
                         DISTINCT ChecklistResponse.ID,
                         ChecklistResponse.QuestionRef,
                         ChecklistResponse.SelectedAnswer,
                         ChecklistResponse.ComplianceScore,
                         ChecklistResponse.FindingNotes,
                         ChecklistResponse.ActionRequired
                    FROM [app].[ChecklistResponse] ChecklistResponse
                    
                    ";
        public static string CountQuery_ChecklistResponseListProfile => 
                  @"SELECT COUNT(DISTINCT ChecklistResponse.ID)
                    FROM [app].[ChecklistResponse] ChecklistResponse
                    
                    ";
        #endregion

    }
}
