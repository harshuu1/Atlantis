namespace Application.Modules.TrainingSession.Queries
{
    public static class TrainingSessionSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TrainingSession 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TrainingSession";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TrainingSession]
                      (
                          CreatedBy,
                         CreatedDate,
                         SessionCode,
                         CourseId,
                         PlantId,
                         SiteId,
                         InstructorName,
                         SessionDate,
                         DurationHours,
                         EnrolledCount,
                         CostPerParticipant,
                         TotalSessionCost,
                         SessionStatus
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @SessionCode,
                         @CourseId,
                         @PlantId,
                         @SiteId,
                         @InstructorName,
                         @SessionDate,
                         @DurationHours,
                         @EnrolledCount,
                         @CostPerParticipant,
                         @TotalSessionCost,
                         @SessionStatus
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TrainingSession 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  SessionCode = @SessionCode,
                  CourseId = @CourseId,
                  PlantId = @PlantId,
                  SiteId = @SiteId,
                  InstructorName = @InstructorName,
                  SessionDate = @SessionDate,
                  DurationHours = @DurationHours,
                  EnrolledCount = @EnrolledCount,
                  CostPerParticipant = @CostPerParticipant,
                  TotalSessionCost = @TotalSessionCost,
                  SessionStatus = @SessionStatus 
               WHERE ID = @ID";

        #endregion

        #region TrainingSessionForm POST & PUT
        public static string CreateTrainingSessionForm => 
                    @"INSERT INTO [app].[TrainingSession]
                      (
                          SessionCode,
                        CourseId,
                        PlantId,
                        SiteId,
                        InstructorName,
                        SessionDate,
                        DurationHours,
                        EnrolledCount,
                        CostPerParticipant,
                        TotalSessionCost,
                        SessionStatus,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @SessionCode,
                        @CourseId,
                        @PlantId,
                        @SiteId,
                        @InstructorName,
                        @SessionDate,
                        @DurationHours,
                        @EnrolledCount,
                        @CostPerParticipant,
                        @TotalSessionCost,
                        @SessionStatus,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTrainingSessionForm => 
                      @"UPDATE [app].TrainingSession 
                        SET 
                           SessionCode = @SessionCode,
                           CourseId = @CourseId,
                           PlantId = @PlantId,
                           SiteId = @SiteId,
                           InstructorName = @InstructorName,
                           SessionDate = @SessionDate,
                           DurationHours = @DurationHours,
                           EnrolledCount = @EnrolledCount,
                           CostPerParticipant = @CostPerParticipant,
                           TotalSessionCost = @TotalSessionCost,
                           SessionStatus = @SessionStatus,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TrainingSession]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TrainingSession.*,
                         TrainingSession.SessionCode,
                         TrainingCourse_alias1.CourseTitle AS CourseId_TrainingCourse,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         TrainingSession.InstructorName,
                         TrainingSession.SessionDate,
                         TrainingSession.DurationHours
                    FROM [app].[TrainingSession] TrainingSession
                    LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias1 
                        ON TrainingSession.CourseId = TrainingCourse_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON TrainingSession.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON TrainingSession.SiteId = OperationalSite_alias3.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TrainingSession.ID)
                     FROM [app].[TrainingSession] TrainingSession
                     LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias1 
                        ON TrainingSession.CourseId = TrainingCourse_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                        ON TrainingSession.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                        ON TrainingSession.SiteId = OperationalSite_alias3.ID
                     ";
        #endregion

        #region LIST PROFILE 1033
        public static string BaseQuery_TrainingSessionListProfile => 
                  @"SELECT
                         DISTINCT TrainingSession.ID,
                         TrainingSession.SessionCode,
                         TrainingSession.CourseId,
                         TrainingCourse_alias1.CourseTitle AS CourseId_TrainingCourse,
                         TrainingSession.PlantId,
                         BusinessUnit_alias2.BuName AS PlantId_BusinessUnit,
                         TrainingSession.SiteId,
                         OperationalSite_alias3.SiteName AS SiteId_OperationalSite,
                         TrainingSession.InstructorName,
                         TrainingSession.SessionDate,
                         TrainingSession.DurationHours
                    FROM [app].[TrainingSession] TrainingSession
                    LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias1 
                            ON TrainingSession.CourseId = TrainingCourse_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON TrainingSession.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON TrainingSession.SiteId = OperationalSite_alias3.ID
                    ";
        public static string CountQuery_TrainingSessionListProfile => 
                  @"SELECT COUNT(DISTINCT TrainingSession.ID)
                    FROM [app].[TrainingSession] TrainingSession
                    LEFT JOIN [app].[TrainingCourse] TrainingCourse_alias1 
                            ON TrainingSession.CourseId = TrainingCourse_alias1.ID
LEFT JOIN [app].[BusinessUnit] BusinessUnit_alias2 
                            ON TrainingSession.PlantId = BusinessUnit_alias2.ID
LEFT JOIN [app].[OperationalSite] OperationalSite_alias3 
                            ON TrainingSession.SiteId = OperationalSite_alias3.ID
                    ";
        #endregion

    }
}
