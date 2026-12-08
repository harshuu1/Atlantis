namespace Application.Modules.TrainingCourse.Queries
{
    public static class TrainingCourseSQLQuery
    {

        #region GET

        public static string GetById => 
                 @"SELECT * 
                   FROM [app].TrainingCourse 
                   WHERE ID = @ID";
        public static string GetAll => "";
        public static string Get => 
          @"SELECT *
            FROM [app].TrainingCourse";

        #endregion

        #region POST & PUT

        public static string Create =>
                    @"INSERT INTO [app].[TrainingCourse]
                      (
                          CreatedBy,
                         CreatedDate,
                         CourseCode,
                         CourseTitle,
                         CourseCategory,
                         InstituteName,
                         ValidityMonths,
                         StandardFee,
                         IsMandatory,
                         IsActive
                      )
                      VALUES
                      (
                          @CreatedBy,
                         @CreatedDate,
                         @CourseCode,
                         @CourseTitle,
                         @CourseCategory,
                         @InstituteName,
                         @ValidityMonths,
                         @StandardFee,
                         @IsMandatory,
                         @IsActive
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string Update => 
             @"UPDATE [app].TrainingCourse 
               SET
                  ModifiedBy = @ModifiedBy,
                  ModifiedDate = @ModifiedDate,
                  CourseCode = @CourseCode,
                  CourseTitle = @CourseTitle,
                  CourseCategory = @CourseCategory,
                  InstituteName = @InstituteName,
                  ValidityMonths = @ValidityMonths,
                  StandardFee = @StandardFee,
                  IsMandatory = @IsMandatory,
                  IsActive = @IsActive 
               WHERE ID = @ID";

        #endregion

        #region TrainingCourseForm POST & PUT
        public static string CreateTrainingCourseForm => 
                    @"INSERT INTO [app].[TrainingCourse]
                      (
                          CourseCode,
                        CourseTitle,
                        CourseCategory,
                        InstituteName,
                        ValidityMonths,
                        StandardFee,
                        IsMandatory,
                        IsActive,
                        CreatedBy,
                        CreatedDate
                      )
                      VALUES
                      (
                          @CourseCode,
                        @CourseTitle,
                        @CourseCategory,
                        @InstituteName,
                        @ValidityMonths,
                        @StandardFee,
                        @IsMandatory,
                        @IsActive,
                        @CreatedBy,
                        @CreatedDate
                      );

                      SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;";
        public static string UpdateTrainingCourseForm => 
                      @"UPDATE [app].TrainingCourse 
                        SET 
                           CourseCode = @CourseCode,
                           CourseTitle = @CourseTitle,
                           CourseCategory = @CourseCategory,
                           InstituteName = @InstituteName,
                           ValidityMonths = @ValidityMonths,
                           StandardFee = @StandardFee,
                           IsMandatory = @IsMandatory,
                           IsActive = @IsActive,
                           ModifiedBy = @ModifiedBy,
                           ModifiedDate = @ModifiedDate 
                        WHERE ID = @ID";
        #endregion


        #region DELETE

        public static string Delete => 
             @"DELETE FROM [app].[TrainingCourse]
               WHERE ID = @ID";

        #endregion

        #region LIST Entity(BASE & COUNT)

        public static string BaseQuery => 
                  @"SELECT 
                         DISTINCT TrainingCourse.*,
                         TrainingCourse.CourseCode,
                         TrainingCourse.CourseTitle,
                         TrainingCourse.CourseCategory,
                         TrainingCourse.InstituteName,
                         TrainingCourse.ValidityMonths,
                         TrainingCourse.StandardFee,
                         TrainingCourse.IsMandatory
                    FROM [app].[TrainingCourse] TrainingCourse
                    
                    ";
        public static string CountQuery => 
                   @"SELECT COUNT(DISTINCT TrainingCourse.ID)
                     FROM [app].[TrainingCourse] TrainingCourse
                     
                     ";
        #endregion

        #region LIST PROFILE 1015
        public static string BaseQuery_TrainingCourseListProfile => 
                  @"SELECT
                         DISTINCT TrainingCourse.ID,
                         TrainingCourse.CourseCode,
                         TrainingCourse.CourseTitle,
                         TrainingCourse.CourseCategory,
                         TrainingCourse.InstituteName,
                         TrainingCourse.ValidityMonths,
                         TrainingCourse.StandardFee,
                         TrainingCourse.IsMandatory
                    FROM [app].[TrainingCourse] TrainingCourse
                    
                    ";
        public static string CountQuery_TrainingCourseListProfile => 
                  @"SELECT COUNT(DISTINCT TrainingCourse.ID)
                    FROM [app].[TrainingCourse] TrainingCourse
                    
                    ";
        #endregion

    }
}
