namespace Application.Modules.ServiceQualityEventFormDocument.Queries
{
    public static class ServiceQualityEventFormDocumentSQLQuery
    {

        #region GET

        public static string GetById => "SELECT SD.Id AS Id, D.Id AS DocumentId, D.Name, D.FileName, D.Description FROM [app].ServiceQualityEventFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE SD.ID = @Id";
        public static string GetFileNameById => "SELECT FileName FROM [admin].Documents WHERE Id = @Id";
        public static string GetAll => "SELECT d.Id AS DocumentId, d.Name, d.FileName FROM [app].ServiceQualityEventFormDocument t INNER JOIN [admin].Documents d ON t.DocumentID = d.Id WHERE t.ServiceQualityEventFormID = @Id";
        public static string GetDocumentCount => "SELECT COUNT(1) FROM [admin].Documents WHERE Id = @Id";
        public static string QueryByDocumentId => "SELECT SD.ID, D.Id AS DocumentId, D.Name, D.FileName, SD.ServiceQualityEventFormID AS FormId FROM [app].ServiceQualityEventFormDocument AS SD INNER JOIN [admin].Documents AS D ON SD.DocumentID = D.Id WHERE D.Id = @Id";

        #endregion

        #region POST & PUT

        public static string Create => "INSERT INTO [admin].Documents (Name, Description, FileName, CreatedBy, CreatedDate, FormId) VALUES (@Name, @Description, @FileName, @CreatedBy, GETDATE(), @FormId); SELECT CAST(SCOPE_IDENTITY() AS INT);";
        public static string InsertServiceQualityEventFormDocument => "INSERT INTO [app].ServiceQualityEventFormDocument (ServiceQualityEventFormID, DocumentID) VALUES (@ServiceQualityEventFormID, @DocumentID);";
        public static string UpdateDocument => "UPDATE [admin].Documents SET Name=@Name, Description=@Description, FileName=@FileName, ModifiedBy=@ModifiedBy, ModifiedDate=@ModifiedDate WHERE Id=@Id";
        public static string UpdateMapping => "SELECT D.FileName, D.Id AS DocumentId FROM [app].ServiceQualityEventFormDocument T INNER JOIN [admin].Documents D ON T.DocumentID = D.Id WHERE T.Id = @Id";
        #endregion

        #region DELETE
        public static string Deletemapping => "DELETE FROM [app].ServiceQualityEventFormDocument WHERE DocumentID = @Id";
        public static string DeleteDocument => "DELETE FROM [admin].Documents WHERE Id = @Id";

        #endregion

    }
}
