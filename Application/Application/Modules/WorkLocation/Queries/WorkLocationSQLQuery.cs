namespace Application.Modules.WorkLocation.Queries
{
    public static class WorkLocationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].WorkLocation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].WorkLocation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[WorkLocation]
                      (
                          CreatedBy,
                         CreatedDate,
                         LocationCode,
                         LocationName,
                         PlantId,
                         SiteId,
                         ZoneHazardClass,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @LocationCode,
                         @LocationName,
                         @PlantId,
                         @SiteId,
                         @ZoneHazardClass,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].WorkLocation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  LocationCode = @LocationCode,
                  LocationName = @LocationName,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  ZoneHazardClass = @ZoneHazardClass,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region WorkLocationForm POST & PUT
        public static string CreateWorkLocationForm => 
                    @"INSERT INTO [app].[WorkLocation]
                      (
                          LocationCode,
                        LocationName,
                        PlantId,
                        SiteId,
                        ZoneHazardClass,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @LocationCode,
                        @LocationName,
                        @PlantId,
                        @SiteId,
                        @ZoneHazardClass,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateWorkLocationForm => 
                      @"UPDATE [app].WorkLocation 
                        SET 
                           LocationCode = @LocationCode,
                           LocationName = @LocationName,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           ZoneHazardClass = @ZoneHazardClass,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[WorkLocation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT WorkLocation.*,
                         WorkLocation.LocationCode,
                         WorkLocation.LocationName,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         WorkLocation.ZoneHazardClass,
                         WorkLocation.IsActive
                    FROM [app].[WorkLocation] WorkLocation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON WorkLocation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON WorkLocation.SiteId = OperationalSite_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT WorkLocation.ID)
                     FROM [app].[WorkLocation] WorkLocation
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON WorkLocation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON WorkLocation.SiteId = OperationalSite_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1005
        public static string BaseQuery_WorkLocationListProfile => 
                  @"SELECT
                         DISTINCT WorkLocation.ID,
                         WorkLocation.LocationCode,
                         WorkLocation.LocationName,
                         WorkLocation.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         WorkLocation.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         WorkLocation.ZoneHazardClass,
                         WorkLocation.IsActive
                    FROM [app].[WorkLocation] WorkLocation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON WorkLocation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON WorkLocation.SiteId = OperationalSite_alias2.ID
                    ";
        public static string CountQuery_WorkLocationListProfile => 
                  @"SELECT COUNT(DISTINCT WorkLocation.ID)
                    FROM [app].[WorkLocation] WorkLocation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON WorkLocation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON WorkLocation.SiteId = OperationalSite_alias2.ID
                    ";
        #endregion

    }
}
