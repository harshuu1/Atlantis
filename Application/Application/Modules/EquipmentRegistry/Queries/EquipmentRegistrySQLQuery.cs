namespace Application.Modules.EquipmentRegistry.Queries
{
    public static class EquipmentRegistrySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].EquipmentRegistry 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].EquipmentRegistry";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[EquipmentRegistry]
                      (
                          CreatedBy,
                         CreatedDate,
                         EquipmentCode,
                         AssetBarcode,
                         EquipmentName,
                         CategoryId,
                         PlantId,
                         SiteId,
                         SerialNumber,
                         LastInspectionDate,
                         NextDueDate,
                         ComplianceStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EquipmentCode,
                         @AssetBarcode,
                         @EquipmentName,
                         @CategoryId,
                         @PlantId,
                         @SiteId,
                         @SerialNumber,
                         @LastInspectionDate,
                         @NextDueDate,
                         @ComplianceStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].EquipmentRegistry 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EquipmentCode = @EquipmentCode,
                  AssetBarcode = @AssetBarcode,
                  EquipmentName = @EquipmentName,
                  CategoryId = @CategoryId,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  SerialNumber = @SerialNumber,
                  LastInspectionDate = @LastInspectionDate,
                  NextDueDate = @NextDueDate,
                  ComplianceStatus = @ComplianceStatus 
               WHERE ID = @ID";

        #endregion

        #region EquipmentRegistryForm POST & PUT
        public static string CreateEquipmentRegistryForm => 
                    @"INSERT INTO [app].[EquipmentRegistry]
                      (
                          EquipmentCode,
                        AssetBarcode,
                        EquipmentName,
                        CategoryId,
                        PlantId,
                        SiteId,
                        SerialNumber,
                        LastInspectionDate,
                        NextDueDate,
                        ComplianceStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EquipmentCode,
                        @AssetBarcode,
                        @EquipmentName,
                        @CategoryId,
                        @PlantId,
                        @SiteId,
                        @SerialNumber,
                        @LastInspectionDate,
                        @NextDueDate,
                        @ComplianceStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateEquipmentRegistryForm => 
                      @"UPDATE [app].EquipmentRegistry 
                        SET 
                           EquipmentCode = @EquipmentCode,
                           AssetBarcode = @AssetBarcode,
                           EquipmentName = @EquipmentName,
                           CategoryId = @CategoryId,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           SerialNumber = @SerialNumber,
                           LastInspectionDate = @LastInspectionDate,
                           NextDueDate = @NextDueDate,
                           ComplianceStatus = @ComplianceStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[EquipmentRegistry]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT EquipmentRegistry.*,
                         EquipmentRegistry.EquipmentCode,
                         EquipmentRegistry.EquipmentName,
                         EquipmentCategory_alias1.CategoryName AS CategoryId_EquipmentCategory,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         EquipmentRegistry.SerialNumber,
                         EquipmentRegistry.LastInspectionDate
                    FROM [app].[EquipmentRegistry] EquipmentRegistry
                    LEFT JOIN [app].[EquipmentCategory] EquipmentCategory_alias1 
                        ON EquipmentRegistry.CategoryId = EquipmentCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON EquipmentRegistry.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON EquipmentRegistry.SiteId = OperationalSite_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT EquipmentRegistry.ID)
                     FROM [app].[EquipmentRegistry] EquipmentRegistry
                     LEFT JOIN [app].[EquipmentCategory] EquipmentCategory_alias1 
                        ON EquipmentRegistry.CategoryId = EquipmentCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON EquipmentRegistry.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON EquipmentRegistry.SiteId = OperationalSite_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1035
        public static string BaseQuery_EquipmentRegistryListProfile => 
                  @"SELECT
                         DISTINCT EquipmentRegistry.ID,
                         EquipmentRegistry.EquipmentCode,
                         EquipmentRegistry.EquipmentName,
                         EquipmentRegistry.CategoryId,
                         EquipmentCategory_alias1.CategoryName AS CategoryId_EquipmentCategory,
                         EquipmentRegistry.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         EquipmentRegistry.SiteId,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         EquipmentRegistry.SerialNumber,
                         EquipmentRegistry.LastInspectionDate
                    FROM [app].[EquipmentRegistry] EquipmentRegistry
                    LEFT JOIN [app].[EquipmentCategory] EquipmentCategory_alias1 
                            ON EquipmentRegistry.CategoryId = EquipmentCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON EquipmentRegistry.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON EquipmentRegistry.SiteId = OperationalSite_alias3.ID
                    ";
        public static string CountQuery_EquipmentRegistryListProfile => 
                  @"SELECT COUNT(DISTINCT EquipmentRegistry.ID)
                    FROM [app].[EquipmentRegistry] EquipmentRegistry
                    LEFT JOIN [app].[EquipmentCategory] EquipmentCategory_alias1 
                            ON EquipmentRegistry.CategoryId = EquipmentCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON EquipmentRegistry.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON EquipmentRegistry.SiteId = OperationalSite_alias3.ID
                    ";
        #endregion

    }
}
