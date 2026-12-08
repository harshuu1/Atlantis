namespace Application.Modules.RootCauseFactor.Queries
{
    public static class RootCauseFactorSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].RootCauseFactor 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].RootCauseFactor";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[RootCauseFactor]
                      (
                          CreatedBy,
                         CreatedDate,
                         FactorCode,
                         FactorName,
                         CauseHierarchy,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @FactorCode,
                         @FactorName,
                         @CauseHierarchy,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].RootCauseFactor 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  FactorCode = @FactorCode,
                  FactorName = @FactorName,
                  CauseHierarchy = @CauseHierarchy,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region RootCauseFactorForm POST & PUT
        public static string CreateRootCauseFactorForm => 
                    @"INSERT INTO [app].[RootCauseFactor]
                      (
                          FactorCode,
                        FactorName,
                        CauseHierarchy,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @FactorCode,
                        @FactorName,
                        @CauseHierarchy,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateRootCauseFactorForm => 
                      @"UPDATE [app].RootCauseFactor 
                        SET 
                           FactorCode = @FactorCode,
                           FactorName = @FactorName,
                           CauseHierarchy = @CauseHierarchy,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[RootCauseFactor]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT RootCauseFactor.*,
                         RootCauseFactor.FactorCode,
                         RootCauseFactor.FactorName,
                         RootCauseFactor.CauseHierarchy,
                         RootCauseFactor.IsActive
                    FROM [app].[RootCauseFactor] RootCauseFactor
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT RootCauseFactor.ID)
                     FROM [app].[RootCauseFactor] RootCauseFactor
                     
                     ";
        #endregion

        #region LIST PROFILE 1009
        public static string BaseQuery_RootCauseFactorListProfile => 
                  @"SELECT
                         DISTINCT RootCauseFactor.ID,
                         RootCauseFactor.FactorCode,
                         RootCauseFactor.FactorName,
                         RootCauseFactor.CauseHierarchy,
                         RootCauseFactor.IsActive
                    FROM [app].[RootCauseFactor] RootCauseFactor
                    
                    ";
        public static string CountQuery_RootCauseFactorListProfile => 
                  @"SELECT COUNT(DISTINCT RootCauseFactor.ID)
                    FROM [app].[RootCauseFactor] RootCauseFactor
                    
                    ";
        #endregion

    }
}
