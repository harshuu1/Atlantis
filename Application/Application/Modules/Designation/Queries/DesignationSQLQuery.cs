namespace Application.Modules.Designation.Queries
{
    public static class DesignationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Designation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Designation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Designation]
                      (
                          CreatedBy,
                         CreatedDate,
                         DesignationCode,
                         DesignationTitle,
                         Description,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DesignationCode,
                         @DesignationTitle,
                         @Description,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Designation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DesignationCode = @DesignationCode,
                  DesignationTitle = @DesignationTitle,
                  Description = @Description,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region DesignationMasterForm POST & PUT
        public static string CreateDesignationMasterForm => 
                    @"INSERT INTO [app].[Designation]
                      (
                          DesignationCode,
                        DesignationTitle,
                        Description,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DesignationCode,
                        @DesignationTitle,
                        @Description,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateDesignationMasterForm => 
                      @"UPDATE [app].Designation 
                        SET 
                           DesignationCode = @DesignationCode,
                           DesignationTitle = @DesignationTitle,
                           Description = @Description,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Designation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Designation.*,
                         Designation.DesignationCode,
                         Designation.DesignationTitle,
                         Designation.Description,
                         Designation.IsActive
                    FROM [app].[Designation] Designation
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Designation.ID)
                     FROM [app].[Designation] Designation
                     
                     ";
        #endregion

        #region LIST PROFILE 2
        public static string BaseQuery_DesignationListProfile => 
                  @"SELECT
                         DISTINCT Designation.ID,
                         Designation.DesignationCode,
                         Designation.DesignationTitle,
                         Designation.Description,
                         Designation.IsActive
                    FROM [app].[Designation] Designation
                    
                    ";
        public static string CountQuery_DesignationListProfile => 
                  @"SELECT COUNT(DISTINCT Designation.ID)
                    FROM [app].[Designation] Designation
                    
                    ";
        #endregion

    }
}
