namespace Application.Modules.CrewShift.Queries
{
    public static class CrewShiftSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].CrewShift 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].CrewShift";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[CrewShift]
                      (
                          CreatedBy,
                         CreatedDate,
                         CrewCode,
                         CrewName,
                         PlantId,
                         ShiftHours,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CrewCode,
                         @CrewName,
                         @PlantId,
                         @ShiftHours,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].CrewShift 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CrewCode = @CrewCode,
                  CrewName = @CrewName,
                  PlantId = @PlantId,
                  ShiftHours = @ShiftHours,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region CrewShiftForm POST & PUT
        public static string CreateCrewShiftForm => 
                    @"INSERT INTO [app].[CrewShift]
                      (
                          CrewCode,
                        CrewName,
                        PlantId,
                        ShiftHours,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CrewCode,
                        @CrewName,
                        @PlantId,
                        @ShiftHours,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateCrewShiftForm => 
                      @"UPDATE [app].CrewShift 
                        SET 
                           CrewCode = @CrewCode,
                           CrewName = @CrewName,
                           PlantId = @PlantId,
                           ShiftHours = @ShiftHours,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[CrewShift]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT CrewShift.*,
                         CrewShift.CrewCode,
                         CrewShift.CrewName,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         CrewShift.ShiftHours,
                         CrewShift.IsActive
                    FROM [app].[CrewShift] CrewShift
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON CrewShift.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT CrewShift.ID)
                     FROM [app].[CrewShift] CrewShift
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON CrewShift.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1006
        public static string BaseQuery_CrewShiftListProfile => 
                  @"SELECT
                         DISTINCT CrewShift.ID,
                         CrewShift.CrewCode,
                         CrewShift.CrewName,
                         CrewShift.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         CrewShift.ShiftHours,
                         CrewShift.IsActive
                    FROM [app].[CrewShift] CrewShift
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON CrewShift.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_CrewShiftListProfile => 
                  @"SELECT COUNT(DISTINCT CrewShift.ID)
                    FROM [app].[CrewShift] CrewShift
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON CrewShift.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
