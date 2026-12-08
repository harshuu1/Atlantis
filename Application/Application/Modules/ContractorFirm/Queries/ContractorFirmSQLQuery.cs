namespace Application.Modules.ContractorFirm.Queries
{
    public static class ContractorFirmSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ContractorFirm 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ContractorFirm";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ContractorFirm]
                      (
                          CreatedBy,
                         CreatedDate,
                         ContractorCode,
                         ContractorName,
                         ServiceScope,
                         ContactEmail,
                         PhoneNo,
                         SafetyRating,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ContractorCode,
                         @ContractorName,
                         @ServiceScope,
                         @ContactEmail,
                         @PhoneNo,
                         @SafetyRating,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ContractorFirm 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ContractorCode = @ContractorCode,
                  ContractorName = @ContractorName,
                  ServiceScope = @ServiceScope,
                  ContactEmail = @ContactEmail,
                  PhoneNo = @PhoneNo,
                  SafetyRating = @SafetyRating,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region ContractorFirmForm POST & PUT
        public static string CreateContractorFirmForm => 
                    @"INSERT INTO [app].[ContractorFirm]
                      (
                          ContractorCode,
                        ContractorName,
                        ServiceScope,
                        ContactEmail,
                        PhoneNo,
                        SafetyRating,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ContractorCode,
                        @ContractorName,
                        @ServiceScope,
                        @ContactEmail,
                        @PhoneNo,
                        @SafetyRating,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateContractorFirmForm => 
                      @"UPDATE [app].ContractorFirm 
                        SET 
                           ContractorCode = @ContractorCode,
                           ContractorName = @ContractorName,
                           ServiceScope = @ServiceScope,
                           ContactEmail = @ContactEmail,
                           PhoneNo = @PhoneNo,
                           SafetyRating = @SafetyRating,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ContractorFirm]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ContractorFirm.*,
                         ContractorFirm.ContractorCode,
                         ContractorFirm.ContractorName,
                         ContractorFirm.ServiceScope,
                         ContractorFirm.ContactEmail,
                         ContractorFirm.PhoneNo,
                         ContractorFirm.SafetyRating,
                         ContractorFirm.IsActive
                    FROM [app].[ContractorFirm] ContractorFirm
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ContractorFirm.ID)
                     FROM [app].[ContractorFirm] ContractorFirm
                     
                     ";
        #endregion

        #region LIST PROFILE 1007
        public static string BaseQuery_ContractorFirmListProfile => 
                  @"SELECT
                         DISTINCT ContractorFirm.ID,
                         ContractorFirm.ContractorCode,
                         ContractorFirm.ContractorName,
                         ContractorFirm.ServiceScope,
                         ContractorFirm.ContactEmail,
                         ContractorFirm.PhoneNo,
                         ContractorFirm.SafetyRating,
                         ContractorFirm.IsActive
                    FROM [app].[ContractorFirm] ContractorFirm
                    
                    ";
        public static string CountQuery_ContractorFirmListProfile => 
                  @"SELECT COUNT(DISTINCT ContractorFirm.ID)
                    FROM [app].[ContractorFirm] ContractorFirm
                    
                    ";
        #endregion

    }
}
