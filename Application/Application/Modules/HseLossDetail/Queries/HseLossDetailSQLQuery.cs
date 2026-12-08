namespace Application.Modules.HseLossDetail.Queries
{
    public static class HseLossDetailSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].HseLossDetail 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].HseLossDetail";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[HseLossDetail]
                      (
                          HseIncidentId,
                         CreatedBy,
                         CreatedDate,
                         LossCategory,
                         AffectedItemOrPerson,
                         InjuryOrDamageType,
                         QuantityLost,
                         UnitCost,
                         TotalLossCost,
                         Remarks
                      )
                      VALUES
                      (
                          @HseIncidentId,
                         @CreatedBy,
                         @CreatedDate,
                         @LossCategory,
                         @AffectedItemOrPerson,
                         @InjuryOrDamageType,
                         @QuantityLost,
                         @UnitCost,
                         @TotalLossCost,
                         @Remarks
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].HseLossDetail 
               SET
                  HseIncidentId = @HseIncidentId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  LossCategory = @LossCategory,
                  AffectedItemOrPerson = @AffectedItemOrPerson,
                  InjuryOrDamageType = @InjuryOrDamageType,
                  QuantityLost = @QuantityLost,
                  UnitCost = @UnitCost,
                  TotalLossCost = @TotalLossCost,
                  Remarks = @Remarks 
               WHERE ID = @ID";

        #endregion

        #region HseLossDetailForm POST & PUT
        public static string CreateHseLossDetailForm => 
                    @"INSERT INTO [app].[HseLossDetail]
                      (
                          LossCategory,
                        AffectedItemOrPerson,
                        InjuryOrDamageType,
                        QuantityLost,
                        UnitCost,
                        TotalLossCost,
                        Remarks,
                        CreatedBy,
                        CreatedDate,
                        HseIncidentId
                      )
                      VALUES
                      (
                          @LossCategory,
                        @AffectedItemOrPerson,
                        @InjuryOrDamageType,
                        @QuantityLost,
                        @UnitCost,
                        @TotalLossCost,
                        @Remarks,
                        @CreatedBy,
                        @CreatedDate,
                        @HseIncidentId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateHseLossDetailForm => 
                      @"UPDATE [app].HseLossDetail 
                        SET 
                           LossCategory = @LossCategory,
                           AffectedItemOrPerson = @AffectedItemOrPerson,
                           InjuryOrDamageType = @InjuryOrDamageType,
                           QuantityLost = @QuantityLost,
                           UnitCost = @UnitCost,
                           TotalLossCost = @TotalLossCost,
                           Remarks = @Remarks,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           HseIncidentId = @HseIncidentId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[HseLossDetail]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT HseLossDetail.*,
                         HseLossDetail.LossCategory,
                         HseLossDetail.AffectedItemOrPerson,
                         HseLossDetail.InjuryOrDamageType,
                         HseLossDetail.QuantityLost,
                         HseLossDetail.UnitCost,
                         HseLossDetail.TotalLossCost,
                         HseLossDetail.Remarks
                    FROM [app].[HseLossDetail] HseLossDetail
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT HseLossDetail.ID)
                     FROM [app].[HseLossDetail] HseLossDetail
                     
                     ";
        #endregion

        #region LIST PROFILE 1045
        public static string BaseQuery_HseLossDetailListProfile => 
                  @"SELECT
                         DISTINCT HseLossDetail.ID,
                         HseLossDetail.LossCategory,
                         HseLossDetail.AffectedItemOrPerson,
                         HseLossDetail.InjuryOrDamageType,
                         HseLossDetail.QuantityLost,
                         HseLossDetail.UnitCost,
                         HseLossDetail.TotalLossCost,
                         HseLossDetail.Remarks
                    FROM [app].[HseLossDetail] HseLossDetail
                    
                    ";
        public static string CountQuery_HseLossDetailListProfile => 
                  @"SELECT COUNT(DISTINCT HseLossDetail.ID)
                    FROM [app].[HseLossDetail] HseLossDetail
                    
                    ";
        #endregion

    }
}
