namespace Application.Modules.ComplianceTemplate.Queries
{
    public static class ComplianceTemplateSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ComplianceTemplate 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ComplianceTemplate";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ComplianceTemplate]
                      (
                          CreatedBy,
                         CreatedDate,
                         TemplateCode,
                         TemplateTitle,
                         TemplateDomain,
                         PassThresholdPct,
                         TotalWeightPoints,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @TemplateCode,
                         @TemplateTitle,
                         @TemplateDomain,
                         @PassThresholdPct,
                         @TotalWeightPoints,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ComplianceTemplate 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  TemplateCode = @TemplateCode,
                  TemplateTitle = @TemplateTitle,
                  TemplateDomain = @TemplateDomain,
                  PassThresholdPct = @PassThresholdPct,
                  TotalWeightPoints = @TotalWeightPoints,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region ComplianceTemplateForm POST & PUT
        public static string CreateComplianceTemplateForm => 
                    @"INSERT INTO [app].[ComplianceTemplate]
                      (
                          TemplateCode,
                        TemplateTitle,
                        TemplateDomain,
                        PassThresholdPct,
                        TotalWeightPoints,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @TemplateCode,
                        @TemplateTitle,
                        @TemplateDomain,
                        @PassThresholdPct,
                        @TotalWeightPoints,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateComplianceTemplateForm => 
                      @"UPDATE [app].ComplianceTemplate 
                        SET 
                           TemplateCode = @TemplateCode,
                           TemplateTitle = @TemplateTitle,
                           TemplateDomain = @TemplateDomain,
                           PassThresholdPct = @PassThresholdPct,
                           TotalWeightPoints = @TotalWeightPoints,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ComplianceTemplate]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ComplianceTemplate.*,
                         ComplianceTemplate.TemplateCode,
                         ComplianceTemplate.TemplateTitle,
                         ComplianceTemplate.TemplateDomain,
                         ComplianceTemplate.PassThresholdPct,
                         ComplianceTemplate.TotalWeightPoints,
                         ComplianceTemplate.IsActive
                    FROM [app].[ComplianceTemplate] ComplianceTemplate
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ComplianceTemplate.ID)
                     FROM [app].[ComplianceTemplate] ComplianceTemplate
                     
                     ";
        #endregion

        #region LIST PROFILE 1024
        public static string BaseQuery_ComplianceTemplateListProfile => 
                  @"SELECT
                         DISTINCT ComplianceTemplate.ID,
                         ComplianceTemplate.TemplateCode,
                         ComplianceTemplate.TemplateTitle,
                         ComplianceTemplate.TemplateDomain,
                         ComplianceTemplate.PassThresholdPct,
                         ComplianceTemplate.TotalWeightPoints,
                         ComplianceTemplate.IsActive
                    FROM [app].[ComplianceTemplate] ComplianceTemplate
                    
                    ";
        public static string CountQuery_ComplianceTemplateListProfile => 
                  @"SELECT COUNT(DISTINCT ComplianceTemplate.ID)
                    FROM [app].[ComplianceTemplate] ComplianceTemplate
                    
                    ";
        #endregion

    }
}
