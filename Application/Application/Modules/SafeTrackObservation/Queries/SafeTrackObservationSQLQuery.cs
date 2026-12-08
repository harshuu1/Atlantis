namespace Application.Modules.SafeTrackObservation.Queries
{
    public static class SafeTrackObservationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       SafeTrackObservation.*, 
                       STRING_AGG(CAST(t_ObservationTypes.ID AS VARCHAR(MAX)), ',') AS ObservationTypes_ObservationCategoryIds
                   FROM [app].SafeTrackObservation
                   
                   LEFT JOIN [app].SafeTrackObservation_ObservationTypes dtm_ObservationTypes 
                        ON dtm_ObservationTypes.SafeTrackObservationID = SafeTrackObservation.ID

                   LEFT JOIN [app].ObservationCategory t_ObservationTypes
                        ON t_ObservationTypes.ID = dtm_ObservationTypes.ObservationCategoryID
                   WHERE SafeTrackObservation.ID = @ID
                   GROUP BY SafeTrackObservation.ID, SafeTrackObservation.CreatedBy, SafeTrackObservation.ModifiedBy, SafeTrackObservation.CreatedDate, SafeTrackObservation.ModifiedDate, SafeTrackObservation.ObservationCode, SafeTrackObservation.ObservedDate, SafeTrackObservation.PlantId, SafeTrackObservation.SiteId, SafeTrackObservation.WorkLocationId, SafeTrackObservation.ObserverEmpId, SafeTrackObservation.ObsCategoryId, SafeTrackObservation.IsUnsafeAct, SafeTrackObservation.ImmediateActionTaken, SafeTrackObservation.ObservationNotes, SafeTrackObservation.ObsStatus, SafeTrackObservation.ObservationCode, SafeTrackObservation.ObservedDate, SafeTrackObservation.PlantId, SafeTrackObservation.SiteId, SafeTrackObservation.WorkLocationId, SafeTrackObservation.ObserverEmpId, SafeTrackObservation.ObsCategoryId, SafeTrackObservation.IsUnsafeAct, SafeTrackObservation.ImmediateActionTaken, SafeTrackObservation.ObservationNotes, SafeTrackObservation.ObsStatus";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].SafeTrackObservation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[SafeTrackObservation]
                      (
                          CreatedBy,
                         CreatedDate,
                         ObservationCode,
                         ObservedDate,
                         PlantId,
                         SiteId,
                         WorkLocationId,
                         ObserverEmpId,
                         ObsCategoryId,
                         IsUnsafeAct,
                         ImmediateActionTaken,
                         ObservationNotes,
                         ObsStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ObservationCode,
                         @ObservedDate,
                         @PlantId,
                         @SiteId,
                         @WorkLocationId,
                         @ObserverEmpId,
                         @ObsCategoryId,
                         @IsUnsafeAct,
                         @ImmediateActionTaken,
                         @ObservationNotes,
                         @ObsStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].SafeTrackObservation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ObservationCode = @ObservationCode,
                  ObservedDate = @ObservedDate,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  WorkLocationId = @WorkLocationId,
                  ObserverEmpId = @ObserverEmpId,
                  ObsCategoryId = @ObsCategoryId,
                  IsUnsafeAct = @IsUnsafeAct,
                  ImmediateActionTaken = @ImmediateActionTaken,
                  ObservationNotes = @ObservationNotes,
                  ObsStatus = @ObsStatus 
               WHERE ID = @ID";

        #endregion

        #region SafeTrackObservationForm POST & PUT
        public static string CreateSafeTrackObservationForm => 
                    @"INSERT INTO [app].[SafeTrackObservation]
                      (
                          ObservationCode,
                        ObservedDate,
                        PlantId,
                        SiteId,
                        WorkLocationId,
                        ObserverEmpId,
                        ObsCategoryId,
                        IsUnsafeAct,
                        ImmediateActionTaken,
                        ObservationNotes,
                        ObsStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ObservationCode,
                        @ObservedDate,
                        @PlantId,
                        @SiteId,
                        @WorkLocationId,
                        @ObserverEmpId,
                        @ObsCategoryId,
                        @IsUnsafeAct,
                        @ImmediateActionTaken,
                        @ObservationNotes,
                        @ObsStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateSafeTrackObservationForm => 
                      @"UPDATE [app].SafeTrackObservation 
                        SET 
                           ObservationCode = @ObservationCode,
                           ObservedDate = @ObservedDate,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           WorkLocationId = @WorkLocationId,
                           ObserverEmpId = @ObserverEmpId,
                           ObsCategoryId = @ObsCategoryId,
                           IsUnsafeAct = @IsUnsafeAct,
                           ImmediateActionTaken = @ImmediateActionTaken,
                           ObservationNotes = @ObservationNotes,
                           ObsStatus = @ObsStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[SafeTrackObservation]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries SafeTrackObservation_ObservationTypes
        public static string InsertSafeTrackObservation_ObservationTypesMappings => "INSERT INTO [app].[SafeTrackObservation_ObservationTypes] (SafeTrackObservationID, [ObservationCategoryID]) VALUES (@SafeTrackObservationID, @ObservationCategoryID)";
        public static string DeleteSafeTrackObservation_ObservationTypesMappingsBySafeTrackObservationId => "DELETE FROM [app].[SafeTrackObservation_ObservationTypes] WHERE SafeTrackObservationID = @SafeTrackObservationID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT SafeTrackObservation.*,
                         SafeTrackObservation.ObservationCode,
                         SafeTrackObservation.ObservedDate,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         WorkLocation_alias3.LocationName AS WorkLocationId_WorkLocation,
                         Employee_alias4.FirstName AS ObserverEmpId_Employee,
                         ObservationCategory_alias5.ObsCategoryName AS ObsCategoryId_ObservationCategory
                    FROM [app].[SafeTrackObservation] SafeTrackObservation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON SafeTrackObservation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON SafeTrackObservation.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON SafeTrackObservation.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON SafeTrackObservation.ObserverEmpId = Employee_alias4.ID
LEFT JOIN [app].[ObservationCategory] ObservationCategory_alias5 
                        ON SafeTrackObservation.ObsCategoryId = ObservationCategory_alias5.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT SafeTrackObservation.ID)
                     FROM [app].[SafeTrackObservation] SafeTrackObservation
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON SafeTrackObservation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                        ON SafeTrackObservation.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON SafeTrackObservation.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON SafeTrackObservation.ObserverEmpId = Employee_alias4.ID
LEFT JOIN [app].[ObservationCategory] ObservationCategory_alias5 
                        ON SafeTrackObservation.ObsCategoryId = ObservationCategory_alias5.ID
                     ";
        #endregion

        #region LIST PROFILE 1023
        public static string BaseQuery_SafeTrackObservationListProfile => 
                  @"SELECT
                         DISTINCT SafeTrackObservation.ID,
                         SafeTrackObservation.ObservationCode,
                         SafeTrackObservation.ObservedDate,
                         SafeTrackObservation.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         SafeTrackObservation.SiteId,
                         OperationalSite_alias2.SiteName AS SiteId_OperationalSite,
                         SafeTrackObservation.WorkLocationId,
                         WorkLocation_alias3.LocationName AS WorkLocationId_WorkLocation,
                         SafeTrackObservation.ObserverEmpId,
                         Employee_alias4.FirstName AS ObserverEmpId_Employee,
                         SafeTrackObservation.ObsCategoryId,
                         ObservationCategory_alias5.ObsCategoryName AS ObsCategoryId_ObservationCategory
                    FROM [app].[SafeTrackObservation] SafeTrackObservation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON SafeTrackObservation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON SafeTrackObservation.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON SafeTrackObservation.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON SafeTrackObservation.ObserverEmpId = Employee_alias4.ID
LEFT JOIN [app].[ObservationCategory] ObservationCategory_alias5 
                            ON SafeTrackObservation.ObsCategoryId = ObservationCategory_alias5.ID
                    ";
        public static string CountQuery_SafeTrackObservationListProfile => 
                  @"SELECT COUNT(DISTINCT SafeTrackObservation.ID)
                    FROM [app].[SafeTrackObservation] SafeTrackObservation
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON SafeTrackObservation.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias2 
                            ON SafeTrackObservation.SiteId = OperationalSite_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON SafeTrackObservation.WorkLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON SafeTrackObservation.ObserverEmpId = Employee_alias4.ID
LEFT JOIN [app].[ObservationCategory] ObservationCategory_alias5 
                            ON SafeTrackObservation.ObsCategoryId = ObservationCategory_alias5.ID
                    ";
        #endregion

    }
}
