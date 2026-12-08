using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingCourse;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models.AppUser;
using Entities.Models.Request;
using Entities.Models.Response;
using static DapperDB.DapperDbContext;
using Interfaces;
using System.Text;
using Services;
using Application.Modules.TrainingCourse.Queries;
using Entities.Models.Auth;

using DTOs.TrainingCourse.List;
using Services.Helper;
namespace Repositories
{
    public class TrainingCourseRepository(DbContext context, UserInfo userInfo) : ITrainingCourse
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TrainingCourseModel?> GetTrainingCourseById(Int32  trainingcourse)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<TrainingCourseModel?>(TrainingCourseSQLQuery.GetById, new { Id = trainingcourse });


                return result;
        }
        public async Task<List<TrainingCourseModel>> GetAllTrainingCourse()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<TrainingCourseModel>(TrainingCourseSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetTrainingCourse(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingCourse.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingCourseSQLQuery.BaseQuery,
                TrainingCourseSQLQuery.CountQuery,
                orderBy: "TrainingCourse.Id",
                tableAlias: "TrainingCourse",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TrainingCourseModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTrainingCourse_TrainingCourseListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingCourse.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingCourseSQLQuery.BaseQuery_TrainingCourseListProfile,
                TrainingCourseSQLQuery.CountQuery_TrainingCourseListProfile,
                orderBy: "TrainingCourse.Id",
                tableAlias: "TrainingCourse",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<TrainingCourseListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTrainingCourse(TrainingCourseModel trainingcourse)
        {
            trainingcourse.CREATEDBY = _userInfo.UserId;
            trainingcourse.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TrainingCourseSQLQuery.Create, trainingcourse);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TrainingCourse" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTrainingCourse(TrainingCourseModel trainingcourse)
        {
            trainingcourse.MODIFIEDBY = _userInfo.UserId;
            trainingcourse.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TrainingCourseSQLQuery.Update, trainingcourse);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = trainingcourse.ID,
                    Message = "Updated and actions applied successfully"
                };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32)0, Message = "Failed to update the student. Please check if the ID is valid" };

            }
        }

        #endregion

        #region DELETE

        public async Task<bool> DeleteTrainingCourse(Int32 trainingcourse)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(TrainingCourseSQLQuery.Delete, new { Id = trainingcourse });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TrainingCourseForm
        public async Task<CreationResponseModel<Int32>> CreateTrainingCourseForm(TrainingCourseModel trainingcourse)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingCourseSQLQuery.CreateTrainingCourseForm, trainingcourse);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTrainingCourseForm(TrainingCourseModel trainingcourse)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingCourseSQLQuery.UpdateTrainingCourseForm, trainingcourse);
             return new CreationResponseModel<Int32>{Id=trainingcourse.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<TrainingCourseReferenceResponse>> GetTrainingCourseAllControlReferencesAsync(Int32 trainingcourseId)
         {
             using var connection = _context.CreateConnection();
             var response = new TrainingCourseReferenceResponse
             {
                TrainingCourseId = trainingcourseId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("TrainingSession","CourseId","TrainingCourse","CourseTitle","Training Course","TrainingSessionForm"),
               ("EmployeeCertification","CourseId","TrainingCourse","CourseTitle","Course / Competency","EmployeeCertificationForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @trainingcourseId";

               var values = (await connection.QueryAsync<string>(sql, new { trainingcourseId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @trainingcourseId";

               var values = (await connection.QueryAsync<string>(sql, new { trainingcourseId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<TrainingCourseReferenceResponse> { response };
         }
         private static void InitResponseBuckets(TrainingCourseReferenceResponse response,string formName,string uiLabel)
         {
             if (!response.ChildTableNames.Contains(formName))
               response.ChildTableNames.Add(formName);

             if (!response.ParentFieldByTable.ContainsKey(formName))
               response.ParentFieldByTable[formName] = new List<string>();

             if (!response.ParentFieldByTable[formName].Contains(uiLabel))
               response.ParentFieldByTable[formName].Add(uiLabel);

             if (!response.NamesByTable.ContainsKey(formName))
               response.NamesByTable[formName] = new List<string>();
         }
        public async Task<IEnumerable<TrainingCourseReferenceResponse>> GetTrainingCourseReferencesAsync(Int32 trainingcourseId)
        {
            var allResponses = new List<TrainingCourseReferenceResponse>();

            var checkboxResponses = await GetTrainingCourseAllControlReferencesAsync(trainingcourseId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetTrainingCourseAllControlReferencesAsync(trainingcourseId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
