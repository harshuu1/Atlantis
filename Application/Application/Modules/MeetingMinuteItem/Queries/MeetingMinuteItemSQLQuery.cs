namespace Application.Modules.MeetingMinuteItem.Queries
{
    public static class MeetingMinuteItemSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].MeetingMinuteItem 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].MeetingMinuteItem";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[MeetingMinuteItem]
                      (
                          SafetyMeetingId,
                         CreatedBy,
                         CreatedDate,
                         ItemOrder,
                         DiscussionTopic,
                         DecisionSummary,
                         OwnerEmpId,
                         TargetDate,
                         ActionCreated
                      )
                      VALUES
                      (
                          @SafetyMeetingId,
                         @CreatedBy,
                         @CreatedDate,
                         @ItemOrder,
                         @DiscussionTopic,
                         @DecisionSummary,
                         @OwnerEmpId,
                         @TargetDate,
                         @ActionCreated
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].MeetingMinuteItem 
               SET
                  SafetyMeetingId = @SafetyMeetingId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ItemOrder = @ItemOrder,
                  DiscussionTopic = @DiscussionTopic,
                  DecisionSummary = @DecisionSummary,
                  OwnerEmpId = @OwnerEmpId,
                  TargetDate = @TargetDate,
                  ActionCreated = @ActionCreated 
               WHERE ID = @ID";

        #endregion

        #region MeetingMinuteItemForm POST & PUT
        public static string CreateMeetingMinuteItemForm => 
                    @"INSERT INTO [app].[MeetingMinuteItem]
                      (
                          ItemOrder,
                        DiscussionTopic,
                        DecisionSummary,
                        OwnerEmpId,
                        TargetDate,
                        ActionCreated,
                        CreatedBy,
                        CreatedDate,
                        SafetyMeetingId
                      )
                      VALUES
                      (
                          @ItemOrder,
                        @DiscussionTopic,
                        @DecisionSummary,
                        @OwnerEmpId,
                        @TargetDate,
                        @ActionCreated,
                        @CreatedBy,
                        @CreatedDate,
                        @SafetyMeetingId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateMeetingMinuteItemForm => 
                      @"UPDATE [app].MeetingMinuteItem 
                        SET 
                           ItemOrder = @ItemOrder,
                           DiscussionTopic = @DiscussionTopic,
                           DecisionSummary = @DecisionSummary,
                           OwnerEmpId = @OwnerEmpId,
                           TargetDate = @TargetDate,
                           ActionCreated = @ActionCreated,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           SafetyMeetingId = @SafetyMeetingId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[MeetingMinuteItem]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT MeetingMinuteItem.*,
                         MeetingMinuteItem.ItemOrder,
                         MeetingMinuteItem.DiscussionTopic,
                         MeetingMinuteItem.DecisionSummary,
                         Employee_alias1.FirstName AS OwnerEmpId_Employee,
                         MeetingMinuteItem.TargetDate,
                         MeetingMinuteItem.ActionCreated
                    FROM [app].[MeetingMinuteItem] MeetingMinuteItem
                    LEFT JOIN [app].[Employee] Employee_alias1 
                        ON MeetingMinuteItem.OwnerEmpId = Employee_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT MeetingMinuteItem.ID)
                     FROM [app].[MeetingMinuteItem] MeetingMinuteItem
                     LEFT JOIN [app].[Employee] Employee_alias1 
                        ON MeetingMinuteItem.OwnerEmpId = Employee_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1052
        public static string BaseQuery_MeetingMinuteItemListProfile => 
                  @"SELECT
                         DISTINCT MeetingMinuteItem.ID,
                         MeetingMinuteItem.ItemOrder,
                         MeetingMinuteItem.DiscussionTopic,
                         MeetingMinuteItem.DecisionSummary,
                         MeetingMinuteItem.OwnerEmpId,
                         Employee_alias1.FirstName AS OwnerEmpId_Employee,
                         MeetingMinuteItem.TargetDate,
                         MeetingMinuteItem.ActionCreated
                    FROM [app].[MeetingMinuteItem] MeetingMinuteItem
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON MeetingMinuteItem.OwnerEmpId = Employee_alias1.ID
                    ";
        public static string CountQuery_MeetingMinuteItemListProfile => 
                  @"SELECT COUNT(DISTINCT MeetingMinuteItem.ID)
                    FROM [app].[MeetingMinuteItem] MeetingMinuteItem
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON MeetingMinuteItem.OwnerEmpId = Employee_alias1.ID
                    ";
        #endregion

    }
}
