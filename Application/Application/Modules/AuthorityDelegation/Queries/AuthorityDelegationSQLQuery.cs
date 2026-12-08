namespace Application.Modules.AuthorityDelegation.Queries
{
    public static class AuthorityDelegationSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].AuthorityDelegation 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].AuthorityDelegation";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[AuthorityDelegation]
                      (
                          CreatedBy,
                         CreatedDate,
                         DelegationCode,
                         FromEmpId,
                         ToEmpId,
                         ModuleScope,
                         ValidFrom,
                         ValidTo,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DelegationCode,
                         @FromEmpId,
                         @ToEmpId,
                         @ModuleScope,
                         @ValidFrom,
                         @ValidTo,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].AuthorityDelegation 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DelegationCode = @DelegationCode,
                  FromEmpId = @FromEmpId,
                  ToEmpId = @ToEmpId,
                  ModuleScope = @ModuleScope,
                  ValidFrom = @ValidFrom,
                  ValidTo = @ValidTo,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region AuthorityDelegationForm POST & PUT
        public static string CreateAuthorityDelegationForm => 
                    @"INSERT INTO [app].[AuthorityDelegation]
                      (
                          DelegationCode,
                        FromEmpId,
                        ToEmpId,
                        ModuleScope,
                        ValidFrom,
                        ValidTo,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DelegationCode,
                        @FromEmpId,
                        @ToEmpId,
                        @ModuleScope,
                        @ValidFrom,
                        @ValidTo,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateAuthorityDelegationForm => 
                      @"UPDATE [app].AuthorityDelegation 
                        SET 
                           DelegationCode = @DelegationCode,
                           FromEmpId = @FromEmpId,
                           ToEmpId = @ToEmpId,
                           ModuleScope = @ModuleScope,
                           ValidFrom = @ValidFrom,
                           ValidTo = @ValidTo,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[AuthorityDelegation]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT AuthorityDelegation.*,
                         AuthorityDelegation.DelegationCode,
                         Employee_alias1.FirstName AS FromEmpId_Employee,
                         Employee_alias2.FirstName AS ToEmpId_Employee,
                         AuthorityDelegation.ModuleScope,
                         AuthorityDelegation.ValidFrom,
                         AuthorityDelegation.ValidTo,
                         AuthorityDelegation.IsActive
                    FROM [app].[AuthorityDelegation] AuthorityDelegation
                    LEFT JOIN [app].[Employee] Employee_alias1 
                        ON AuthorityDelegation.FromEmpId = Employee_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON AuthorityDelegation.ToEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT AuthorityDelegation.ID)
                     FROM [app].[AuthorityDelegation] AuthorityDelegation
                     LEFT JOIN [app].[Employee] Employee_alias1 
                        ON AuthorityDelegation.FromEmpId = Employee_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON AuthorityDelegation.ToEmpId = Employee_alias2.ID
                     ";
        #endregion

        #region LIST PROFILE 1043
        public static string BaseQuery_AuthorityDelegationListProfile => 
                  @"SELECT
                         DISTINCT AuthorityDelegation.ID,
                         AuthorityDelegation.DelegationCode,
                         AuthorityDelegation.FromEmpId,
                         Employee_alias1.FirstName AS FromEmpId_Employee,
                         AuthorityDelegation.ToEmpId,
                         Employee_alias2.FirstName AS ToEmpId_Employee,
                         AuthorityDelegation.ModuleScope,
                         AuthorityDelegation.ValidFrom,
                         AuthorityDelegation.ValidTo,
                         AuthorityDelegation.IsActive
                    FROM [app].[AuthorityDelegation] AuthorityDelegation
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON AuthorityDelegation.FromEmpId = Employee_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON AuthorityDelegation.ToEmpId = Employee_alias2.ID
                    ";
        public static string CountQuery_AuthorityDelegationListProfile => 
                  @"SELECT COUNT(DISTINCT AuthorityDelegation.ID)
                    FROM [app].[AuthorityDelegation] AuthorityDelegation
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON AuthorityDelegation.FromEmpId = Employee_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON AuthorityDelegation.ToEmpId = Employee_alias2.ID
                    ";
        #endregion

    }
}
