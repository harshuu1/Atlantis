namespace Application.Modules.JourneyPlan.Queries
{
    public static class JourneyPlanSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].JourneyPlan 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].JourneyPlan";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[JourneyPlan]
                      (
                          CreatedBy,
                         CreatedDate,
                         JourneyNumber,
                         TripPassBarcode,
                         PlantId,
                         VehicleId,
                         PrimaryDriverEmpId,
                         DestinationManagerEmpId,
                         DeparturePoint,
                         DestinationPoint,
                         DepartureTime,
                         PlannedArrivalTime,
                         ActualArrivalTime,
                         EstimatedDistanceKm,
                         NightDrivingApproved,
                         PreTripCheckPassed,
                         JourneyStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @JourneyNumber,
                         @TripPassBarcode,
                         @PlantId,
                         @VehicleId,
                         @PrimaryDriverEmpId,
                         @DestinationManagerEmpId,
                         @DeparturePoint,
                         @DestinationPoint,
                         @DepartureTime,
                         @PlannedArrivalTime,
                         @ActualArrivalTime,
                         @EstimatedDistanceKm,
                         @NightDrivingApproved,
                         @PreTripCheckPassed,
                         @JourneyStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].JourneyPlan 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  JourneyNumber = @JourneyNumber,
                  TripPassBarcode = @TripPassBarcode,
                  PlantId = @PlantId,
                  VehicleId = @VehicleId,
                  PrimaryDriverEmpId = @PrimaryDriverEmpId,
                  DestinationManagerEmpId = @DestinationManagerEmpId,
                  DeparturePoint = @DeparturePoint,
                  DestinationPoint = @DestinationPoint,
                  DepartureTime = @DepartureTime,
                  PlannedArrivalTime = @PlannedArrivalTime,
                  ActualArrivalTime = @ActualArrivalTime,
                  EstimatedDistanceKm = @EstimatedDistanceKm,
                  NightDrivingApproved = @NightDrivingApproved,
                  PreTripCheckPassed = @PreTripCheckPassed,
                  JourneyStatus = @JourneyStatus 
               WHERE ID = @ID";

        #endregion

        #region JourneyPlanForm POST & PUT
        public static string CreateJourneyPlanForm => 
                    @"INSERT INTO [app].[JourneyPlan]
                      (
                          JourneyNumber,
                        TripPassBarcode,
                        PlantId,
                        VehicleId,
                        PrimaryDriverEmpId,
                        DestinationManagerEmpId,
                        DeparturePoint,
                        DestinationPoint,
                        DepartureTime,
                        PlannedArrivalTime,
                        ActualArrivalTime,
                        EstimatedDistanceKm,
                        NightDrivingApproved,
                        PreTripCheckPassed,
                        JourneyStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @JourneyNumber,
                        @TripPassBarcode,
                        @PlantId,
                        @VehicleId,
                        @PrimaryDriverEmpId,
                        @DestinationManagerEmpId,
                        @DeparturePoint,
                        @DestinationPoint,
                        @DepartureTime,
                        @PlannedArrivalTime,
                        @ActualArrivalTime,
                        @EstimatedDistanceKm,
                        @NightDrivingApproved,
                        @PreTripCheckPassed,
                        @JourneyStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateJourneyPlanForm => 
                      @"UPDATE [app].JourneyPlan 
                        SET 
                           JourneyNumber = @JourneyNumber,
                           TripPassBarcode = @TripPassBarcode,
                           PlantId = @PlantId,
                           VehicleId = @VehicleId,
                           PrimaryDriverEmpId = @PrimaryDriverEmpId,
                           DestinationManagerEmpId = @DestinationManagerEmpId,
                           DeparturePoint = @DeparturePoint,
                           DestinationPoint = @DestinationPoint,
                           DepartureTime = @DepartureTime,
                           PlannedArrivalTime = @PlannedArrivalTime,
                           ActualArrivalTime = @ActualArrivalTime,
                           EstimatedDistanceKm = @EstimatedDistanceKm,
                           NightDrivingApproved = @NightDrivingApproved,
                           PreTripCheckPassed = @PreTripCheckPassed,
                           JourneyStatus = @JourneyStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[JourneyPlan]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT JourneyPlan.*,
                         JourneyPlan.JourneyNumber,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         JourneyVehicle_alias2.RegistrationNo AS VehicleId_JourneyVehicle,
                         Employee_alias3.FirstName AS PrimaryDriverEmpId_Employee,
                         Employee_alias4.FirstName AS DestinationManagerEmpId_Employee,
                         JourneyPlan.DeparturePoint,
                         JourneyPlan.DestinationPoint
                    FROM [app].[JourneyPlan] JourneyPlan
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON JourneyPlan.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[JourneyVehicle] JourneyVehicle_alias2 
                        ON JourneyPlan.VehicleId = JourneyVehicle_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON JourneyPlan.PrimaryDriverEmpId = Employee_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON JourneyPlan.DestinationManagerEmpId = Employee_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT JourneyPlan.ID)
                     FROM [app].[JourneyPlan] JourneyPlan
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON JourneyPlan.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[JourneyVehicle] JourneyVehicle_alias2 
                        ON JourneyPlan.VehicleId = JourneyVehicle_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON JourneyPlan.PrimaryDriverEmpId = Employee_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON JourneyPlan.DestinationManagerEmpId = Employee_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 1032
        public static string BaseQuery_JourneyPlanListProfile => 
                  @"SELECT
                         DISTINCT JourneyPlan.ID,
                         JourneyPlan.JourneyNumber,
                         JourneyPlan.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         JourneyPlan.VehicleId,
                         JourneyVehicle_alias2.RegistrationNo AS VehicleId_JourneyVehicle,
                         JourneyPlan.PrimaryDriverEmpId,
                         Employee_alias3.FirstName AS PrimaryDriverEmpId_Employee,
                         JourneyPlan.DestinationManagerEmpId,
                         Employee_alias4.FirstName AS DestinationManagerEmpId_Employee,
                         JourneyPlan.DeparturePoint,
                         JourneyPlan.DestinationPoint
                    FROM [app].[JourneyPlan] JourneyPlan
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON JourneyPlan.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[JourneyVehicle] JourneyVehicle_alias2 
                            ON JourneyPlan.VehicleId = JourneyVehicle_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON JourneyPlan.PrimaryDriverEmpId = Employee_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON JourneyPlan.DestinationManagerEmpId = Employee_alias4.ID
                    ";
        public static string CountQuery_JourneyPlanListProfile => 
                  @"SELECT COUNT(DISTINCT JourneyPlan.ID)
                    FROM [app].[JourneyPlan] JourneyPlan
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON JourneyPlan.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[JourneyVehicle] JourneyVehicle_alias2 
                            ON JourneyPlan.VehicleId = JourneyVehicle_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON JourneyPlan.PrimaryDriverEmpId = Employee_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON JourneyPlan.DestinationManagerEmpId = Employee_alias4.ID
                    ";
        #endregion

    }
}
