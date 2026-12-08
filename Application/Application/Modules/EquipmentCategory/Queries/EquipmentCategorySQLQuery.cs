namespace Application.Modules.EquipmentCategory.Queries
{
    public static class EquipmentCategorySQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].EquipmentCategory 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].EquipmentCategory";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[EquipmentCategory]
                      (
                          CreatedBy,
                         CreatedDate,
                         EquipCatCode,
                         CategoryName,
                         InspectionCycleDays,
                         RequiresCalibration,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @EquipCatCode,
                         @CategoryName,
                         @InspectionCycleDays,
                         @RequiresCalibration,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].EquipmentCategory 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EquipCatCode = @EquipCatCode,
                  CategoryName = @CategoryName,
                  InspectionCycleDays = @InspectionCycleDays,
                  RequiresCalibration = @RequiresCalibration,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region EquipmentCategoryForm POST & PUT
        public static string CreateEquipmentCategoryForm => 
                    @"INSERT INTO [app].[EquipmentCategory]
                      (
                          EquipCatCode,
                        CategoryName,
                        InspectionCycleDays,
                        RequiresCalibration,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @EquipCatCode,
                        @CategoryName,
                        @InspectionCycleDays,
                        @RequiresCalibration,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateEquipmentCategoryForm => 
                      @"UPDATE [app].EquipmentCategory 
                        SET 
                           EquipCatCode = @EquipCatCode,
                           CategoryName = @CategoryName,
                           InspectionCycleDays = @InspectionCycleDays,
                           RequiresCalibration = @RequiresCalibration,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[EquipmentCategory]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT EquipmentCategory.*,
                         EquipmentCategory.EquipCatCode,
                         EquipmentCategory.CategoryName,
                         EquipmentCategory.InspectionCycleDays,
                         EquipmentCategory.RequiresCalibration,
                         EquipmentCategory.IsActive
                    FROM [app].[EquipmentCategory] EquipmentCategory
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT EquipmentCategory.ID)
                     FROM [app].[EquipmentCategory] EquipmentCategory
                     
                     ";
        #endregion

        #region LIST PROFILE 1016
        public static string BaseQuery_EquipmentCategoryListProfile => 
                  @"SELECT
                         DISTINCT EquipmentCategory.ID,
                         EquipmentCategory.EquipCatCode,
                         EquipmentCategory.CategoryName,
                         EquipmentCategory.InspectionCycleDays,
                         EquipmentCategory.RequiresCalibration,
                         EquipmentCategory.IsActive
                    FROM [app].[EquipmentCategory] EquipmentCategory
                    
                    ";
        public static string CountQuery_EquipmentCategoryListProfile => 
                  @"SELECT COUNT(DISTINCT EquipmentCategory.ID)
                    FROM [app].[EquipmentCategory] EquipmentCategory
                    
                    ";
        #endregion

    }
}
