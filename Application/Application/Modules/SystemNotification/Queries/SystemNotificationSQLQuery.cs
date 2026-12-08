namespace Application.Modules.SystemNotification.Queries
{
    public static class SystemNotificationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       SystemNotification.*, 
                       STRING_AGG(CAST(ms_TargetSites.ID AS VARCHAR), ',') AS TargetSites_OperationalSiteIds
                   FROM [app].SystemNotification
                   
                   LEFT JOIN [app].SystemNotification_TargetSites msm_TargetSites 
                        ON msm_TargetSites.SystemNotificationID = SystemNotification.ID

                   LEFT JOIN [app].OperationalSite ms_TargetSites
                        ON ms_TargetSites.ID = msm_TargetSites.OperationalSiteID
                   WHERE SystemNotification.ID = @ID
                   GROUP BY SystemNotification.ID, SystemNotification.CreatedBy, SystemNotification.ModifiedBy, SystemNotification.CreatedDate, SystemNotification.ModifiedDate, SystemNotification.NoticeCode, SystemNotification.NoticeTitle, SystemNotification.PlantId, SystemNotification.SeverityLevel, SystemNotification.MessageBody, SystemNotification.SentAt, SystemNotification.IsActive, SystemNotification.NoticeCode, SystemNotification.NoticeTitle, SystemNotification.PlantId, SystemNotification.SeverityLevel, SystemNotification.MessageBody, SystemNotification.SentAt, SystemNotification.IsActive";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].SystemNotification";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[SystemNotification]
                      (
                          CreatedBy,
                         CreatedDate,
                         NoticeCode,
                         NoticeTitle,
                         PlantId,
                         SeverityLevel,
                         MessageBody,
                         SentAt,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @NoticeCode,
                         @NoticeTitle,
                         @PlantId,
                         @SeverityLevel,
                         @MessageBody,
                         @SentAt,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].SystemNotification 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  NoticeCode = @NoticeCode,
                  NoticeTitle = @NoticeTitle,
                  PlantId = @PlantId,
                  SeverityLevel = @SeverityLevel,
                  MessageBody = @MessageBody,
                  SentAt = @SentAt,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region SystemNotificationForm POST & PUT
        public static string CreateSystemNotificationForm => 
                    @"INSERT INTO [app].[SystemNotification]
                      (
                          NoticeCode,
                        NoticeTitle,
                        PlantId,
                        SeverityLevel,
                        MessageBody,
                        SentAt,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @NoticeCode,
                        @NoticeTitle,
                        @PlantId,
                        @SeverityLevel,
                        @MessageBody,
                        @SentAt,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateSystemNotificationForm => 
                      @"UPDATE [app].SystemNotification 
                        SET 
                           NoticeCode = @NoticeCode,
                           NoticeTitle = @NoticeTitle,
                           PlantId = @PlantId,
                           SeverityLevel = @SeverityLevel,
                           MessageBody = @MessageBody,
                           SentAt = @SentAt,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[SystemNotification]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries SystemNotification_TargetSites
        public static string InsertSystemNotification_TargetSitesMappings => "INSERT INTO [app].[SystemNotification_TargetSites] (SystemNotificationID, [OperationalSiteID]) VALUES (@SystemNotificationID, @OperationalSiteID)";
        public static string DeleteSystemNotification_TargetSitesMappingsBySystemNotificationId => "DELETE FROM [app].[SystemNotification_TargetSites] WHERE SystemNotificationID = @SystemNotificationID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT SystemNotification.*,
                         SystemNotification.NoticeCode,
                         SystemNotification.NoticeTitle,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         SystemNotification.SeverityLevel,
                         SystemNotification.MessageBody,
                         SystemNotification.SentAt,
                         SystemNotification.IsActive
                    FROM [app].[SystemNotification] SystemNotification
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON SystemNotification.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT SystemNotification.ID)
                     FROM [app].[SystemNotification] SystemNotification
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON SystemNotification.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1044
        public static string BaseQuery_SystemNotificationListProfile => 
                  @"SELECT
                         DISTINCT SystemNotification.ID,
                         SystemNotification.NoticeCode,
                         SystemNotification.NoticeTitle,
                         SystemNotification.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         SystemNotification.SeverityLevel,
                         SystemNotification.MessageBody,
                         SystemNotification.SentAt,
                         SystemNotification.IsActive
                    FROM [app].[SystemNotification] SystemNotification
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON SystemNotification.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_SystemNotificationListProfile => 
                  @"SELECT COUNT(DISTINCT SystemNotification.ID)
                    FROM [app].[SystemNotification] SystemNotification
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON SystemNotification.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
