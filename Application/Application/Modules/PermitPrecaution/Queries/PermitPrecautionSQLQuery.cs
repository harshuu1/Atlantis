namespace Application.Modules.PermitPrecaution.Queries
{
    public static class PermitPrecautionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PermitPrecaution 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PermitPrecaution";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PermitPrecaution]
                      (
                          CreatedBy,
                         CreatedDate,
                         PrecautionCode,
                         PrecautionTitle,
                         PrecautionGroup,
                         PermitTypeId,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PrecautionCode,
                         @PrecautionTitle,
                         @PrecautionGroup,
                         @PermitTypeId,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PermitPrecaution 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PrecautionCode = @PrecautionCode,
                  PrecautionTitle = @PrecautionTitle,
                  PrecautionGroup = @PrecautionGroup,
                  PermitTypeId = @PermitTypeId,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region PermitPrecautionForm POST & PUT
        public static string CreatePermitPrecautionForm => 
                    @"INSERT INTO [app].[PermitPrecaution]
                      (
                          PrecautionCode,
                        PrecautionTitle,
                        PrecautionGroup,
                        PermitTypeId,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PrecautionCode,
                        @PrecautionTitle,
                        @PrecautionGroup,
                        @PermitTypeId,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePermitPrecautionForm => 
                      @"UPDATE [app].PermitPrecaution 
                        SET 
                           PrecautionCode = @PrecautionCode,
                           PrecautionTitle = @PrecautionTitle,
                           PrecautionGroup = @PrecautionGroup,
                           PermitTypeId = @PermitTypeId,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PermitPrecaution]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PermitPrecaution.*,
                         PermitPrecaution.PrecautionCode,
                         PermitPrecaution.PrecautionTitle,
                         PermitPrecaution.PrecautionGroup,
                         PermitTypeMaster_alias1.PermitTypeName AS PermitTypeId_PermitTypeMaster,
                         PermitPrecaution.IsActive
                    FROM [app].[PermitPrecaution] PermitPrecaution
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                        ON PermitPrecaution.PermitTypeId = PermitTypeMaster_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PermitPrecaution.ID)
                     FROM [app].[PermitPrecaution] PermitPrecaution
                     LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                        ON PermitPrecaution.PermitTypeId = PermitTypeMaster_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1012
        public static string BaseQuery_PermitPrecautionListProfile => 
                  @"SELECT
                         DISTINCT PermitPrecaution.ID,
                         PermitPrecaution.PrecautionCode,
                         PermitPrecaution.PrecautionTitle,
                         PermitPrecaution.PrecautionGroup,
                         PermitPrecaution.PermitTypeId,
                         PermitTypeMaster_alias1.PermitTypeName AS PermitTypeId_PermitTypeMaster,
                         PermitPrecaution.IsActive
                    FROM [app].[PermitPrecaution] PermitPrecaution
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                            ON PermitPrecaution.PermitTypeId = PermitTypeMaster_alias1.ID
                    ";
        public static string CountQuery_PermitPrecautionListProfile => 
                  @"SELECT COUNT(DISTINCT PermitPrecaution.ID)
                    FROM [app].[PermitPrecaution] PermitPrecaution
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                            ON PermitPrecaution.PermitTypeId = PermitTypeMaster_alias1.ID
                    ";
        #endregion

    }
}
