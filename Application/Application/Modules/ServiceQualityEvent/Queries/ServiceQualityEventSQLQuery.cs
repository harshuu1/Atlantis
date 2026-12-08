namespace Application.Modules.ServiceQualityEvent.Queries
{
    public static class ServiceQualityEventSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ServiceQualityEvent 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ServiceQualityEvent";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ServiceQualityEvent]
                      (
                          CreatedBy,
                         CreatedDate,
                         SqNumber,
                         EventDate,
                         PlantId,
                         SiteId,
                         SqCategoryId,
                         FailureType,
                         NonProductiveHours,
                         HourlyRate,
                         EstimatedImpactCost,
                         RootCauseId,
                         EventSummary,
                         SqStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SqNumber,
                         @EventDate,
                         @PlantId,
                         @SiteId,
                         @SqCategoryId,
                         @FailureType,
                         @NonProductiveHours,
                         @HourlyRate,
                         @EstimatedImpactCost,
                         @RootCauseId,
                         @EventSummary,
                         @SqStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ServiceQualityEvent 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SqNumber = @SqNumber,
                  EventDate = @EventDate,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  SqCategoryId = @SqCategoryId,
                  FailureType = @FailureType,
                  NonProductiveHours = @NonProductiveHours,
                  HourlyRate = @HourlyRate,
                  EstimatedImpactCost = @EstimatedImpactCost,
                  RootCauseId = @RootCauseId,
                  EventSummary = @EventSummary,
                  SqStatus = @SqStatus 
               WHERE ID = @ID";

        #endregion

        #region ServiceQualityEventForm POST & PUT
        public static string CreateServiceQualityEventForm => 
                    @"INSERT INTO [app].[ServiceQualityEvent]
                      (
                          SqNumber,
                        EventDate,
                        PlantId,
                        SiteId,
                        SqCategoryId,
                        FailureType,
                        NonProductiveHours,
                        HourlyRate,
                        EstimatedImpactCost,
                        RootCauseId,
                        EventSummary,
                        SqStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SqNumber,
                        @EventDate,
                        @PlantId,
                        @SiteId,
                        @SqCategoryId,
                        @FailureType,
                        @NonProductiveHours,
                        @HourlyRate,
                        @EstimatedImpactCost,
                        @RootCauseId,
                        @EventSummary,
                        @SqStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateServiceQualityEventForm => 
                      @"UPDATE [app].ServiceQualityEvent 
                        SET 
                           SqNumber = @SqNumber,
                           EventDate = @EventDate,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           SqCategoryId = @SqCategoryId,
                           FailureType = @FailureType,
                           NonProductiveHours = @NonProductiveHours,
                           HourlyRate = @HourlyRate,
                           EstimatedImpactCost = @EstimatedImpactCost,
                           RootCauseId = @RootCauseId,
                           EventSummary = @EventSummary,
                           SqStatus = @SqStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ServiceQualityEvent]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ServiceQualityEvent.*,
                         ServiceQualityEvent.SqNumber,
                         ServiceQualityEvent.EventDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         IncidentCategory_alias3.CategoryName AS SqCategoryId_IncidentCategory,
                         ServiceQualityEvent.FailureType,
                         ServiceQualityEvent.NonProductiveHours
                    FROM [app].[ServiceQualityEvent] ServiceQualityEvent
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ServiceQualityEvent.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON ServiceQualityEvent.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                        ON ServiceQualityEvent.SqCategoryId = IncidentCategory_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ServiceQualityEvent.ID)
                     FROM [app].[ServiceQualityEvent] ServiceQualityEvent
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ServiceQualityEvent.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON ServiceQualityEvent.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                        ON ServiceQualityEvent.SqCategoryId = IncidentCategory_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1022
        public static string BaseQuery_ServiceQualityEventListProfile => 
                  @"SELECT
                         DISTINCT ServiceQualityEvent.ID,
                         ServiceQualityEvent.SqNumber,
                         ServiceQualityEvent.EventDate,
                         ServiceQualityEvent.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         ServiceQualityEvent.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         ServiceQualityEvent.SqCategoryId,
                         IncidentCategory_alias3.CategoryName AS SqCategoryId_IncidentCategory,
                         ServiceQualityEvent.FailureType,
                         ServiceQualityEvent.NonProductiveHours
                    FROM [app].[ServiceQualityEvent] ServiceQualityEvent
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ServiceQualityEvent.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON ServiceQualityEvent.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                            ON ServiceQualityEvent.SqCategoryId = IncidentCategory_alias3.ID
                    ";
        public static string CountQuery_ServiceQualityEventListProfile => 
                  @"SELECT COUNT(DISTINCT ServiceQualityEvent.ID)
                    FROM [app].[ServiceQualityEvent] ServiceQualityEvent
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ServiceQualityEvent.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON ServiceQualityEvent.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[IncidentCategory] IncidentCategory_alias3 
                            ON ServiceQualityEvent.SqCategoryId = IncidentCategory_alias3.ID
                    ";
        #endregion

    }
}
