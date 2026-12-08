namespace Application.Modules.ActionPriority.Queries
{
    public static class ActionPrioritySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ActionPriority 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ActionPriority";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ActionPriority]
                      (
                          CreatedBy,
                         CreatedDate,
                         PriorityCode,
                         PriorityName,
                         TargetSlaDays,
                         BadgeColor,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PriorityCode,
                         @PriorityName,
                         @TargetSlaDays,
                         @BadgeColor,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ActionPriority 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PriorityCode = @PriorityCode,
                  PriorityName = @PriorityName,
                  TargetSlaDays = @TargetSlaDays,
                  BadgeColor = @BadgeColor,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region ActionPriorityForm POST & PUT
        public static string CreateActionPriorityForm => 
                    @"INSERT INTO [app].[ActionPriority]
                      (
                          PriorityCode,
                        PriorityName,
                        TargetSlaDays,
                        BadgeColor,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PriorityCode,
                        @PriorityName,
                        @TargetSlaDays,
                        @BadgeColor,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateActionPriorityForm => 
                      @"UPDATE [app].ActionPriority 
                        SET 
                           PriorityCode = @PriorityCode,
                           PriorityName = @PriorityName,
                           TargetSlaDays = @TargetSlaDays,
                           BadgeColor = @BadgeColor,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ActionPriority]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ActionPriority.*,
                         ActionPriority.PriorityCode,
                         ActionPriority.PriorityName,
                         ActionPriority.TargetSlaDays,
                         ActionPriority.BadgeColor,
                         ActionPriority.IsActive
                    FROM [app].[ActionPriority] ActionPriority
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ActionPriority.ID)
                     FROM [app].[ActionPriority] ActionPriority
                     
                     ";
        #endregion

        #region LIST PROFILE 1014
        public static string BaseQuery_ActionPriorityListProfile => 
                  @"SELECT
                         DISTINCT ActionPriority.ID,
                         ActionPriority.PriorityCode,
                         ActionPriority.PriorityName,
                         ActionPriority.TargetSlaDays,
                         ActionPriority.BadgeColor,
                         ActionPriority.IsActive
                    FROM [app].[ActionPriority] ActionPriority
                    
                    ";
        public static string CountQuery_ActionPriorityListProfile => 
                  @"SELECT COUNT(DISTINCT ActionPriority.ID)
                    FROM [app].[ActionPriority] ActionPriority
                    
                    ";
        #endregion

    }
}
