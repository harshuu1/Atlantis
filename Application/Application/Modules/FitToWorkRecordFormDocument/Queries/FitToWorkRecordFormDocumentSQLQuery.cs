namespace Application.Modules.FitToWorkRecordFormDocument.Queries
{
    public static class FitToWorkRecordFormDocumentSQLQuery
    {

        #region GET

        public static string GetById => "SELECT SD.Id AS Id, D.Id AS DocumentId, D.Name, D.FileName, D.Description FROM [app].FitToWorkRecordFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE SD.ID = @Id";
        public static string GetFileNameById => "SELECT FileName FROM [admin].Documents WHERE Id = @Id";
        public static string GetAll => "SELECT d.Id AS DocumentId, d.Name, d.FileName FROM [app].FitToWorkRecordFormDocument t INNER JOIN [admin].Documents d ON t.DocumentID = d.Id WHERE t.FitToWorkRecordFormID = @Id";
        public static string GetDocumentCount => "SELECT COUNT(1) FROM [admin].Documents WHERE Id = @Id";
        public static string QueryByDocumentId => "SELECT SD.ID, D.Id AS DocumentId, D.Name, D.FileName, SD.FitToWorkRecordFormID AS FormId FROM [app].FitToWorkRecordFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE D.Id = @Id";

        #endregion

        #region POST & PUT

        public static string Create => "INSERT INTO [admin].Documents (Name, Description, FileName, CreatedBy, CreatedDate, FormId) VALUES (@Name, @Description, @FileName, @CreatedBy, GETDATE(), @FormId); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        public static string InsertFitToWorkRecordFormDocument => "INSERT INTO [app].FitToWorkRecordFormDocument (FitToWorkRecordFormID, DocumentID) VALUES (@FitToWorkRecordFormID, @DocumentID);";
        public static string UpdateDocument => "UPDATE [admin].Documents SET Name=@Name, Description=@Description, FileName=@FileName, ModifiedBy=@ModifiedBy, ModifiedDate=@ModifiedDate WHERE Id=@Id";
        public static string UpdateMapping => "SELECT D.FileName, D.Id AS DocumentId FROM [app].FitToWorkRecordFormDocument T INNER JOIN [admin].Documents D ON T.DocumentID = D.Id WHERE T.Id = @Id";
        #endregion

        #region DELETE
        public static string Deletemapping => "DELETE FROM [app].FitToWorkRecordFormDocument WHERE DocumentID = @Id";
        public static string DeleteDocument => "DELETE FROM [admin].Documents WHERE Id = @Id";

        #endregion

    }
}
