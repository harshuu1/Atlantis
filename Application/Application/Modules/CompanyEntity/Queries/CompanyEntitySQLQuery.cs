namespace Application.Modules.CompanyEntity.Queries
{
    public static class CompanyEntitySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].CompanyEntity 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].CompanyEntity";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[CompanyEntity]
                      (
                          CreatedBy,
                         CreatedDate,
                         CompanyCode,
                         CompanyName,
                         IndustrySector,
                         TenantKey,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CompanyCode,
                         @CompanyName,
                         @IndustrySector,
                         @TenantKey,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].CompanyEntity 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CompanyCode = @CompanyCode,
                  CompanyName = @CompanyName,
                  IndustrySector = @IndustrySector,
                  TenantKey = @TenantKey,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region CompanyEntityForm POST & PUT
        public static string CreateCompanyEntityForm => 
                    @"INSERT INTO [app].[CompanyEntity]
                      (
                          CompanyCode,
                        CompanyName,
                        IndustrySector,
                        TenantKey,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CompanyCode,
                        @CompanyName,
                        @IndustrySector,
                        @TenantKey,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCompanyEntityForm => 
                      @"UPDATE [app].CompanyEntity 
                        SET 
                           CompanyCode = @CompanyCode,
                           CompanyName = @CompanyName,
                           IndustrySector = @IndustrySector,
                           TenantKey = @TenantKey,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[CompanyEntity]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT CompanyEntity.*,
                         CompanyEntity.CompanyCode,
                         CompanyEntity.CompanyName,
                         CompanyEntity.IndustrySector,
                         CompanyEntity.TenantKey,
                         CompanyEntity.IsActive
                    FROM [app].[CompanyEntity] CompanyEntity
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT CompanyEntity.ID)
                     FROM [app].[CompanyEntity] CompanyEntity
                     
                     ";
        #endregion

        #region LIST PROFILE 1002
        public static string BaseQuery_CompanyEntityListProfile => 
                  @"SELECT
                         DISTINCT CompanyEntity.ID,
                         CompanyEntity.CompanyCode,
                         CompanyEntity.CompanyName,
                         CompanyEntity.IndustrySector,
                         CompanyEntity.TenantKey,
                         CompanyEntity.IsActive
                    FROM [app].[CompanyEntity] CompanyEntity
                    
                    ";
        public static string CountQuery_CompanyEntityListProfile => 
                  @"SELECT COUNT(DISTINCT CompanyEntity.ID)
                    FROM [app].[CompanyEntity] CompanyEntity
                    
                    ";
        #endregion

    }
}
