namespace Application.Modules.HseIncident.Queries
{
    public static class HseIncidentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].HseIncident 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HseIncident";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HseIncident]
                      (
                          CreatedBy,
                         CreatedDate,
                         EventNumber,
                         EventDate,
                         SummaryTitle,
                         PlantId,
                         SiteId,
                         WorkLocationId,
                         IncidentCategoryId,
                         ReportedByEmpId,
                         IncidentDescription,
                         ImmediateActions,
                         SeverityLevel,
                         LikelihoodLevel,
                         CalculatedRiskScore,
                         IsHighPotential,
                         MedicalLogRequired,
                         IncidentStatus,
                         ReporterSignature
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EventNumber,
                         @EventDate,
                         @SummaryTitle,
                         @PlantId,
                         @SiteId,
                         @WorkLocationId,
                         @IncidentCategoryId,
                         @ReportedByEmpId,
                         @IncidentDescription,
                         @ImmediateActions,
                         @SeverityLevel,
                         @LikelihoodLevel,
                         @CalculatedRiskScore,
                         @IsHighPotential,
                         @MedicalLogRequired,
                         @IncidentStatus,
                         @ReporterSignature
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HseIncident 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EventNumber = @EventNumber,
                  EventDate = @EventDate,
                  SummaryTitle = @SummaryTitle,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  WorkLocationId = @WorkLocationId,
                  IncidentCategoryId = @IncidentCategoryId,
                  ReportedByEmpId = @ReportedByEmpId,
                  IncidentDescription = @IncidentDescription,
                  ImmediateActions = @ImmediateActions,
                  SeverityLevel = @SeverityLevel,
                  LikelihoodLevel = @LikelihoodLevel,
                  CalculatedRiskScore = @CalculatedRiskScore,
                  IsHighPotential = @IsHighPotential,
                  MedicalLogRequired = @MedicalLogRequired,
                  IncidentStatus = @IncidentStatus,
                  ReporterSignature = @ReporterSignature 
               WHERE ID = @ID";

        #endregion

        #region HseIncidentForm POST & PUT
        public static string CreateHseIncidentForm => 
                    @"INSERT INTO [app].[HseIncident]
                      (
                          EventNumber,
                        EventDate,
                        SummaryTitle,
                        PlantId,
                        SiteId,
                        WorkLocationId,
                        IncidentCategoryId,
                        ReportedByEmpId,
                        IncidentDescription,
                        ImmediateActions,
                        SeverityLevel,
                        LikelihoodLevel,
                        CalculatedRiskScore,
                        IsHighPotential,
                        MedicalLogRequired,
                        IncidentStatus,
                        ReporterSignature,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EventNumber,
                        @EventDate,
                        @SummaryTitle,
                        @PlantId,
                        @SiteId,
                        @WorkLocationId,
                        @IncidentCategoryId,
                        @ReportedByEmpId,
                        @IncidentDescription,
                        @ImmediateActions,
                        @SeverityLevel,
                        @LikelihoodLevel,
                        @CalculatedRiskScore,
                        @IsHighPotential,
                        @MedicalLogRequired,
                        @IncidentStatus,
                        @ReporterSignature,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHseIncidentForm => 
                      @"UPDATE [app].HseIncident 
                        SET 
                           EventNumber = @EventNumber,
                           EventDate = @EventDate,
                           SummaryTitle = @SummaryTitle,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           WorkLocationId = @WorkLocationId,
                           IncidentCategoryId = @IncidentCategoryId,
                           ReportedByEmpId = @ReportedByEmpId,
                           IncidentDescription = @IncidentDescription,
                           ImmediateActions = @ImmediateActions,
                           SeverityLevel = @SeverityLevel,
                           LikelihoodLevel = @LikelihoodLevel,
                           CalculatedRiskScore = @CalculatedRiskScore,
                           IsHighPotential = @IsHighPotential,
                           MedicalLogRequired = @MedicalLogRequired,
                           IncidentStatus = @IncidentStatus,
                           ReporterSignature = @ReporterSignature,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HseIncident]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HseIncident.*,
                         HseIncident.EventNumber,
                         HseIncident.EventDate,
                         HseIncident.SummaryTitle,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         WorkLocation_alias3.LocationName AS WorkLocationId_WorkLocation,
                         IncidentCategory_alias4.CategoryName AS IncidentCategoryId_IncidentCategory
                    FROM [app].[HseIncident] HseIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON HseIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON HseIncident.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON HseIncident.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias4 
                        ON HseIncident.IncidentCategoryId = IncidentCategory_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HseIncident.ID)
                     FROM [app].[HseIncident] HseIncident
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON HseIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON HseIncident.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON HseIncident.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias4 
                        ON HseIncident.IncidentCategoryId = IncidentCategory_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 1018
        public static string BaseQuery_HseIncidentListProfile => 
                  @"SELECT
                         DISTINCT HseIncident.ID,
                         HseIncident.EventNumber,
                         HseIncident.EventDate,
                         HseIncident.SummaryTitle,
                         HseIncident.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         HseIncident.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         HseIncident.WorkLocationId,
                         WorkLocation_alias3.LocationName AS WorkLocationId_WorkLocation,
                         HseIncident.IncidentCategoryId,
                         IncidentCategory_alias4.CategoryName AS IncidentCategoryId_IncidentCategory
                    FROM [app].[HseIncident] HseIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON HseIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON HseIncident.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON HseIncident.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias4 
                            ON HseIncident.IncidentCategoryId = IncidentCategory_alias4.ID
                    ";
        public static string CountQuery_HseIncidentListProfile => 
                  @"SELECT COUNT(DISTINCT HseIncident.ID)
                    FROM [app].[HseIncident] HseIncident
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON HseIncident.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON HseIncident.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON HseIncident.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias4 
                            ON HseIncident.IncidentCategoryId = IncidentCategory_alias4.ID
                    ";
        #endregion

    }
}
