namespace Application.Modules.OperationalSite.Queries
{
    public static class OperationalSiteSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].OperationalSite 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].OperationalSite";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[OperationalSite]
                      (
                          CreatedBy,
                         CreatedDate,
                         SiteCode,
                         SiteName,
                         PlantId,
                         SiteType,
                         GeoCoordinates,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SiteCode,
                         @SiteName,
                         @PlantId,
                         @SiteType,
                         @GeoCoordinates,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].OperationalSite 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SiteCode = @SiteCode,
                  SiteName = @SiteName,
                  PlantId = @PlantId,
                  SiteType = @SiteType,
                  GeoCoordinates = @GeoCoordinates,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region OperationalSiteForm POST & PUT
        public static string CreateOperationalSiteForm => 
                    @"INSERT INTO [app].[OperationalSite]
                      (
                          SiteCode,
                        SiteName,
                        PlantId,
                        SiteType,
                        GeoCoordinates,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SiteCode,
                        @SiteName,
                        @PlantId,
                        @SiteType,
                        @GeoCoordinates,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateOperationalSiteForm => 
                      @"UPDATE [app].OperationalSite 
                        SET 
                           SiteCode = @SiteCode,
                           SiteName = @SiteName,
                           PlantId = @PlantId,
                           SiteType = @SiteType,
                           GeoCoordinates = @GeoCoordinates,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[OperationalSite]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT OperationalSite.*,
                         OperationalSite.SiteCode,
                         OperationalSite.SiteName,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite.SiteType,
                         OperationalSite.GeoCoordinates,
                         OperationalSite.IsActive
                    FROM [app].[OperationalSite] OperationalSite
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON OperationalSite.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT OperationalSite.ID)
                     FROM [app].[OperationalSite] OperationalSite
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON OperationalSite.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1004
        public static string BaseQuery_OperationalSiteListProfile => 
                  @"SELECT
                         DISTINCT OperationalSite.ID,
                         OperationalSite.SiteCode,
                         OperationalSite.SiteName,
                         OperationalSite.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite.SiteType,
                         OperationalSite.GeoCoordinates,
                         OperationalSite.IsActive
                    FROM [app].[OperationalSite] OperationalSite
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON OperationalSite.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_OperationalSiteListProfile => 
                  @"SELECT COUNT(DISTINCT OperationalSite.ID)
                    FROM [app].[OperationalSite] OperationalSite
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON OperationalSite.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
