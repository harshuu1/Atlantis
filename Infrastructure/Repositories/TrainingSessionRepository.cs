using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.TrainingSession;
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
using Application.Modules.TrainingSession.Queries;
using Entities.Models.Auth;

using DTOs.TrainingSession.List;
using Services.Helper;
namespace Repositories
{
    public class TrainingSessionRepository(DbContext context, UserInfo userInfo) : ITrainingSession
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<TrainingSessionModel?> GetTrainingSessionById(Int32  trainingsession)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(TrainingSessionSQLQuery.GetById, "TrainingSession", userPlantId) : TrainingSessionSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<TrainingSessionModel?>(sqlById, new { Id = trainingsession, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<TrainingSessionModel>> GetAllTrainingSession()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(TrainingSessionSQLQuery.Get, "TrainingSession", userPlantId) : TrainingSessionSQLQuery.Get;
               var result= await connection.QueryAsync<TrainingSessionModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetTrainingSession(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingSession.Id",
                ["CourseId_TrainingCourse"] = "TrainingCourse_alias1.CourseTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[TrainingSession].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingSessionSQLQuery.BaseQuery,
                TrainingSessionSQLQuery.CountQuery,
                orderBy: "TrainingSession.Id",
                tableAlias: "TrainingSession",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<TrainingSessionModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetTrainingSession_TrainingSessionListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "TrainingSession.Id",
                ["CourseId_TrainingCourse"] = "TrainingCourse_alias1.CourseTitle",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[TrainingSession].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                TrainingSessionSQLQuery.BaseQuery_TrainingSessionListProfile,
                TrainingSessionSQLQuery.CountQuery_TrainingSessionListProfile,
                orderBy: "TrainingSession.Id",
                tableAlias: "TrainingSession",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<TrainingSessionListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateTrainingSession(TrainingSessionModel trainingsession)
        {
            trainingsession.CREATEDBY = _userInfo.UserId;
            trainingsession.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(trainingsession, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(TrainingSessionSQLQuery.Create, trainingsession);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create TrainingSession" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateTrainingSession(TrainingSessionModel trainingsession)
        {
            trainingsession.MODIFIEDBY = _userInfo.UserId;
            trainingsession.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(TrainingSessionSQLQuery.GetById, "TrainingSession", userPlantId), new { Id = trainingsession.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(trainingsession, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(TrainingSessionSQLQuery.Update, trainingsession);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = trainingsession.ID,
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

        public async Task<bool> DeleteTrainingSession(Int32 trainingsession)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(TrainingSessionSQLQuery.Delete, "", userPlantId) : TrainingSessionSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = trainingsession, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for TrainingSessionForm
        public async Task<CreationResponseModel<Int32>> CreateTrainingSessionForm(TrainingSessionModel trainingsession)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(trainingsession, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingSessionSQLQuery.CreateTrainingSessionForm, trainingsession);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateTrainingSessionForm(TrainingSessionModel trainingsession)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(TrainingSessionSQLQuery.GetById, "TrainingSession", userPlantId), new { Id = trainingsession.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(trainingsession, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(TrainingSessionSQLQuery.UpdateTrainingSessionForm, trainingsession);
             return new CreationResponseModel<Int32>{Id=trainingsession.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<TrainingSessionReferenceResponse>> GetTrainingSessionDocumentReferencesAsync(Int32 trainingsessionId)
        {
            using var connection = _context.CreateConnection();

            var response = new TrainingSessionReferenceResponse()
            {
                TrainingSessionId = trainingsessionId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("TrainingSessionFormDocument", "TrainingSessionFormId", "TrainingSessionFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @trainingsessionId";
            var refs = (await connection.QueryAsync<string>(sql, new { trainingsessionId })).ToList();
            if (!refs.Any())
              continue;

                response.HasChildReferences = true;
                response.ChildTableNames.Add(map.FormName);
                var visible = refs.Take(3).ToList();
                 var remaining = refs.Count - visible.Count;
                if (remaining > 0)
                {
                     visible.Add($"+{remaining} more...");
                     response.MoreCountByTable[map.FormName] = remaining;
                }
                response.NamesByTable[map.FormName] = visible;
                response.DocumentName.AddRange(visible);
            }

            return new List<TrainingSessionReferenceResponse> { response };
        }
        public async Task<IEnumerable<TrainingSessionReferenceResponse>> GetTrainingSessionReferencesAsync(Int32 trainingsessionId)
        {
            var allResponses = new List<TrainingSessionReferenceResponse>();

            var documentResponses = await GetTrainingSessionDocumentReferencesAsync(trainingsessionId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetTrainingSessionParentChildReferencesAsync(trainingsessionId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<TrainingSessionReferenceResponse>> GetTrainingSessionParentChildReferencesAsync(Int32 trainingsessionId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new TrainingSessionReferenceResponse()
              {
                  ParentIdColumn = trainingsessionId,
                   ChildTableNames = new List<string>(),
                   NamesByTable = new Dictionary<string, List<string>>(),
                   MoreCountByTable = new Dictionary<string, int>(),
                   DisplayColumnByTable = new Dictionary<string, string>(),
              };
               var childTableMappings = new List<(string TableName,string ForeignKey,string FormName,string DisplayColumn,string UiDisplayName)>
               {
               };
               foreach (var child in childTableMappings)
               {
                   string cleanFormName = new string(child.FormName.Where(c => !char.IsWhiteSpace(c)).ToArray());

                   string sql = $@"SELECT [{child.DisplayColumn}] FROM [app].[{child.TableName}] WHERE [{child.ForeignKey}] = @ParentIdColumn AND [{child.DisplayColumn}] IS NOT NULL";

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = trainingsessionId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

                   if (!records.Any())
                       continue;

                   response.HasChildReferences = true;
                   if (!response.ChildTableNames.Contains(cleanFormName))
                       response.ChildTableNames.Add(cleanFormName);

                   response.DisplayColumnByTable.TryAdd(cleanFormName, child.UiDisplayName);
                   response.NamesByTable.TryAdd(cleanFormName, new List<string>());
                   response.NamesByTable[cleanFormName].AddRange(records);

                   if (!showAll && response.NamesByTable[cleanFormName].Count > 3)
                   {
                      int remaining = response.NamesByTable[cleanFormName].Count - 3;
                      response.MoreCountByTable[cleanFormName] = remaining;
                      response.MoreCountByTable[cleanFormName] = remaining;

                      var visible = response.NamesByTable[cleanFormName].Take(3).ToList();
                      visible.Add($"+{remaining} more...");
                      response.NamesByTable[cleanFormName] = visible;
                   }
               }
         return new List<TrainingSessionReferenceResponse> { response };
      }

    #endregion
    }
}
