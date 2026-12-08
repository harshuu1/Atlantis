namespace Application.Modules.PermitTypeMaster.Queries
{
    public static class PermitTypeMasterSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PermitTypeMaster 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PermitTypeMaster";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PermitTypeMaster]
                      (
                          CreatedBy,
                         CreatedDate,
                         PermitCode,
                         PermitTypeName,
                         MaxValidityHours,
                         RequiresGasTest,
                         RequiresIsolation,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PermitCode,
                         @PermitTypeName,
                         @MaxValidityHours,
                         @RequiresGasTest,
                         @RequiresIsolation,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PermitTypeMaster 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PermitCode = @PermitCode,
                  PermitTypeName = @PermitTypeName,
                  MaxValidityHours = @MaxValidityHours,
                  RequiresGasTest = @RequiresGasTest,
                  RequiresIsolation = @RequiresIsolation,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region PermitTypeMasterForm POST & PUT
        public static string CreatePermitTypeMasterForm => 
                    @"INSERT INTO [app].[PermitTypeMaster]
                      (
                          PermitCode,
                        PermitTypeName,
                        MaxValidityHours,
                        RequiresGasTest,
                        RequiresIsolation,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PermitCode,
                        @PermitTypeName,
                        @MaxValidityHours,
                        @RequiresGasTest,
                        @RequiresIsolation,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePermitTypeMasterForm => 
                      @"UPDATE [app].PermitTypeMaster 
                        SET 
                           PermitCode = @PermitCode,
                           PermitTypeName = @PermitTypeName,
                           MaxValidityHours = @MaxValidityHours,
                           RequiresGasTest = @RequiresGasTest,
                           RequiresIsolation = @RequiresIsolation,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PermitTypeMaster]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PermitTypeMaster.*,
                         PermitTypeMaster.PermitCode,
                         PermitTypeMaster.PermitTypeName,
                         PermitTypeMaster.MaxValidityHours,
                         PermitTypeMaster.RequiresGasTest,
                         PermitTypeMaster.RequiresIsolation,
                         PermitTypeMaster.IsActive
                    FROM [app].[PermitTypeMaster] PermitTypeMaster
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PermitTypeMaster.ID)
                     FROM [app].[PermitTypeMaster] PermitTypeMaster
                     
                     ";
        #endregion

        #region LIST PROFILE 1011
        public static string BaseQuery_PermitTypeMasterListProfile => 
                  @"SELECT
                         DISTINCT PermitTypeMaster.ID,
                         PermitTypeMaster.PermitCode,
                         PermitTypeMaster.PermitTypeName,
                         PermitTypeMaster.MaxValidityHours,
                         PermitTypeMaster.RequiresGasTest,
                         PermitTypeMaster.RequiresIsolation,
                         PermitTypeMaster.IsActive
                    FROM [app].[PermitTypeMaster] PermitTypeMaster
                    
                    ";
        public static string CountQuery_PermitTypeMasterListProfile => 
                  @"SELECT COUNT(DISTINCT PermitTypeMaster.ID)
                    FROM [app].[PermitTypeMaster] PermitTypeMaster
                    
                    ";
        #endregion

    }
}
