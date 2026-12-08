namespace Application.Modules.SafetyMeeting.Queries
{
    public static class SafetyMeetingSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].SafetyMeeting 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].SafetyMeeting";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[SafetyMeeting]
                      (
                          CreatedBy,
                         CreatedDate,
                         MeetingCode,
                         MeetingCategoryId,
                         PlantId,
                         MeetingDate,
                         VenueLocationId,
                         ChairEmpId,
                         MeetingTitle,
                         MinutesSummary,
                         IsHighLevelMom,
                         MeetingStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @MeetingCode,
                         @MeetingCategoryId,
                         @PlantId,
                         @MeetingDate,
                         @VenueLocationId,
                         @ChairEmpId,
                         @MeetingTitle,
                         @MinutesSummary,
                         @IsHighLevelMom,
                         @MeetingStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].SafetyMeeting 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MeetingCode = @MeetingCode,
                  MeetingCategoryId = @MeetingCategoryId,
                  PlantId = @PlantId,
                  MeetingDate = @MeetingDate,
                  VenueLocationId = @VenueLocationId,
                  ChairEmpId = @ChairEmpId,
                  MeetingTitle = @MeetingTitle,
                  MinutesSummary = @MinutesSummary,
                  IsHighLevelMom = @IsHighLevelMom,
                  MeetingStatus = @MeetingStatus 
               WHERE ID = @ID";

        #endregion

        #region SafetyMeetingForm POST & PUT
        public static string CreateSafetyMeetingForm => 
                    @"INSERT INTO [app].[SafetyMeeting]
                      (
                          MeetingCode,
                        MeetingCategoryId,
                        PlantId,
                        MeetingDate,
                        VenueLocationId,
                        ChairEmpId,
                        MeetingTitle,
                        MinutesSummary,
                        IsHighLevelMom,
                        MeetingStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @MeetingCode,
                        @MeetingCategoryId,
                        @PlantId,
                        @MeetingDate,
                        @VenueLocationId,
                        @ChairEmpId,
                        @MeetingTitle,
                        @MinutesSummary,
                        @IsHighLevelMom,
                        @MeetingStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateSafetyMeetingForm => 
                      @"UPDATE [app].SafetyMeeting 
                        SET 
                           MeetingCode = @MeetingCode,
                           MeetingCategoryId = @MeetingCategoryId,
                           PlantId = @PlantId,
                           MeetingDate = @MeetingDate,
                           VenueLocationId = @VenueLocationId,
                           ChairEmpId = @ChairEmpId,
                           MeetingTitle = @MeetingTitle,
                           MinutesSummary = @MinutesSummary,
                           IsHighLevelMom = @IsHighLevelMom,
                           MeetingStatus = @MeetingStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[SafetyMeeting]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT SafetyMeeting.*,
                         SafetyMeeting.MeetingCode,
                         MeetingCategory_alias1.MeetingTypeName AS MeetingCategoryId_MeetingCategory,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         SafetyMeeting.MeetingDate,
                         WorkLocation_alias3.LocationName AS VenueLocationId_WorkLocation,
                         Employee_alias4.FirstName AS ChairEmpId_Employee,
                         SafetyMeeting.MeetingTitle
                    FROM [app].[SafetyMeeting] SafetyMeeting
                    LEFT JOIN [app].[MeetingCategory] MeetingCategory_alias1 
                        ON SafetyMeeting.MeetingCategoryId = MeetingCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON SafetyMeeting.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON SafetyMeeting.VenueLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON SafetyMeeting.ChairEmpId = Employee_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT SafetyMeeting.ID)
                     FROM [app].[SafetyMeeting] SafetyMeeting
                     LEFT JOIN [app].[MeetingCategory] MeetingCategory_alias1 
                        ON SafetyMeeting.MeetingCategoryId = MeetingCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON SafetyMeeting.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                        ON SafetyMeeting.VenueLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                        ON SafetyMeeting.ChairEmpId = Employee_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 1036
        public static string BaseQuery_SafetyMeetingListProfile => 
                  @"SELECT
                         DISTINCT SafetyMeeting.ID,
                         SafetyMeeting.MeetingCode,
                         SafetyMeeting.MeetingCategoryId,
                         MeetingCategory_alias1.MeetingTypeName AS MeetingCategoryId_MeetingCategory,
                         SafetyMeeting.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         SafetyMeeting.MeetingDate,
                         SafetyMeeting.VenueLocationId,
                         WorkLocation_alias3.LocationName AS VenueLocationId_WorkLocation,
                         SafetyMeeting.ChairEmpId,
                         Employee_alias4.FirstName AS ChairEmpId_Employee,
                         SafetyMeeting.MeetingTitle
                    FROM [app].[SafetyMeeting] SafetyMeeting
                    LEFT JOIN [app].[MeetingCategory] MeetingCategory_alias1 
                            ON SafetyMeeting.MeetingCategoryId = MeetingCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON SafetyMeeting.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON SafetyMeeting.VenueLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON SafetyMeeting.ChairEmpId = Employee_alias4.ID
                    ";
        public static string CountQuery_SafetyMeetingListProfile => 
                  @"SELECT COUNT(DISTINCT SafetyMeeting.ID)
                    FROM [app].[SafetyMeeting] SafetyMeeting
                    LEFT JOIN [app].[MeetingCategory] MeetingCategory_alias1 
                            ON SafetyMeeting.MeetingCategoryId = MeetingCategory_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON SafetyMeeting.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias3 
                            ON SafetyMeeting.VenueLocationId = WorkLocation_alias3.ID
LEFT JOIN [app].[Employee] Employee_alias4 
                            ON SafetyMeeting.ChairEmpId = Employee_alias4.ID
                    ";
        #endregion

    }
}
