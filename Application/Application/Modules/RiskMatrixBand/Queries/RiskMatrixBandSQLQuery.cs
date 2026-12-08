namespace Application.Modules.RiskMatrixBand.Queries
{
    public static class RiskMatrixBandSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].RiskMatrixBand 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].RiskMatrixBand";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[RiskMatrixBand]
                      (
                          CreatedBy,
                         CreatedDate,
                         MatrixCode,
                         BandName,
                         SeverityValue,
                         LikelihoodValue,
                         RiskScoreValue,
                         BandColor,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @MatrixCode,
                         @BandName,
                         @SeverityValue,
                         @LikelihoodValue,
                         @RiskScoreValue,
                         @BandColor,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].RiskMatrixBand 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  MatrixCode = @MatrixCode,
                  BandName = @BandName,
                  SeverityValue = @SeverityValue,
                  LikelihoodValue = @LikelihoodValue,
                  RiskScoreValue = @RiskScoreValue,
                  BandColor = @BandColor,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region RiskMatrixBandForm POST & PUT
        public static string CreateRiskMatrixBandForm => 
                    @"INSERT INTO [app].[RiskMatrixBand]
                      (
                          MatrixCode,
                        BandName,
                        SeverityValue,
                        LikelihoodValue,
                        RiskScoreValue,
                        BandColor,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @MatrixCode,
                        @BandName,
                        @SeverityValue,
                        @LikelihoodValue,
                        @RiskScoreValue,
                        @BandColor,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateRiskMatrixBandForm => 
                      @"UPDATE [app].RiskMatrixBand 
                        SET 
                           MatrixCode = @MatrixCode,
                           BandName = @BandName,
                           SeverityValue = @SeverityValue,
                           LikelihoodValue = @LikelihoodValue,
                           RiskScoreValue = @RiskScoreValue,
                           BandColor = @BandColor,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[RiskMatrixBand]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT RiskMatrixBand.*,
                         RiskMatrixBand.MatrixCode,
                         RiskMatrixBand.BandName,
                         RiskMatrixBand.SeverityValue,
                         RiskMatrixBand.LikelihoodValue,
                         RiskMatrixBand.RiskScoreValue,
                         RiskMatrixBand.BandColor,
                         RiskMatrixBand.IsActive
                    FROM [app].[RiskMatrixBand] RiskMatrixBand
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT RiskMatrixBand.ID)
                     FROM [app].[RiskMatrixBand] RiskMatrixBand
                     
                     ";
        #endregion

        #region LIST PROFILE 1010
        public static string BaseQuery_RiskMatrixBandListProfile => 
                  @"SELECT
                         DISTINCT RiskMatrixBand.ID,
                         RiskMatrixBand.MatrixCode,
                         RiskMatrixBand.BandName,
                         RiskMatrixBand.SeverityValue,
                         RiskMatrixBand.LikelihoodValue,
                         RiskMatrixBand.RiskScoreValue,
                         RiskMatrixBand.BandColor,
                         RiskMatrixBand.IsActive
                    FROM [app].[RiskMatrixBand] RiskMatrixBand
                    
                    ";
        public static string CountQuery_RiskMatrixBandListProfile => 
                  @"SELECT COUNT(DISTINCT RiskMatrixBand.ID)
                    FROM [app].[RiskMatrixBand] RiskMatrixBand
                    
                    ";
        #endregion

    }
}
