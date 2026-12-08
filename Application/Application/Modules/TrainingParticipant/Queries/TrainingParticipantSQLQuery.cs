namespace Application.Modules.TrainingParticipant.Queries
{
    public static class TrainingParticipantSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TrainingParticipant 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TrainingParticipant";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TrainingParticipant]
                      (
                          TrainingSessionId,
                         CreatedBy,
                         CreatedDate,
                         EmployeeId,
                         AttendanceStatus,
                         AssessmentScore,
                         PassedFlag,
                         CertificateIssued
                      )
                      VALUES
                      (
                          @TrainingSessionId,
                         @CreatedBy,
                         @CreatedDate,
                         @EmployeeId,
                         @AttendanceStatus,
                         @AssessmentScore,
                         @PassedFlag,
                         @CertificateIssued
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TrainingParticipant 
               SET
                  TrainingSessionId = @TrainingSessionId,
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  EmployeeId = @EmployeeId,
                  AttendanceStatus = @AttendanceStatus,
                  AssessmentScore = @AssessmentScore,
                  PassedFlag = @PassedFlag,
                  CertificateIssued = @CertificateIssued 
               WHERE ID = @ID";

        #endregion

        #region TrainingParticipantForm POST & PUT
        public static string CreateTrainingParticipantForm => 
                    @"INSERT INTO [app].[TrainingParticipant]
                      (
                          EmployeeId,
                        AttendanceStatus,
                        AssessmentScore,
                        PassedFlag,
                        CertificateIssued,
                        CreatedBy,
                        CreatedDate,
                        TrainingSessionId
                      )
                      VALUES
                      (
                          @EmployeeId,
                        @AttendanceStatus,
                        @AssessmentScore,
                        @PassedFlag,
                        @CertificateIssued,
                        @CreatedBy,
                        @CreatedDate,
                        @TrainingSessionId
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTrainingParticipantForm => 
                      @"UPDATE [app].TrainingParticipant 
                        SET 
                           EmployeeId = @EmployeeId,
                           AttendanceStatus = @AttendanceStatus,
                           AssessmentScore = @AssessmentScore,
                           PassedFlag = @PassedFlag,
                           CertificateIssued = @CertificateIssued,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate,
                           TrainingSessionId = @TrainingSessionId 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TrainingParticipant]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TrainingParticipant.*,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         TrainingParticipant.AttendanceStatus,
                         TrainingParticipant.AssessmentScore,
                         TrainingParticipant.PassedFlag,
                         TrainingParticipant.CertificateIssued
                    FROM [app].[TrainingParticipant] TrainingParticipant
                    LEFT JOIN [app].[Employee] Employee_alias1 
                        ON TrainingParticipant.EmployeeId = Employee_alias1.ID
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TrainingParticipant.ID)
                     FROM [app].[TrainingParticipant] TrainingParticipant
                     LEFT JOIN [app].[Employee] Employee_alias1 
                        ON TrainingParticipant.EmployeeId = Employee_alias1.ID
                     ";
        #endregion

        #region LIST PROFILE 1051
        public static string BaseQuery_TrainingParticipantListProfile => 
                  @"SELECT
                         DISTINCT TrainingParticipant.ID,
                         TrainingParticipant.EmployeeId,
                         Employee_alias1.FirstName AS EmployeeId_Employee,
                         TrainingParticipant.AttendanceStatus,
                         TrainingParticipant.AssessmentScore,
                         TrainingParticipant.PassedFlag,
                         TrainingParticipant.CertificateIssued
                    FROM [app].[TrainingParticipant] TrainingParticipant
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON TrainingParticipant.EmployeeId = Employee_alias1.ID
                    ";
        public static string CountQuery_TrainingParticipantListProfile => 
                  @"SELECT COUNT(DISTINCT TrainingParticipant.ID)
                    FROM [app].[TrainingParticipant] TrainingParticipant
                    LEFT JOIN [app].[Employee] Employee_alias1 
                            ON TrainingParticipant.EmployeeId = Employee_alias1.ID
                    ";
        #endregion

    }
}
