namespace Application.Modules.ActionItem.Queries
{
    public static class ActionItemSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].ActionItem 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].ActionItem";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[ActionItem]
                      (
                          CreatedBy,
                         CreatedDate,
                         ActionCode,
                         SourceModule,
                         SourceRecordRef,
                         PlantId,
                         AssignedEmpId,
                         ApproverEmpId,
                         PriorityId,
                         ActionDescription,
                         TargetDueDate,
                         ExtendedDueDate,
                         CompletionEvidenceNotes,
                         ActionStatus,
                         ApproverSignOff
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @ActionCode,
                         @SourceModule,
                         @SourceRecordRef,
                         @PlantId,
                         @AssignedEmpId,
                         @ApproverEmpId,
                         @PriorityId,
                         @ActionDescription,
                         @TargetDueDate,
                         @ExtendedDueDate,
                         @CompletionEvidenceNotes,
                         @ActionStatus,
                         @ApproverSignOff
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].ActionItem 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  ActionCode = @ActionCode,
                  SourceModule = @SourceModule,
                  SourceRecordRef = @SourceRecordRef,
                  PlantId = @PlantId,
                  AssignedEmpId = @AssignedEmpId,
                  ApproverEmpId = @ApproverEmpId,
                  PriorityId = @PriorityId,
                  ActionDescription = @ActionDescription,
                  TargetDueDate = @TargetDueDate,
                  ExtendedDueDate = @ExtendedDueDate,
                  CompletionEvidenceNotes = @CompletionEvidenceNotes,
                  ActionStatus = @ActionStatus,
                  ApproverSignOff = @ApproverSignOff 
               WHERE ID = @ID";

        #endregion

        #region ActionItemForm POST & PUT
        public static string CreateActionItemForm => 
                    @"INSERT INTO [app].[ActionItem]
                      (
                          ActionCode,
                        SourceModule,
                        SourceRecordRef,
                        PlantId,
                        AssignedEmpId,
                        ApproverEmpId,
                        PriorityId,
                        ActionDescription,
                        TargetDueDate,
                        ExtendedDueDate,
                        CompletionEvidenceNotes,
                        ActionStatus,
                        ApproverSignOff,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @ActionCode,
                        @SourceModule,
                        @SourceRecordRef,
                        @PlantId,
                        @AssignedEmpId,
                        @ApproverEmpId,
                        @PriorityId,
                        @ActionDescription,
                        @TargetDueDate,
                        @ExtendedDueDate,
                        @CompletionEvidenceNotes,
                        @ActionStatus,
                        @ApproverSignOff,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateActionItemForm => 
                      @"UPDATE [app].ActionItem 
                        SET 
                           ActionCode = @ActionCode,
                           SourceModule = @SourceModule,
                           SourceRecordRef = @SourceRecordRef,
                           PlantId = @PlantId,
                           AssignedEmpId = @AssignedEmpId,
                           ApproverEmpId = @ApproverEmpId,
                           PriorityId = @PriorityId,
                           ActionDescription = @ActionDescription,
                           TargetDueDate = @TargetDueDate,
                           ExtendedDueDate = @ExtendedDueDate,
                           CompletionEvidenceNotes = @CompletionEvidenceNotes,
                           ActionStatus = @ActionStatus,
                           ApproverSignOff = @ApproverSignOff,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[ActionItem]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT ActionItem.*,
                         ActionItem.ActionCode,
                         ActionItem.SourceModule,
                         ActionItem.SourceRecordRef,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         Employee_alias2.FirstName AS AssignedEmpId_Employee,
                         Employee_alias3.FirstName AS ApproverEmpId_Employee,
                         ActionPriority_alias4.PriorityName AS PriorityId_ActionPriority
                    FROM [app].[ActionItem] ActionItem
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ActionItem.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON ActionItem.AssignedEmpId = Employee_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON ActionItem.ApproverEmpId = Employee_alias3.ID
LEFT JOIN [app].[ActionPriority] ActionPriority_alias4 
                        ON ActionItem.PriorityId = ActionPriority_alias4.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT ActionItem.ID)
                     FROM [app].[ActionItem] ActionItem
                     LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                        ON ActionItem.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                        ON ActionItem.AssignedEmpId = Employee_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                        ON ActionItem.ApproverEmpId = Employee_alias3.ID
LEFT JOIN [app].[ActionPriority] ActionPriority_alias4 
                        ON ActionItem.PriorityId = ActionPriority_alias4.ID
                     ";
        #endregion

        #region LIST PROFILE 1039
        public static string BaseQuery_ActionItemListProfile => 
                  @"SELECT
                         DISTINCT ActionItem.ID,
                         ActionItem.ActionCode,
                         ActionItem.SourceModule,
                         ActionItem.SourceRecordRef,
                         ActionItem.PlantId,
                         BusinessUnit_alias1.BuName AS PlantId_BusinessUnit,
                         ActionItem.AssignedEmpId,
                         Employee_alias2.FirstName AS AssignedEmpId_Employee,
                         ActionItem.ApproverEmpId,
                         Employee_alias3.FirstName AS ApproverEmpId_Employee,
                         ActionItem.PriorityId,
                         ActionPriority_alias4.PriorityName AS PriorityId_ActionPriority
                    FROM [app].[ActionItem] ActionItem
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ActionItem.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON ActionItem.AssignedEmpId = Employee_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON ActionItem.ApproverEmpId = Employee_alias3.ID
LEFT JOIN [app].[ActionPriority] ActionPriority_alias4 
                            ON ActionItem.PriorityId = ActionPriority_alias4.ID
                    ";
        public static string CountQuery_ActionItemListProfile => 
                  @"SELECT COUNT(DISTINCT ActionItem.ID)
                    FROM [app].[ActionItem] ActionItem
                    LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias1 
                            ON ActionItem.PlantId = BusinessUnit_alias1.ID
LEFT JOIN [app].[Employee] Employee_alias2 
                            ON ActionItem.AssignedEmpId = Employee_alias2.ID
LEFT JOIN [app].[Employee] Employee_alias3 
                            ON ActionItem.ApproverEmpId = Employee_alias3.ID
LEFT JOIN [app].[ActionPriority] ActionPriority_alias4 
                            ON ActionItem.PriorityId = ActionPriority_alias4.ID
                    ";
        #endregion

    }
}
