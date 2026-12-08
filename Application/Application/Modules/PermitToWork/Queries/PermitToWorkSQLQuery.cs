namespace Application.Modules.PermitToWork.Queries
{
    public static class PermitToWorkSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT 
                       PermitToWork.*, 
                       STRING_AGG(CAST(ms_PrecautionsSelected.ID AS VARCHAR), ',') AS PrecautionsSelected_PermitPrecautionIds
                   FROM [app].PermitToWork
                   
                   LEFT JOIN [app].PermitToWork_PrecautionsSelected msm_PrecautionsSelected 
                        ON msm_PrecautionsSelected.PermitToWorkID = PermitToWork.ID

                   LEFT JOIN [app].PermitPrecaution ms_PrecautionsSelected
                        ON ms_PrecautionsSelected.ID = msm_PrecautionsSelected.PermitPrecautionID
                   WHERE PermitToWork.ID = @ID
                   GROUP BY PermitToWork.ID, PermitToWork.CreatedBy, PermitToWork.ModifiedBy, PermitToWork.CreatedDate, PermitToWork.ModifiedDate, PermitToWork.PtwNumber, PermitToWork.PermitBarcode, PermitToWork.PermitTypeId, PermitToWork.PlantId, PermitToWork.SiteId, PermitToWork.WorkLocationId, PermitToWork.ContractorId, PermitToWork.ApplicantEmpId, PermitToWork.ScopeSummary, PermitToWork.ValidFrom, PermitToWork.ValidTo, PermitToWork.GasTestRequired, PermitToWork.IsolationVerified, PermitToWork.PtwStatus, PermitToWork.CloseoutRemarks, PermitToWork.IssuerSignature, PermitToWork.PtwNumber, PermitToWork.PermitBarcode, PermitToWork.PermitTypeId, PermitToWork.PlantId, PermitToWork.SiteId, PermitToWork.WorkLocationId, PermitToWork.ContractorId, PermitToWork.ApplicantEmpId, PermitToWork.ScopeSummary, PermitToWork.ValidFrom, PermitToWork.ValidTo, PermitToWork.GasTestRequired, PermitToWork.IsolationVerified, PermitToWork.PtwStatus, PermitToWork.CloseoutRemarks, PermitToWork.IssuerSignature";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].PermitToWork";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[PermitToWork]
                      (
                          CreatedBy,
                         CreatedDate,
                         PtwNumber,
                         PermitBarcode,
                         PermitTypeId,
                         PlantId,
                         SiteId,
                         WorkLocationId,
                         ContractorId,
                         ApplicantEmpId,
                         ScopeSummary,
                         ValidFrom,
                         ValidTo,
                         GasTestRequired,
                         IsolationVerified,
                         PtwStatus,
                         CloseoutRemarks,
                         IssuerSignature
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @PtwNumber,
                         @PermitBarcode,
                         @PermitTypeId,
                         @PlantId,
                         @SiteId,
                         @WorkLocationId,
                         @ContractorId,
                         @ApplicantEmpId,
                         @ScopeSummary,
                         @ValidFrom,
                         @ValidTo,
                         @GasTestRequired,
                         @IsolationVerified,
                         @PtwStatus,
                         @CloseoutRemarks,
                         @IssuerSignature
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].PermitToWork 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  PtwNumber = @PtwNumber,
                  PermitBarcode = @PermitBarcode,
                  PermitTypeId = @PermitTypeId,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  WorkLocationId = @WorkLocationId,
                  ContractorId = @ContractorId,
                  ApplicantEmpId = @ApplicantEmpId,
                  ScopeSummary = @ScopeSummary,
                  ValidFrom = @ValidFrom,
                  ValidTo = @ValidTo,
                  GasTestRequired = @GasTestRequired,
                  IsolationVerified = @IsolationVerified,
                  PtwStatus = @PtwStatus,
                  CloseoutRemarks = @CloseoutRemarks,
                  IssuerSignature = @IssuerSignature 
               WHERE ID = @ID";

        #endregion

        #region PermitToWorkForm POST & PUT
        public static string CreatePermitToWorkForm => 
                    @"INSERT INTO [app].[PermitToWork]
                      (
                          PtwNumber,
                        PermitBarcode,
                        PermitTypeId,
                        PlantId,
                        SiteId,
                        WorkLocationId,
                        ContractorId,
                        ApplicantEmpId,
                        ScopeSummary,
                        ValidFrom,
                        ValidTo,
                        GasTestRequired,
                        IsolationVerified,
                        PtwStatus,
                        CloseoutRemarks,
                        IssuerSignature,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @PtwNumber,
                        @PermitBarcode,
                        @PermitTypeId,
                        @PlantId,
                        @SiteId,
                        @WorkLocationId,
                        @ContractorId,
                        @ApplicantEmpId,
                        @ScopeSummary,
                        @ValidFrom,
                        @ValidTo,
                        @GasTestRequired,
                        @IsolationVerified,
                        @PtwStatus,
                        @CloseoutRemarks,
                        @IssuerSignature,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdatePermitToWorkForm => 
                      @"UPDATE [app].PermitToWork 
                        SET 
                           PtwNumber = @PtwNumber,
                           PermitBarcode = @PermitBarcode,
                           PermitTypeId = @PermitTypeId,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           WorkLocationId = @WorkLocationId,
                           ContractorId = @ContractorId,
                           ApplicantEmpId = @ApplicantEmpId,
                           ScopeSummary = @ScopeSummary,
                           ValidFrom = @ValidFrom,
                           ValidTo = @ValidTo,
                           GasTestRequired = @GasTestRequired,
                           IsolationVerified = @IsolationVerified,
                           PtwStatus = @PtwStatus,
                           CloseoutRemarks = @CloseoutRemarks,
                           IssuerSignature = @IssuerSignature,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[PermitToWork]
               WHERE ID = @ID";

        #endregion

        #region Mapping Queries PermitToWork_PrecautionsSelected
        public static string InsertPermitToWork_PrecautionsSelectedMappings => "INSERT INTO [app].[PermitToWork_PrecautionsSelected] (PermitToWorkID, [PermitPrecautionID]) VALUES (@PermitToWorkID, @PermitPrecautionID)";
        public static string DeletePermitToWork_PrecautionsSelectedMappingsByPermitToWorkId => "DELETE FROM [app].[PermitToWork_PrecautionsSelected] WHERE PermitToWorkID = @PermitToWorkID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT PermitToWork.*,
                         PermitToWork.PtwNumber,
                         PermitTypeMaster_alias1.PermitTypeName AS PermitTypeId_PermitTypeMaster,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         WorkLocation_alias4.LocationName AS WorkLocationId_WorkLocation,
                         ContractorFirm_alias5.ContractorName AS ContractorId_ContractorFirm,
                         Employee_alias6.FirstName AS ApplicantEmpId_Employee
                    FROM [app].[PermitToWork] PermitToWork
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                        ON PermitToWork.PermitTypeId = PermitTypeMaster_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON PermitToWork.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON PermitToWork.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias4 
                        ON PermitToWork.WorkLocationId = WorkLocation_alias4.ID
LEFT JOIN [app].[ContractorFirm] ContractorFirm_alias5 
                        ON PermitToWork.ContractorId = ContractorFirm_alias5.ID
LEFT JOIN [app].[Employee] Employee_alias6 
                        ON PermitToWork.ApplicantEmpId = Employee_alias6.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT PermitToWork.ID)
                     FROM [app].[PermitToWork] PermitToWork
                     LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                        ON PermitToWork.PermitTypeId = PermitTypeMaster_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON PermitToWork.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON PermitToWork.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias4 
                        ON PermitToWork.WorkLocationId = WorkLocation_alias4.ID
LEFT JOIN [app].[ContractorFirm] ContractorFirm_alias5 
                        ON PermitToWork.ContractorId = ContractorFirm_alias5.ID
LEFT JOIN [app].[Employee] Employee_alias6 
                        ON PermitToWork.ApplicantEmpId = Employee_alias6.ID
                     ";
        #endregion

        #region LIST PROFILE 1026
        public static string BaseQuery_PermitToWorkListProfile => 
                  @"SELECT
                         DISTINCT PermitToWork.ID,
                         PermitToWork.PtwNumber,
                         PermitToWork.PermitTypeId,
                         PermitTypeMaster_alias1.PermitTypeName AS PermitTypeId_PermitTypeMaster,
                         PermitToWork.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         PermitToWork.SiteId,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         PermitToWork.WorkLocationId,
                         WorkLocation_alias4.LocationName AS WorkLocationId_WorkLocation,
                         PermitToWork.ContractorId,
                         ContractorFirm_alias5.ContractorName AS ContractorId_ContractorFirm,
                         PermitToWork.ApplicantEmpId,
                         Employee_alias6.FirstName AS ApplicantEmpId_Employee
                    FROM [app].[PermitToWork] PermitToWork
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                            ON PermitToWork.PermitTypeId = PermitTypeMaster_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON PermitToWork.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON PermitToWork.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias4 
                            ON PermitToWork.WorkLocationId = WorkLocation_alias4.ID
LEFT JOIN [app].[ContractorFirm] ContractorFirm_alias5 
                            ON PermitToWork.ContractorId = ContractorFirm_alias5.ID
LEFT JOIN [app].[Employee] Employee_alias6 
                            ON PermitToWork.ApplicantEmpId = Employee_alias6.ID
                    ";
        public static string CountQuery_PermitToWorkListProfile => 
                  @"SELECT COUNT(DISTINCT PermitToWork.ID)
                    FROM [app].[PermitToWork] PermitToWork
                    LEFT JOIN [app].[PermitTypeMaster] PermitTypeMaster_alias1 
                            ON PermitToWork.PermitTypeId = PermitTypeMaster_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON PermitToWork.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON PermitToWork.SiteId = OperationalSite_alias3.ID
LEFT JOIN [app].[WorkLocation] WorkLocation_alias4 
                            ON PermitToWork.WorkLocationId = WorkLocation_alias4.ID
LEFT JOIN [app].[ContractorFirm] ContractorFirm_alias5 
                            ON PermitToWork.ContractorId = ContractorFirm_alias5.ID
LEFT JOIN [app].[Employee] Employee_alias6 
                            ON PermitToWork.ApplicantEmpId = Employee_alias6.ID
                    ";
        #endregion

    }
}
