namespace Application.Modules.PermitPrecautionLog.Queries
{
    public static class PermitPrecautionLogSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].PermitPrecautionLog 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PermitPrecautionLog";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PermitPrecautionLog]
                      (
                          PermitToWorkId,
                         CreatedBy,
                         CreatedDate,
                         PrecautionId,
                         IsChecked,
                         VerifierNotes
                      )
                      VALUES
                      (
                          @PermitToWorkId,
                         @CreatedBy,
                         @CreatedDate,
                         @PrecautionId,
                         @IsChecked,
                         @VerifierNotes
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PermitPrecautionLog 
               SET
                  PermitToWorkId = @PermitToWorkId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PrecautionId = @PrecautionId,
                  IsChecked = @IsChecked,
                  VerifierNotes = @VerifierNotes 
               WHERE ID = @ID";

        #endregion

        #region PermitPrecautionLogForm POST & PUT
        public static string CreatePermitPrecautionLogForm => 
                    @"INSERT INTO [app].[PermitPrecautionLog]
                      (
                          PrecautionId,
                        IsChecked,
                        VerifierNotes,
                        CreatedBy,
                        CreatedDate,
                        PermitToWorkId
                      )
                      VALUES
                      (
                          @PrecautionId,
                        @IsChecked,
                        @VerifierNotes,
                        @CreatedBy,
                        @CreatedDate,
                        @PermitToWorkId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePermitPrecautionLogForm => 
                      @"UPDATE [app].PermitPrecautionLog 
                        SET 
                           PrecautionId = @PrecautionId,
                           IsChecked = @IsChecked,
                           VerifierNotes = @VerifierNotes,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           PermitToWorkId = @PermitToWorkId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PermitPrecautionLog]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PermitPrecautionLog.*,
                         PermitPrecaution_alias1.PrecautionTitle AS PrecautionId_PermitPrecaution,
                         PermitPrecautionLog.IsChecked,
                         PermitPrecautionLog.VerifierNotes
                    FROM [app].[PermitPrecautionLog] PermitPrecautionLog
                    LEFT JOIN [app].[PermitPrecaution] PermitPrecaution_alias1 
                        ON PermitPrecautionLog.PrecautionId = PermitPrecaution_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PermitPrecautionLog.ID)
                     FROM [app].[PermitPrecautionLog] PermitPrecautionLog
                     LEFT JOIN [app].[PermitPrecaution] PermitPrecaution_alias1 
                        ON PermitPrecautionLog.PrecautionId = PermitPrecaution_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1048
        public static string BaseQuery_PermitPrecautionLogListProfile => 
                  @"SELECT
                         DISTINCT PermitPrecautionLog.ID,
                         PermitPrecautionLog.PrecautionId,
                         PermitPrecaution_alias1.PrecautionTitle AS PrecautionId_PermitPrecaution,
                         PermitPrecautionLog.IsChecked,
                         PermitPrecautionLog.VerifierNotes
                    FROM [app].[PermitPrecautionLog] PermitPrecautionLog
                    LEFT JOIN [app].[PermitPrecaution] PermitPrecaution_alias1 
                            ON PermitPrecautionLog.PrecautionId = PermitPrecaution_alias1.ID
                    ";
        public static string CountQuery_PermitPrecautionLogListProfile => 
                  @"SELECT COUNT(DISTINCT PermitPrecautionLog.ID)
                    FROM [app].[PermitPrecautionLog] PermitPrecautionLog
                    LEFT JOIN [app].[PermitPrecaution] PermitPrecaution_alias1 
                            ON PermitPrecautionLog.PrecautionId = PermitPrecaution_alias1.ID
                    ";
        #endregion

    }
}
