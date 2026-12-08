using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.SafetyMeeting;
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
using Application.Modules.SafetyMeeting.Queries;
using Entities.Models.Auth;

using DTOs.SafetyMeeting.List;
using Services.Helper;
namespace Repositories
{
    public class SafetyMeetingRepository(DbContext context, UserInfo userInfo) : ISafetyMeeting
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<SafetyMeetingModel?> GetSafetyMeetingById(Int32  safetymeeting)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafetyMeetingSQLQuery.GetById, "SafetyMeeting", userPlantId) : SafetyMeetingSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<SafetyMeetingModel?>(sqlById, new { Id = safetymeeting, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<SafetyMeetingModel>> GetAllSafetyMeeting()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafetyMeetingSQLQuery.Get, "SafetyMeeting", userPlantId) : SafetyMeetingSQLQuery.Get;
               var result= await connection.QueryAsync<SafetyMeetingModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetSafetyMeeting(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SafetyMeeting.Id",
                ["MeetingCategoryId_MeetingCategory"] = "MeetingCategory_alias1.MeetingTypeName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["VenueLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["ChairEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[SafetyMeeting].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SafetyMeetingSQLQuery.BaseQuery,
                SafetyMeetingSQLQuery.CountQuery,
                orderBy: "SafetyMeeting.Id",
                tableAlias: "SafetyMeeting",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<SafetyMeetingModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetSafetyMeeting_SafetyMeetingListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "SafetyMeeting.Id",
                ["MeetingCategoryId_MeetingCategory"] = "MeetingCategory_alias1.MeetingTypeName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["VenueLocationId_WorkLocation"] = "WorkLocation_alias3.LocationName",
                ["ChairEmpId_Employee"] = "Employee_alias4.FirstName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[SafetyMeeting].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                SafetyMeetingSQLQuery.BaseQuery_SafetyMeetingListProfile,
                SafetyMeetingSQLQuery.CountQuery_SafetyMeetingListProfile,
                orderBy: "SafetyMeeting.Id",
                tableAlias: "SafetyMeeting",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<SafetyMeetingListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateSafetyMeeting(SafetyMeetingModel safetymeeting)
        {
            safetymeeting.CREATEDBY = _userInfo.UserId;
            safetymeeting.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(safetymeeting, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(SafetyMeetingSQLQuery.Create, safetymeeting);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create SafetyMeeting" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateSafetyMeeting(SafetyMeetingModel safetymeeting)
        {
            safetymeeting.MODIFIEDBY = _userInfo.UserId;
            safetymeeting.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(SafetyMeetingSQLQuery.GetById, "SafetyMeeting", userPlantId), new { Id = safetymeeting.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(safetymeeting, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(SafetyMeetingSQLQuery.Update, safetymeeting);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = safetymeeting.ID,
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

        public async Task<bool> DeleteSafetyMeeting(Int32 safetymeeting)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(SafetyMeetingSQLQuery.Delete, "", userPlantId) : SafetyMeetingSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = safetymeeting, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for SafetyMeetingForm
        public async Task<CreationResponseModel<Int32>> CreateSafetyMeetingForm(SafetyMeetingModel safetymeeting)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(safetymeeting, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(SafetyMeetingSQLQuery.CreateSafetyMeetingForm, safetymeeting);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateSafetyMeetingForm(SafetyMeetingModel safetymeeting)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(SafetyMeetingSQLQuery.GetById, "SafetyMeeting", userPlantId), new { Id = safetymeeting.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(safetymeeting, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(SafetyMeetingSQLQuery.UpdateSafetyMeetingForm, safetymeeting);
             return new CreationResponseModel<Int32>{Id=safetymeeting.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<SafetyMeetingReferenceResponse>> GetSafetyMeetingDocumentReferencesAsync(Int32 safetymeetingId)
        {
            using var connection = _context.CreateConnection();

            var response = new SafetyMeetingReferenceResponse()
            {
                SafetyMeetingId = safetymeetingId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("SafetyMeetingFormDocument", "SafetyMeetingFormId", "SafetyMeetingFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @safetymeetingId";
            var refs = (await connection.QueryAsync<string>(sql, new { safetymeetingId })).ToList();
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

            return new List<SafetyMeetingReferenceResponse> { response };
        }
        public async Task<IEnumerable<SafetyMeetingReferenceResponse>> GetSafetyMeetingReferencesAsync(Int32 safetymeetingId)
        {
            var allResponses = new List<SafetyMeetingReferenceResponse>();

            var documentResponses = await GetSafetyMeetingDocumentReferencesAsync(safetymeetingId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            var ParentchildReference = await  GetSafetyMeetingParentChildReferencesAsync(safetymeetingId);
            if (ParentchildReference != null && ParentchildReference.Any())
            allResponses.AddRange(ParentchildReference);

            return allResponses;
        }

          private async Task<IEnumerable<SafetyMeetingReferenceResponse>> GetSafetyMeetingParentChildReferencesAsync(Int32 safetymeetingId,bool showAll = false) 
          {
               using var connection = _context.CreateConnection();

              var response = new SafetyMeetingReferenceResponse()
              {
                  ParentIdColumn = safetymeetingId,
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

                   var records = (await connection.QueryAsync<string>(sql,new { ParentIdColumn = safetymeetingId })).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();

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
         return new List<SafetyMeetingReferenceResponse> { response };
      }

    #endregion
    }
}
