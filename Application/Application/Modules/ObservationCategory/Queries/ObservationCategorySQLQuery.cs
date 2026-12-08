namespace Application.Modules.ObservationCategory.Queries
{
    public static class ObservationCategorySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ObservationCategory 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ObservationCategory";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ObservationCategory]
                      (
                          CreatedBy,
                         CreatedDate,
                         ObsCode,
                         ObsCategoryName,
                         ObsClassification,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ObsCode,
                         @ObsCategoryName,
                         @ObsClassification,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ObservationCategory 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ObsCode = @ObsCode,
                  ObsCategoryName = @ObsCategoryName,
                  ObsClassification = @ObsClassification,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region ObservationCategoryForm POST & PUT
        public static string CreateObservationCategoryForm => 
                    @"INSERT INTO [app].[ObservationCategory]
                      (
                          ObsCode,
                        ObsCategoryName,
                        ObsClassification,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ObsCode,
                        @ObsCategoryName,
                        @ObsClassification,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateObservationCategoryForm => 
                      @"UPDATE [app].ObservationCategory 
                        SET 
                           ObsCode = @ObsCode,
                           ObsCategoryName = @ObsCategoryName,
                           ObsClassification = @ObsClassification,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ObservationCategory]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ObservationCategory.*,
                         ObservationCategory.ObsCode,
                         ObservationCategory.ObsCategoryName,
                         ObservationCategory.ObsClassification,
                         ObservationCategory.IsActive
                    FROM [app].[ObservationCategory] ObservationCategory
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ObservationCategory.ID)
                     FROM [app].[ObservationCategory] ObservationCategory
                     
                     ";
        #endregion

        #region LIST PROFILE 1013
        public static string BaseQuery_ObservationCategoryListProfile => 
                  @"SELECT
                         DISTINCT ObservationCategory.ID,
                         ObservationCategory.ObsCode,
                         ObservationCategory.ObsCategoryName,
                         ObservationCategory.ObsClassification,
                         ObservationCategory.IsActive
                    FROM [app].[ObservationCategory] ObservationCategory
                    
                    ";
        public static string CountQuery_ObservationCategoryListProfile => 
                  @"SELECT COUNT(DISTINCT ObservationCategory.ID)
                    FROM [app].[ObservationCategory] ObservationCategory
                    
                    ";
        #endregion

    }
}
