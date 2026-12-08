namespace Application.Modules.ControlledLibraryDoc.Queries
{
    public static class ControlledLibraryDocSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ControlledLibraryDoc 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ControlledLibraryDoc";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ControlledLibraryDoc]
                      (
                          CreatedBy,
                         CreatedDate,
                         DocNumber,
                         DocTitle,
                         DocCategory,
                         PlantId,
                         VersionNo,
                         EffectiveDate,
                         ReviewDate,
                         DocumentLink,
                         OwnerEmpId,
                         DocStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @DocNumber,
                         @DocTitle,
                         @DocCategory,
                         @PlantId,
                         @VersionNo,
                         @EffectiveDate,
                         @ReviewDate,
                         @DocumentLink,
                         @OwnerEmpId,
                         @DocStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ControlledLibraryDoc 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  DocNumber = @DocNumber,
                  DocTitle = @DocTitle,
                  DocCategory = @DocCategory,
                  PlantId = @PlantId,
                  VersionNo = @VersionNo,
                  EffectiveDate = @EffectiveDate,
                  ReviewDate = @ReviewDate,
                  DocumentLink = @DocumentLink,
                  OwnerEmpId = @OwnerEmpId,
                  DocStatus = @DocStatus 
               WHERE ID = @ID";

        #endregion

        #region ControlledLibraryDocForm POST & PUT
        public static string CreateControlledLibraryDocForm => 
                    @"INSERT INTO [app].[ControlledLibraryDoc]
                      (
                          DocNumber,
                        DocTitle,
                        DocCategory,
                        PlantId,
                        VersionNo,
                        EffectiveDate,
                        ReviewDate,
                        DocumentLink,
                        OwnerEmpId,
                        DocStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @DocNumber,
                        @DocTitle,
                        @DocCategory,
                        @PlantId,
                        @VersionNo,
                        @EffectiveDate,
                        @ReviewDate,
                        @DocumentLink,
                        @OwnerEmpId,
                        @DocStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateControlledLibraryDocForm => 
                      @"UPDATE [app].ControlledLibraryDoc 
                        SET 
                           DocNumber = @DocNumber,
                           DocTitle = @DocTitle,
                           DocCategory = @DocCategory,
                           PlantId = @PlantId,
                           VersionNo = @VersionNo,
                           EffectiveDate = @EffectiveDate,
                           ReviewDate = @ReviewDate,
                           DocumentLink = @DocumentLink,
                           OwnerEmpId = @OwnerEmpId,
                           DocStatus = @DocStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ControlledLibraryDoc]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ControlledLibraryDoc.*,
                         ControlledLibraryDoc.DocNumber,
                         ControlledLibraryDoc.DocTitle,
                         ControlledLibraryDoc.DocCategory,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         ControlledLibraryDoc.VersionNo,
                         ControlledLibraryDoc.EffectiveDate,
                         ControlledLibraryDoc.ReviewDate
                    FROM [app].[ControlledLibraryDoc] ControlledLibraryDoc
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ControlledLibraryDoc.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ControlledLibraryDoc.ID)
                     FROM [app].[ControlledLibraryDoc] ControlledLibraryDoc
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ControlledLibraryDoc.PlantId = BusinessUnit_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1041
        public static string BaseQuery_ControlledLibraryDocListProfile => 
                  @"SELECT
                         DISTINCT ControlledLibraryDoc.ID,
                         ControlledLibraryDoc.DocNumber,
                         ControlledLibraryDoc.DocTitle,
                         ControlledLibraryDoc.DocCategory,
                         ControlledLibraryDoc.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         ControlledLibraryDoc.VersionNo,
                         ControlledLibraryDoc.EffectiveDate,
                         ControlledLibraryDoc.ReviewDate
                    FROM [app].[ControlledLibraryDoc] ControlledLibraryDoc
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ControlledLibraryDoc.PlantId = BusinessUnit_alias1.ID
                    ";
        public static string CountQuery_ControlledLibraryDocListProfile => 
                  @"SELECT COUNT(DISTINCT ControlledLibraryDoc.ID)
                    FROM [app].[ControlledLibraryDoc] ControlledLibraryDoc
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ControlledLibraryDoc.PlantId = BusinessUnit_alias1.ID
                    ";
        #endregion

    }
}
