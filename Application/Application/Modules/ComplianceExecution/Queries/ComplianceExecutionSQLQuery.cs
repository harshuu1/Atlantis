namespace Application.Modules.ComplianceExecution.Queries
{
    public static class ComplianceExecutionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ComplianceExecution 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ComplianceExecution";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ComplianceExecution]
                      (
                          CreatedBy,
                         CreatedDate,
                         ExecutionCode,
                         TemplateId,
                         PlantId,
                         SiteId,
                         AuditorEmpId,
                         ApproverEmpId,
                         ScheduledDate,
                         CompletedDate,
                         QuestionsChecked,
                         QuestionsCompliant,
                         CompliancePercent,
                         ExecutionStatus,
                         AuditorSignature
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ExecutionCode,
                         @TemplateId,
                         @PlantId,
                         @SiteId,
                         @AuditorEmpId,
                         @ApproverEmpId,
                         @ScheduledDate,
                         @CompletedDate,
                         @QuestionsChecked,
                         @QuestionsCompliant,
                         @CompliancePercent,
                         @ExecutionStatus,
                         @AuditorSignature
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ComplianceExecution 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ExecutionCode = @ExecutionCode,
                  TemplateId = @TemplateId,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  AuditorEmpId = @AuditorEmpId,
                  ApproverEmpId = @ApproverEmpId,
                  ScheduledDate = @ScheduledDate,
                  CompletedDate = @CompletedDate,
                  QuestionsChecked = @QuestionsChecked,
                  QuestionsCompliant = @QuestionsCompliant,
                  CompliancePercent = @CompliancePercent,
                  ExecutionStatus = @ExecutionStatus,
                  AuditorSignature = @AuditorSignature 
               WHERE ID = @ID";

        #endregion

        #region ComplianceExecutionForm POST & PUT
        public static string CreateComplianceExecutionForm => 
                    @"INSERT INTO [app].[ComplianceExecution]
                      (
                          ExecutionCode,
                        TemplateId,
                        PlantId,
                        SiteId,
                        AuditorEmpId,
                        ApproverEmpId,
                        ScheduledDate,
                        CompletedDate,
                        QuestionsChecked,
                        QuestionsCompliant,
                        CompliancePercent,
                        ExecutionStatus,
                        AuditorSignature,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ExecutionCode,
                        @TemplateId,
                        @PlantId,
                        @SiteId,
                        @AuditorEmpId,
                        @ApproverEmpId,
                        @ScheduledDate,
                        @CompletedDate,
                        @QuestionsChecked,
                        @QuestionsCompliant,
                        @CompliancePercent,
                        @ExecutionStatus,
                        @AuditorSignature,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateComplianceExecutionForm => 
                      @"UPDATE [app].ComplianceExecution 
                        SET 
                           ExecutionCode = @ExecutionCode,
                           TemplateId = @TemplateId,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           AuditorEmpId = @AuditorEmpId,
                           ApproverEmpId = @ApproverEmpId,
                           ScheduledDate = @ScheduledDate,
                           CompletedDate = @CompletedDate,
                           QuestionsChecked = @QuestionsChecked,
                           QuestionsCompliant = @QuestionsCompliant,
                           CompliancePercent = @CompliancePercent,
                           ExecutionStatus = @ExecutionStatus,
                           AuditorSignature = @AuditorSignature,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ComplianceExecution]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ComplianceExecution.*,
                         ComplianceExecution.ExecutionCode,
                         ComplianceTemplate_alias1.TemplateTitle AS TemplateId_ComplianceTemplate,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         Employee_alias4.FirstName AS AuditorEmpId_Employee,
                         Employee_alias5.FirstName AS ApproverEmpId_Employee,
                         ComplianceExecution.ScheduledDate
                    FROM [app].[ComplianceExecution] ComplianceExecution
                    LEFT JOIN [app].[ComplianceTemplate] ComplianceTemplate_alias1 
                        ON ComplianceExecution.TemplateId = ComplianceTemplate_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON ComplianceExecution.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON ComplianceExecution.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON ComplianceExecution.AuditorEmpId = Employee_alias4.ID
LEFT JOIN [app].[Employee] Employee_alias5 
                        ON ComplianceExecution.ApproverEmpId = Employee_alias5.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ComplianceExecution.ID)
                     FROM [app].[ComplianceExecution] ComplianceExecution
                     LEFT JOIN [app].[ComplianceTemplate] ComplianceTemplate_alias1 
                        ON ComplianceExecution.TemplateId = ComplianceTemplate_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON ComplianceExecution.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON ComplianceExecution.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON ComplianceExecution.AuditorEmpId = Employee_alias4.ID
LEFT JOIN [app].[Employee] Employee_alias5 
                        ON ComplianceExecution.ApproverEmpId = Employee_alias5.ID
                     ";
        #endregion

        #region LIST PROFILE 1025
        public static string BaseQuery_ComplianceExecutionListProfile => 
                  @"SELECT
                         DISTINCT ComplianceExecution.ID,
                         ComplianceExecution.ExecutionCode,
                         ComplianceExecution.TemplateId,
                         ComplianceTemplate_alias1.TemplateTitle AS TemplateId_ComplianceTemplate,
                         ComplianceExecution.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         ComplianceExecution.SiteId,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         ComplianceExecution.AuditorEmpId,
                         Employee_alias4.FirstName AS AuditorEmpId_Employee,
                         ComplianceExecution.ApproverEmpId,
                         Employee_alias5.FirstName AS ApproverEmpId_Employee,
                         ComplianceExecution.ScheduledDate
                    FROM [app].[ComplianceExecution] ComplianceExecution
                    LEFT JOIN [app].[ComplianceTemplate] ComplianceTemplate_alias1 
                            ON ComplianceExecution.TemplateId = ComplianceTemplate_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON ComplianceExecution.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON ComplianceExecution.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON ComplianceExecution.AuditorEmpId = Employee_alias4.ID
LEFT JOIN [app].[Employee] Employee_alias5 
                            ON ComplianceExecution.ApproverEmpId = Employee_alias5.ID
                    ";
        public static string CountQuery_ComplianceExecutionListProfile => 
                  @"SELECT COUNT(DISTINCT ComplianceExecution.ID)
                    FROM [app].[ComplianceExecution] ComplianceExecution
                    LEFT JOIN [app].[ComplianceTemplate] ComplianceTemplate_alias1 
                            ON ComplianceExecution.TemplateId = ComplianceTemplate_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON ComplianceExecution.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON ComplianceExecution.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON ComplianceExecution.AuditorEmpId = Employee_alias4.ID
LEFT JOIN [app].[Employee] Employee_alias5 
                            ON ComplianceExecution.ApproverEmpId = Employee_alias5.ID
                    ";
        #endregion

    }
}
