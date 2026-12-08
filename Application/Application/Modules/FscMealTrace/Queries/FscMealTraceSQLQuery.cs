namespace Application.Modules.FscMealTrace.Queries
{
    public static class FscMealTraceSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].FscMealTrace 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].FscMealTrace";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[FscMealTrace]
                      (
                          FoodSafetyIncidentId,
                         CreatedBy,
                         CreatedDate,
                         MealSchedule,
                         MealDateTime,
                         OutletName,
                         MealDetails
                      )
                      VALUES
                      (
                          @FoodSafetyIncidentId,
                         @CreatedBy,
                         @CreatedDate,
                         @MealSchedule,
                         @MealDateTime,
                         @OutletName,
                         @MealDetails
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].FscMealTrace 
               SET
                  FoodSafetyIncidentId = @FoodSafetyIncidentId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MealSchedule = @MealSchedule,
                  MealDateTime = @MealDateTime,
                  OutletName = @OutletName,
                  MealDetails = @MealDetails 
               WHERE ID = @ID";

        #endregion

        #region FscMealTraceForm POST & PUT
        public static string CreateFscMealTraceForm => 
                    @"INSERT INTO [app].[FscMealTrace]
                      (
                          MealSchedule,
                        MealDateTime,
                        OutletName,
                        MealDetails,
                        CreatedBy,
                        CreatedDate,
                        FoodSafetyIncidentId
                      )
                      VALUES
                      (
                          @MealSchedule,
                        @MealDateTime,
                        @OutletName,
                        @MealDetails,
                        @CreatedBy,
                        @CreatedDate,
                        @FoodSafetyIncidentId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateFscMealTraceForm => 
                      @"UPDATE [app].FscMealTrace 
                        SET 
                           MealSchedule = @MealSchedule,
                           MealDateTime = @MealDateTime,
                           OutletName = @OutletName,
                           MealDetails = @MealDetails,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           FoodSafetyIncidentId = @FoodSafetyIncidentId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[FscMealTrace]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT FscMealTrace.*,
                         FscMealTrace.MealSchedule,
                         FscMealTrace.MealDateTime,
                         FscMealTrace.OutletName,
                         FscMealTrace.MealDetails
                    FROM [app].[FscMealTrace] FscMealTrace
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT FscMealTrace.ID)
                     FROM [app].[FscMealTrace] FscMealTrace
                     
                     ";
        #endregion

        #region LIST PROFILE 1050
        public static string BaseQuery_FscMealTraceListProfile => 
                  @"SELECT
                         DISTINCT FscMealTrace.ID,
                         FscMealTrace.MealSchedule,
                         FscMealTrace.MealDateTime,
                         FscMealTrace.OutletName,
                         FscMealTrace.MealDetails
                    FROM [app].[FscMealTrace] FscMealTrace
                    
                    ";
        public static string CountQuery_FscMealTraceListProfile => 
                  @"SELECT COUNT(DISTINCT FscMealTrace.ID)
                    FROM [app].[FscMealTrace] FscMealTrace
                    
                    ";
        #endregion

    }
}
