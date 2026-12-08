namespace Application.Modules.JourneyVehicle.Queries
{
    public static class JourneyVehicleSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].JourneyVehicle 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].JourneyVehicle";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[JourneyVehicle]
                      (
                          CreatedBy,
                         CreatedDate,
                         VehicleCode,
                         RegistrationNo,
                         VehicleType,
                         PlantId,
                         MaxLoadKg,
                         CurrentOdometerKm,
                         IsRoadworthy
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @VehicleCode,
                         @RegistrationNo,
                         @VehicleType,
                         @PlantId,
                         @MaxLoadKg,
                         @CurrentOdometerKm,
                         @IsRoadworthy
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].JourneyVehicle 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  VehicleCode = @VehicleCode,
                  RegistrationNo = @RegistrationNo,
                  VehicleType = @VehicleType,
                  PlantId = @PlantId,
                  MaxLoadKg = @MaxLoadKg,
                  CurrentOdometerKm = @CurrentOdometerKm,
                  IsRoadworthy = @IsRoadworthy 
               WHERE ID = @ID";

        #endregion

        #region JourneyVehicleForm POST & PUT
        public static string CreateJourneyVehicleForm => 
                    @"INSERT INTO [app].[JourneyVehicle]
                      (
                          VehicleCode,
                        RegistrationNo,
                        VehicleType,
                        PlantId,
                        MaxLoadKg,
                        CurrentOdometerKm,
                        IsRoadworthy,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @VehicleCode,
                        @RegistrationNo,
                        @VehicleType,
                        @PlantId,
                        @MaxLoadKg,
                        @CurrentOdometerKm,
                        @IsRoadworthy,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateJourneyVehicleForm => 
                      @"UPDATE [app].JourneyVehicle 
                        SET 
                           VehicleCode = @VehicleCode,
                           RegistrationNo = @RegistrationNo,
                           VehicleType = @VehicleType,
                           PlantId = @PlantId,
                           MaxLoadKg = @MaxLoadKg,
                           CurrentOdometerKm = @CurrentOdometerKm,
                           IsRoadworthy = @IsRoadworthy,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[JourneyVehicle]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT JourneyVehicle.*,
                         JourneyVehicle.VehicleCode,
                         JourneyVehicle.RegistrationNo,
                         JourneyVehicle.VehicleType,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         JourneyVehicle.MaxLoadKg,
                         JourneyVehicle.CurrentOdometerKm,
                         JourneyVehicle.IsRoadworthy
                    FROM [app].[JourneyVehicle] JourneyVehicle
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON JourneyVehicle.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT JourneyVehicle.ID)
                     FROM [app].[JourneyVehicle] JourneyVehicle
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON JourneyVehicle.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1031
        public static string BaseQuery_JourneyVehicleListProfile => 
                  @"SELECT
                         DISTINCT JourneyVehicle.ID,
                         JourneyVehicle.VehicleCode,
                         JourneyVehicle.RegistrationNo,
                         JourneyVehicle.VehicleType,
                         JourneyVehicle.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         JourneyVehicle.MaxLoadKg,
                         JourneyVehicle.CurrentOdometerKm,
                         JourneyVehicle.IsRoadworthy
                    FROM [app].[JourneyVehicle] JourneyVehicle
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON JourneyVehicle.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_JourneyVehicleListProfile => 
                  @"SELECT COUNT(DISTINCT JourneyVehicle.ID)
                    FROM [app].[JourneyVehicle] JourneyVehicle
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON JourneyVehicle.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
