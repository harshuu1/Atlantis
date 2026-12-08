namespace Application.Modules.ChecklistQuestion.Queries
{
    public static class ChecklistQuestionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ChecklistQuestion 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ChecklistQuestion";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ChecklistQuestion]
                      (
                          ComplianceTemplateId,
                         CreatedBy,
                         CreatedDate,
                         QuestionOrder,
                         SectionTitle,
                         QuestionPrompt,
                         ResponseType,
                         WeightScore,
                         MandatoryEvidence
                      )
                      VALUES
                      (
                          @ComplianceTemplateId,
                         @CreatedBy,
                         @CreatedDate,
                         @QuestionOrder,
                         @SectionTitle,
                         @QuestionPrompt,
                         @ResponseType,
                         @WeightScore,
                         @MandatoryEvidence
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ChecklistQuestion 
               SET
                  ComplianceTemplateId = @ComplianceTemplateId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  QuestionOrder = @QuestionOrder,
                  SectionTitle = @SectionTitle,
                  QuestionPrompt = @QuestionPrompt,
                  ResponseType = @ResponseType,
                  WeightScore = @WeightScore,
                  MandatoryEvidence = @MandatoryEvidence 
               WHERE ID = @ID";

        #endregion

        #region ChecklistQuestionForm POST & PUT
        public static string CreateChecklistQuestionForm => 
                    @"INSERT INTO [app].[ChecklistQuestion]
                      (
                          QuestionOrder,
                        SectionTitle,
                        QuestionPrompt,
                        ResponseType,
                        WeightScore,
                        MandatoryEvidence,
                        CreatedBy,
                        CreatedDate,
                        ComplianceTemplateId
                      )
                      VALUES
                      (
                          @QuestionOrder,
                        @SectionTitle,
                        @QuestionPrompt,
                        @ResponseType,
                        @WeightScore,
                        @MandatoryEvidence,
                        @CreatedBy,
                        @CreatedDate,
                        @ComplianceTemplateId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateChecklistQuestionForm => 
                      @"UPDATE [app].ChecklistQuestion 
                        SET 
                           QuestionOrder = @QuestionOrder,
                           SectionTitle = @SectionTitle,
                           QuestionPrompt = @QuestionPrompt,
                           ResponseType = @ResponseType,
                           WeightScore = @WeightScore,
                           MandatoryEvidence = @MandatoryEvidence,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           ComplianceTemplateId = @ComplianceTemplateId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ChecklistQuestion]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ChecklistQuestion.*,
                         ChecklistQuestion.QuestionOrder,
                         ChecklistQuestion.SectionTitle,
                         ChecklistQuestion.QuestionPrompt,
                         ChecklistQuestion.ResponseType,
                         ChecklistQuestion.WeightScore,
                         ChecklistQuestion.MandatoryEvidence
                    FROM [app].[ChecklistQuestion] ChecklistQuestion
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ChecklistQuestion.ID)
                     FROM [app].[ChecklistQuestion] ChecklistQuestion
                     
                     ";
        #endregion

        #region LIST PROFILE 1046
        public static string BaseQuery_ChecklistQuestionListProfile => 
                  @"SELECT
                         DISTINCT ChecklistQuestion.ID,
                         ChecklistQuestion.QuestionOrder,
                         ChecklistQuestion.SectionTitle,
                         ChecklistQuestion.QuestionPrompt,
                         ChecklistQuestion.ResponseType,
                         ChecklistQuestion.WeightScore,
                         ChecklistQuestion.MandatoryEvidence
                    FROM [app].[ChecklistQuestion] ChecklistQuestion
                    
                    ";
        public static string CountQuery_ChecklistQuestionListProfile => 
                  @"SELECT COUNT(DISTINCT ChecklistQuestion.ID)
                    FROM [app].[ChecklistQuestion] ChecklistQuestion
                    
                    ";
        #endregion

    }
}
