namespace Application.Modules.IncidentCategory.Queries
{
    public static class IncidentCategorySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].IncidentCategory 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].IncidentCategory";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[IncidentCategory]
                      (
                          CreatedBy,
                         CreatedDate,
                         CategoryCode,
                         CategoryName,
                         ModuleDomain,
                         DefaultHiPo,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CategoryCode,
                         @CategoryName,
                         @ModuleDomain,
                         @DefaultHiPo,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].IncidentCategory 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CategoryCode = @CategoryCode,
                  CategoryName = @CategoryName,
                  ModuleDomain = @ModuleDomain,
                  DefaultHiPo = @DefaultHiPo,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region IncidentCategoryForm POST & PUT
        public static string CreateIncidentCategoryForm => 
                    @"INSERT INTO [app].[IncidentCategory]
                      (
                          CategoryCode,
                        CategoryName,
                        ModuleDomain,
                        DefaultHiPo,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CategoryCode,
                        @CategoryName,
                        @ModuleDomain,
                        @DefaultHiPo,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateIncidentCategoryForm => 
                      @"UPDATE [app].IncidentCategory 
                        SET 
                           CategoryCode = @CategoryCode,
                           CategoryName = @CategoryName,
                           ModuleDomain = @ModuleDomain,
                           DefaultHiPo = @DefaultHiPo,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[IncidentCategory]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT IncidentCategory.*,
                         IncidentCategory.CategoryCode,
                         IncidentCategory.CategoryName,
                         IncidentCategory.ModuleDomain,
                         IncidentCategory.DefaultHiPo,
                         IncidentCategory.IsActive
                    FROM [app].[IncidentCategory] IncidentCategory
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT IncidentCategory.ID)
                     FROM [app].[IncidentCategory] IncidentCategory
                     
                     ";
        #endregion

        #region LIST PROFILE 1008
        public static string BaseQuery_IncidentCategoryListProfile => 
                  @"SELECT
                         DISTINCT IncidentCategory.ID,
                         IncidentCategory.CategoryCode,
                         IncidentCategory.CategoryName,
                         IncidentCategory.ModuleDomain,
                         IncidentCategory.DefaultHiPo,
                         IncidentCategory.IsActive
                    FROM [app].[IncidentCategory] IncidentCategory
                    
                    ";
        public static string CountQuery_IncidentCategoryListProfile => 
                  @"SELECT COUNT(DISTINCT IncidentCategory.ID)
                    FROM [app].[IncidentCategory] IncidentCategory
                    
                    ";
        #endregion

    }
}
