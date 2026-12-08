namespace Application.Modules.OperationalMetricsSheet.Queries
{
    public static class OperationalMetricsSheetSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].OperationalMetricsSheet 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].OperationalMetricsSheet";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[OperationalMetricsSheet]
                      (
                          CreatedBy,
                         CreatedDate,
                         SheetCode,
                         ReportingPeriod,
                         SheetGranularity,
                         PlantId,
                         Headcount,
                         ManHoursWorked,
                         KilometersDriven,
                         RecordableCases,
                         LostTimeCases,
                         CalculatedLtifr,
                         CalculatedTrcf
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SheetCode,
                         @ReportingPeriod,
                         @SheetGranularity,
                         @PlantId,
                         @Headcount,
                         @ManHoursWorked,
                         @KilometersDriven,
                         @RecordableCases,
                         @LostTimeCases,
                         @CalculatedLtifr,
                         @CalculatedTrcf
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].OperationalMetricsSheet 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SheetCode = @SheetCode,
                  ReportingPeriod = @ReportingPeriod,
                  SheetGranularity = @SheetGranularity,
                  PlantId = @PlantId,
                  Headcount = @Headcount,
                  ManHoursWorked = @ManHoursWorked,
                  KilometersDriven = @KilometersDriven,
                  RecordableCases = @RecordableCases,
                  LostTimeCases = @LostTimeCases,
                  CalculatedLtifr = @CalculatedLtifr,
                  CalculatedTrcf = @CalculatedTrcf 
               WHERE ID = @ID";

        #endregion

        #region OperationalMetricsSheetForm POST & PUT
        public static string CreateOperationalMetricsSheetForm => 
                    @"INSERT INTO [app].[OperationalMetricsSheet]
                      (
                          SheetCode,
                        ReportingPeriod,
                        SheetGranularity,
                        PlantId,
                        Headcount,
                        ManHoursWorked,
                        KilometersDriven,
                        RecordableCases,
                        LostTimeCases,
                        CalculatedLtifr,
                        CalculatedTrcf,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SheetCode,
                        @ReportingPeriod,
                        @SheetGranularity,
                        @PlantId,
                        @Headcount,
                        @ManHoursWorked,
                        @KilometersDriven,
                        @RecordableCases,
                        @LostTimeCases,
                        @CalculatedLtifr,
                        @CalculatedTrcf,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateOperationalMetricsSheetForm => 
                      @"UPDATE [app].OperationalMetricsSheet 
                        SET 
                           SheetCode = @SheetCode,
                           ReportingPeriod = @ReportingPeriod,
                           SheetGranularity = @SheetGranularity,
                           PlantId = @PlantId,
                           Headcount = @Headcount,
                           ManHoursWorked = @ManHoursWorked,
                           KilometersDriven = @KilometersDriven,
                           RecordableCases = @RecordableCases,
                           LostTimeCases = @LostTimeCases,
                           CalculatedLtifr = @CalculatedLtifr,
                           CalculatedTrcf = @CalculatedTrcf,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[OperationalMetricsSheet]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT OperationalMetricsSheet.*,
                         OperationalMetricsSheet.SheetCode,
                         OperationalMetricsSheet.ReportingPeriod,
                         OperationalMetricsSheet.SheetGranularity,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalMetricsSheet.Headcount,
                         OperationalMetricsSheet.ManHoursWorked,
                         OperationalMetricsSheet.KilometersDriven
                    FROM [app].[OperationalMetricsSheet] OperationalMetricsSheet
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON OperationalMetricsSheet.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT OperationalMetricsSheet.ID)
                     FROM [app].[OperationalMetricsSheet] OperationalMetricsSheet
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON OperationalMetricsSheet.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1040
        public static string BaseQuery_OperationalMetricsSheetListProfile => 
                  @"SELECT
                         DISTINCT OperationalMetricsSheet.ID,
                         OperationalMetricsSheet.SheetCode,
                         OperationalMetricsSheet.ReportingPeriod,
                         OperationalMetricsSheet.SheetGranularity,
                         OperationalMetricsSheet.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         OperationalMetricsSheet.Headcount,
                         OperationalMetricsSheet.ManHoursWorked,
                         OperationalMetricsSheet.KilometersDriven
                    FROM [app].[OperationalMetricsSheet] OperationalMetricsSheet
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON OperationalMetricsSheet.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_OperationalMetricsSheetListProfile => 
                  @"SELECT COUNT(DISTINCT OperationalMetricsSheet.ID)
                    FROM [app].[OperationalMetricsSheet] OperationalMetricsSheet
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON OperationalMetricsSheet.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
