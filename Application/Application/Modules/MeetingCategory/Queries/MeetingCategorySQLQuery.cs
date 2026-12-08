namespace Application.Modules.MeetingCategory.Queries
{
    public static class MeetingCategorySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].MeetingCategory 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].MeetingCategory";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[MeetingCategory]
                      (
                          CreatedBy,
                         CreatedDate,
                         MeetingTypeCode,
                         MeetingTypeName,
                         Cadence,
                         IsHighLevel,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @MeetingTypeCode,
                         @MeetingTypeName,
                         @Cadence,
                         @IsHighLevel,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].MeetingCategory 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MeetingTypeCode = @MeetingTypeCode,
                  MeetingTypeName = @MeetingTypeName,
                  Cadence = @Cadence,
                  IsHighLevel = @IsHighLevel,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region MeetingCategoryForm POST & PUT
        public static string CreateMeetingCategoryForm => 
                    @"INSERT INTO [app].[MeetingCategory]
                      (
                          MeetingTypeCode,
                        MeetingTypeName,
                        Cadence,
                        IsHighLevel,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @MeetingTypeCode,
                        @MeetingTypeName,
                        @Cadence,
                        @IsHighLevel,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateMeetingCategoryForm => 
                      @"UPDATE [app].MeetingCategory 
                        SET 
                           MeetingTypeCode = @MeetingTypeCode,
                           MeetingTypeName = @MeetingTypeName,
                           Cadence = @Cadence,
                           IsHighLevel = @IsHighLevel,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[MeetingCategory]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT MeetingCategory.*,
                         MeetingCategory.MeetingTypeCode,
                         MeetingCategory.MeetingTypeName,
                         MeetingCategory.Cadence,
                         MeetingCategory.IsHighLevel,
                         MeetingCategory.IsActive
                    FROM [app].[MeetingCategory] MeetingCategory
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT MeetingCategory.ID)
                     FROM [app].[MeetingCategory] MeetingCategory
                     
                     ";
        #endregion

        #region LIST PROFILE 1017
        public static string BaseQuery_MeetingCategoryListProfile => 
                  @"SELECT
                         DISTINCT MeetingCategory.ID,
                         MeetingCategory.MeetingTypeCode,
                         MeetingCategory.MeetingTypeName,
                         MeetingCategory.Cadence,
                         MeetingCategory.IsHighLevel,
                         MeetingCategory.IsActive
                    FROM [app].[MeetingCategory] MeetingCategory
                    
                    ";
        public static string CountQuery_MeetingCategoryListProfile => 
                  @"SELECT COUNT(DISTINCT MeetingCategory.ID)
                    FROM [app].[MeetingCategory] MeetingCategory
                    
                    ";
        #endregion

    }
}
