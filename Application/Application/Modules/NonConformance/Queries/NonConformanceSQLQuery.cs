namespace Application.Modules.NonConformance.Queries
{
    public static class NonConformanceSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].NonConformance 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].NonConformance";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[NonConformance]
                      (
                          CreatedBy,
                         CreatedDate,
                         NcNumber,
                         PlantId,
                         SiteId,
                         NcCategoryId,
                         AffectedSystem,
                         OwnerEmpId,
                         PossibleCauseId,
                         NcDescription,
                         ImmediateContainment,
                         NcStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @NcNumber,
                         @PlantId,
                         @SiteId,
                         @NcCategoryId,
                         @AffectedSystem,
                         @OwnerEmpId,
                         @PossibleCauseId,
                         @NcDescription,
                         @ImmediateContainment,
                         @NcStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].NonConformance 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  NcNumber = @NcNumber,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  NcCategoryId = @NcCategoryId,
                  AffectedSystem = @AffectedSystem,
                  OwnerEmpId = @OwnerEmpId,
                  PossibleCauseId = @PossibleCauseId,
                  NcDescription = @NcDescription,
                  ImmediateContainment = @ImmediateContainment,
                  NcStatus = @NcStatus 
               WHERE ID = @ID";

        #endregion

        #region NonConformanceForm POST & PUT
        public static string CreateNonConformanceForm => 
                    @"INSERT INTO [app].[NonConformance]
                      (
                          NcNumber,
                        PlantId,
                        SiteId,
                        NcCategoryId,
                        AffectedSystem,
                        OwnerEmpId,
                        PossibleCauseId,
                        NcDescription,
                        ImmediateContainment,
                        NcStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @NcNumber,
                        @PlantId,
                        @SiteId,
                        @NcCategoryId,
                        @AffectedSystem,
                        @OwnerEmpId,
                        @PossibleCauseId,
                        @NcDescription,
                        @ImmediateContainment,
                        @NcStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateNonConformanceForm => 
                      @"UPDATE [app].NonConformance 
                        SET 
                           NcNumber = @NcNumber,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           NcCategoryId = @NcCategoryId,
                           AffectedSystem = @AffectedSystem,
                           OwnerEmpId = @OwnerEmpId,
                           PossibleCauseId = @PossibleCauseId,
                           NcDescription = @NcDescription,
                           ImmediateContainment = @ImmediateContainment,
                           NcStatus = @NcStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[NonConformance]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT NonConformance.*,
                         NonConformance.NcNumber,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         IncidentCategory_alias3.CategoryName AS NcCategoryId_IncidentCategory,
                         NonConformance.AffectedSystem,
                         Employee_alias4.FirstName AS OwnerEmpId_Employee,
                         RootCauseFactor_alias5.FactorName AS PossibleCauseId_RootCauseFactor
                    FROM [app].[NonConformance] NonConformance
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON NonConformance.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON NonConformance.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                        ON NonConformance.NcCategoryId = IncidentCategory_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON NonConformance.OwnerEmpId = Employee_alias4.ID
LEFT JOIN [app].[RootCauseFactor] RootCauseFactor_alias5 
                        ON NonConformance.PossibleCauseId = RootCauseFactor_alias5.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT NonConformance.ID)
                     FROM [app].[NonConformance] NonConformance
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON NonConformance.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON NonConformance.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                        ON NonConformance.NcCategoryId = IncidentCategory_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON NonConformance.OwnerEmpId = Employee_alias4.ID
LEFT JOIN [app].[RootCauseFactor] RootCauseFactor_alias5 
                        ON NonConformance.PossibleCauseId = RootCauseFactor_alias5.ID
                     ";
        #endregion

        #region LIST PROFILE 1037
        public static string BaseQuery_NonConformanceListProfile => 
                  @"SELECT
                         DISTINCT NonConformance.ID,
                         NonConformance.NcNumber,
                         NonConformance.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         NonConformance.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         NonConformance.NcCategoryId,
                         IncidentCategory_alias3.CategoryName AS NcCategoryId_IncidentCategory,
                         NonConformance.AffectedSystem,
                         NonConformance.OwnerEmpId,
                         Employee_alias4.FirstName AS OwnerEmpId_Employee,
                         NonConformance.PossibleCauseId,
                         RootCauseFactor_alias5.FactorName AS PossibleCauseId_RootCauseFactor
                    FROM [app].[NonConformance] NonConformance
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON NonConformance.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON NonConformance.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                            ON NonConformance.NcCategoryId = IncidentCategory_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON NonConformance.OwnerEmpId = Employee_alias4.ID
LEFT JOIN [app].[RootCauseFactor] RootCauseFactor_alias5 
                            ON NonConformance.PossibleCauseId = RootCauseFactor_alias5.ID
                    ";
        public static string CountQuery_NonConformanceListProfile => 
                  @"SELECT COUNT(DISTINCT NonConformance.ID)
                    FROM [app].[NonConformance] NonConformance
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON NonConformance.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON NonConformance.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                            ON NonConformance.NcCategoryId = IncidentCategory_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON NonConformance.OwnerEmpId = Employee_alias4.ID
LEFT JOIN [app].[RootCauseFactor] RootCauseFactor_alias5 
                            ON NonConformance.PossibleCauseId = RootCauseFactor_alias5.ID
                    ";
        #endregion

    }
}
