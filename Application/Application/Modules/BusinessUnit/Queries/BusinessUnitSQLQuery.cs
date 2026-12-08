namespace Application.Modules.BusinessUnit.Queries
{
    public static class BusinessUnitSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].BusinessUnit 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].BusinessUnit";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[BusinessUnit]
                      (
                          CreatedBy,
                         CreatedDate,
                         BuCode,
                         BuName,
                         CompanyId,
                         RegionName,
                         CountryName,
                         ManagerEmail,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @BuCode,
                         @BuName,
                         @CompanyId,
                         @RegionName,
                         @CountryName,
                         @ManagerEmail,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].BusinessUnit 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  BuCode = @BuCode,
                  BuName = @BuName,
                  CompanyId = @CompanyId,
                  RegionName = @RegionName,
                  CountryName = @CountryName,
                  ManagerEmail = @ManagerEmail,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region BusinessUnitForm POST & PUT
        public static string CreateBusinessUnitForm => 
                    @"INSERT INTO [app].[BusinessUnit]
                      (
                          BuCode,
                        BuName,
                        CompanyId,
                        RegionName,
                        CountryName,
                        ManagerEmail,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @BuCode,
                        @BuName,
                        @CompanyId,
                        @RegionName,
                        @CountryName,
                        @ManagerEmail,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateBusinessUnitForm => 
                      @"UPDATE [app].BusinessUnit 
                        SET 
                           BuCode = @BuCode,
                           BuName = @BuName,
                           CompanyId = @CompanyId,
                           RegionName = @RegionName,
                           CountryName = @CountryName,
                           ManagerEmail = @ManagerEmail,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[BusinessUnit]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT BusinessUnit.*,
                         BusinessUnit.BuCode,
                         BusinessUnit.BuName,
                         CompanyEntity_alias1.CompanyName AS CompanyId_CompanyEntity,
                         BusinessUnit.RegionName,
                         BusinessUnit.CountryName,
                         BusinessUnit.ManagerEmail,
                         BusinessUnit.IsActive
                    FROM [app].[BusinessUnit] BusinessUnit
                    LEFT JOIN [app].[CompanyEntity] CompanyEntity_alias1 
                        ON BusinessUnit.CompanyId = CompanyEntity_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT BusinessUnit.ID)
                     FROM [app].[BusinessUnit] BusinessUnit
                     LEFT JOIN [app].[CompanyEntity] CompanyEntity_alias1 
                        ON BusinessUnit.CompanyId = CompanyEntity_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1003
        public static string BaseQuery_BusinessUnitListProfile => 
                  @"SELECT
                         DISTINCT BusinessUnit.ID,
                         BusinessUnit.BuCode,
                         BusinessUnit.BuName,
                         BusinessUnit.CompanyId,
                         CompanyEntity_alias1.CompanyName AS CompanyId_CompanyEntity,
                         BusinessUnit.RegionName,
                         BusinessUnit.CountryName,
                         BusinessUnit.ManagerEmail,
                         BusinessUnit.IsActive
                    FROM [app].[BusinessUnit] BusinessUnit
                    LEFT JOIN [app].[CompanyEntity] CompanyEntity_alias1 
                            ON BusinessUnit.CompanyId = CompanyEntity_alias1.ID
                    ";
        public static string CountQuery_BusinessUnitListProfile => 
                  @"SELECT COUNT(DISTINCT BusinessUnit.ID)
                    FROM [app].[BusinessUnit] BusinessUnit
                    LEFT JOIN [app].[CompanyEntity] CompanyEntity_alias1 
                            ON BusinessUnit.CompanyId = CompanyEntity_alias1.ID
                    ";
        #endregion

    }
}
