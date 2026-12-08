namespace Application.Modules.Department.Queries
{
    public static class DepartmentSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].Department 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].Department";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[Department]
                      (
                          CreatedBy,
                         CreatedDate,
                         DepartmentCode,
                         DepartmentName,
                         Description,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DepartmentCode,
                         @DepartmentName,
                         @Description,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].Department 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DepartmentCode = @DepartmentCode,
                  DepartmentName = @DepartmentName,
                  Description = @Description,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region DepartmentMasterForm POST & PUT
        public static string CreateDepartmentMasterForm => 
                    @"INSERT INTO [app].[Department]
                      (
                          DepartmentCode,
                        DepartmentName,
                        Description,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DepartmentCode,
                        @DepartmentName,
                        @Description,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateDepartmentMasterForm => 
                      @"UPDATE [app].Department 
                        SET 
                           DepartmentCode = @DepartmentCode,
                           DepartmentName = @DepartmentName,
                           Description = @Description,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[Department]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT Department.*,
                         Department.DepartmentCode,
                         Department.DepartmentName,
                         Department.Description,
                         Department.IsActive
                    FROM [app].[Department] Department
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT Department.ID)
                     FROM [app].[Department] Department
                     
                     ";
        #endregion

        #region LIST PROFILE 1
        public static string BaseQuery_DepartmentListProfile => 
                  @"SELECT
                         DISTINCT Department.ID,
                         Department.DepartmentCode,
                         Department.DepartmentName,
                         Department.Description,
                         Department.IsActive
                    FROM [app].[Department] Department
                    
                    ";
        public static string CountQuery_DepartmentListProfile => 
                  @"SELECT COUNT(DISTINCT Department.ID)
                    FROM [app].[Department] Department
                    
                    ";
        #endregion

    }
}
