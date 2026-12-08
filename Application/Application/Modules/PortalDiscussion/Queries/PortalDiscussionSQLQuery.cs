namespace Application.Modules.PortalDiscussion.Queries
{
    public static class PortalDiscussionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PortalDiscussion 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PortalDiscussion";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PortalDiscussion]
                      (
                          CreatedBy,
                         CreatedDate,
                         TopicCode,
                         TopicTitle,
                         PostType,
                         PlantId,
                         AuthorEmpId,
                         BodyContent,
                         PostedDate,
                         IsPinned
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @TopicCode,
                         @TopicTitle,
                         @PostType,
                         @PlantId,
                         @AuthorEmpId,
                         @BodyContent,
                         @PostedDate,
                         @IsPinned
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PortalDiscussion 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  TopicCode = @TopicCode,
                  TopicTitle = @TopicTitle,
                  PostType = @PostType,
                  PlantId = @PlantId,
                  AuthorEmpId = @AuthorEmpId,
                  BodyContent = @BodyContent,
                  PostedDate = @PostedDate,
                  IsPinned = @IsPinned 
               WHERE ID = @ID";

        #endregion

        #region PortalDiscussionForm POST & PUT
        public static string CreatePortalDiscussionForm => 
                    @"INSERT INTO [app].[PortalDiscussion]
                      (
                          TopicCode,
                        TopicTitle,
                        PostType,
                        PlantId,
                        AuthorEmpId,
                        BodyContent,
                        PostedDate,
                        IsPinned,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @TopicCode,
                        @TopicTitle,
                        @PostType,
                        @PlantId,
                        @AuthorEmpId,
                        @BodyContent,
                        @PostedDate,
                        @IsPinned,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePortalDiscussionForm => 
                      @"UPDATE [app].PortalDiscussion 
                        SET 
                           TopicCode = @TopicCode,
                           TopicTitle = @TopicTitle,
                           PostType = @PostType,
                           PlantId = @PlantId,
                           AuthorEmpId = @AuthorEmpId,
                           BodyContent = @BodyContent,
                           PostedDate = @PostedDate,
                           IsPinned = @IsPinned,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PortalDiscussion]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PortalDiscussion.*,
                         PortalDiscussion.TopicCode,
                         PortalDiscussion.TopicTitle,
                         PortalDiscussion.PostType,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         Employee_alias2.FirstName AS AuthorEmpId_Employee,
                         PortalDiscussion.PostedDate,
                         PortalDiscussion.IsPinned
                    FROM [app].[PortalDiscussion] PortalDiscussion
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON PortalDiscussion.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON PortalDiscussion.AuthorEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PortalDiscussion.ID)
                     FROM [app].[PortalDiscussion] PortalDiscussion
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON PortalDiscussion.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON PortalDiscussion.AuthorEmpId = Employee_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1042
        public static string BaseQuery_PortalDiscussionListProfile => 
                  @"SELECT
                         DISTINCT PortalDiscussion.ID,
                         PortalDiscussion.TopicCode,
                         PortalDiscussion.TopicTitle,
                         PortalDiscussion.PostType,
                         PortalDiscussion.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         PortalDiscussion.AuthorEmpId,
                         Employee_alias2.FirstName AS AuthorEmpId_Employee,
                         PortalDiscussion.PostedDate,
                         PortalDiscussion.IsPinned
                    FROM [app].[PortalDiscussion] PortalDiscussion
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON PortalDiscussion.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON PortalDiscussion.AuthorEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery_PortalDiscussionListProfile => 
                  @"SELECT COUNT(DISTINCT PortalDiscussion.ID)
                    FROM [app].[PortalDiscussion] PortalDiscussion
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON PortalDiscussion.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON PortalDiscussion.AuthorEmpId = Employee_alias2.ID
                    ";
        #endregion

    }
}
