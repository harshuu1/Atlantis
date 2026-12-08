using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.CrewShift;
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
using Application.Modules.CrewShift.Queries;
using Entities.Models.Auth;

using DTOs.CrewShift.List;
using Services.Helper;
namespace Repositories
{
    public class CrewShiftRepository(DbContext context, UserInfo userInfo) : ICrewShift
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CrewShiftModel?> GetCrewShiftById(Int32  crewshift)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CrewShiftSQLQuery.GetById, "CrewShift", userPlantId) : CrewShiftSQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<CrewShiftModel?>(sqlById, new { Id = crewshift, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<CrewShiftModel>> GetAllCrewShift()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CrewShiftSQLQuery.Get, "CrewShift", userPlantId) : CrewShiftSQLQuery.Get;
               var result= await connection.QueryAsync<CrewShiftModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetCrewShift(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CrewShift.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[CrewShift].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CrewShiftSQLQuery.BaseQuery,
                CrewShiftSQLQuery.CountQuery,
                orderBy: "CrewShift.Id",
                tableAlias: "CrewShift",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CrewShiftModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCrewShift_CrewShiftListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CrewShift.Id",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias1.BuName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[CrewShift].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CrewShiftSQLQuery.BaseQuery_CrewShiftListProfile,
                CrewShiftSQLQuery.CountQuery_CrewShiftListProfile,
                orderBy: "CrewShift.Id",
                tableAlias: "CrewShift",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<CrewShiftListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCrewShift(CrewShiftModel crewshift)
        {
            crewshift.CREATEDBY = _userInfo.UserId;
            crewshift.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(crewshift, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CrewShiftSQLQuery.Create, crewshift);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create CrewShift" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCrewShift(CrewShiftModel crewshift)
        {
            crewshift.MODIFIEDBY = _userInfo.UserId;
            crewshift.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CrewShiftSQLQuery.GetById, "CrewShift", userPlantId), new { Id = crewshift.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(crewshift, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CrewShiftSQLQuery.Update, crewshift);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = crewshift.ID,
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

        public async Task<bool> DeleteCrewShift(Int32 crewshift)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(CrewShiftSQLQuery.Delete, "", userPlantId) : CrewShiftSQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = crewshift, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CrewShiftForm
        public async Task<CreationResponseModel<Int32>> CreateCrewShiftForm(CrewShiftModel crewshift)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(crewshift, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(CrewShiftSQLQuery.CreateCrewShiftForm, crewshift);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCrewShiftForm(CrewShiftModel crewshift)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(CrewShiftSQLQuery.GetById, "CrewShift", userPlantId), new { Id = crewshift.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(crewshift, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(CrewShiftSQLQuery.UpdateCrewShiftForm, crewshift);
             return new CreationResponseModel<Int32>{Id=crewshift.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<CrewShiftReferenceResponse>> GetCrewShiftReferencesAsync(Int32 crewshiftId)
        {
            var allResponses = new List<CrewShiftReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
