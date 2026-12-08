using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.EquipmentRegistry;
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
using Application.Modules.EquipmentRegistry.Queries;
using Entities.Models.Auth;

using DTOs.EquipmentRegistry.List;
using Services.Helper;
namespace Repositories
{
    public class EquipmentRegistryRepository(DbContext context, UserInfo userInfo) : IEquipmentRegistry
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<EquipmentRegistryModel?> GetEquipmentRegistryById(Int32  equipmentregistry)
        {

            using var connection = _context.CreateConnection();
                int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
                string sqlById = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EquipmentRegistrySQLQuery.GetById, "EquipmentRegistry", userPlantId) : EquipmentRegistrySQLQuery.GetById;
                var result = await connection.QuerySingleOrDefaultAsync<EquipmentRegistryModel?>(sqlById, new { Id = equipmentregistry, UserPlantId = userPlantId });


                return result;
        }
        public async Task<List<EquipmentRegistryModel>> GetAllEquipmentRegistry()
        {

            using (var connection = _context.CreateConnection())
            {
               int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
               string getAllSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EquipmentRegistrySQLQuery.Get, "EquipmentRegistry", userPlantId) : EquipmentRegistrySQLQuery.Get;
               var result= await connection.QueryAsync<EquipmentRegistryModel>(getAllSql, new { UserPlantId = userPlantId });
               return result.ToList();
            }
        }
        public async Task<Response> GetEquipmentRegistry(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EquipmentRegistry.Id",
                ["CategoryId_EquipmentCategory"] = "EquipmentCategory_alias1.CategoryName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EquipmentRegistry].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EquipmentRegistrySQLQuery.BaseQuery,
                EquipmentRegistrySQLQuery.CountQuery,
                orderBy: "EquipmentRegistry.Id",
                tableAlias: "EquipmentRegistry",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EquipmentRegistryModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetEquipmentRegistry_EquipmentRegistryListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "EquipmentRegistry.Id",
                ["CategoryId_EquipmentCategory"] = "EquipmentCategory_alias1.CategoryName",
                ["PlantId_BusinessUnit"] = "BusinessUnit_alias2.BuName",
                ["SiteId_OperationalSite"] = "OperationalSite_alias3.SiteName",
            };
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string? rlsWhere = userPlantId.HasValue ? "[EquipmentRegistry].[PlantId] = @UserPlantId" : null;
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                EquipmentRegistrySQLQuery.BaseQuery_EquipmentRegistryListProfile,
                EquipmentRegistrySQLQuery.CountQuery_EquipmentRegistryListProfile,
                orderBy: "EquipmentRegistry.Id",
                tableAlias: "EquipmentRegistry",
                fieldMappings: fieldMappings,
                securityWhere: rlsWhere
            );
            using var multi = await connection.QueryMultipleAsync(sql, RowLevelSecurityHelper.BuildQueryParams(request, userPlantId));
            var result = await multi.ReadAsync<EquipmentRegistryListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateEquipmentRegistry(EquipmentRegistryModel equipmentregistry)
        {
            equipmentregistry.CREATEDBY = _userInfo.UserId;
            equipmentregistry.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(equipmentregistry, userPlantId);
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(EquipmentRegistrySQLQuery.Create, equipmentregistry);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create EquipmentRegistry" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateEquipmentRegistry(EquipmentRegistryModel equipmentregistry)
        {
            equipmentregistry.MODIFIEDBY = _userInfo.UserId;
            equipmentregistry.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EquipmentRegistrySQLQuery.GetById, "EquipmentRegistry", userPlantId), new { Id = equipmentregistry.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(equipmentregistry, userPlantId);
            }
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(EquipmentRegistrySQLQuery.Update, equipmentregistry);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = equipmentregistry.ID,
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

        public async Task<bool> DeleteEquipmentRegistry(Int32 equipmentregistry)
        {

            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            string delSql = userPlantId.HasValue ? RowLevelSecurityHelper.AppendPlantWhere(EquipmentRegistrySQLQuery.Delete, "", userPlantId) : EquipmentRegistrySQLQuery.Delete;
            int rows = await connection.ExecuteAsync(delSql, new { Id = equipmentregistry, UserPlantId = userPlantId });
            return rows > 0;
        }

        #endregion

        #region Post & Put for EquipmentRegistryForm
        public async Task<CreationResponseModel<Int32>> CreateEquipmentRegistryForm(EquipmentRegistryModel equipmentregistry)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            RowLevelSecurityHelper.StampPlantId(equipmentregistry, userPlantId);
            var id= await connection.ExecuteScalarAsync<Int32>(EquipmentRegistrySQLQuery.CreateEquipmentRegistryForm, equipmentregistry);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateEquipmentRegistryForm(EquipmentRegistryModel equipmentregistry)
        {
            using var connection = _context.CreateConnection();
            int? userPlantId = await RowLevelSecurityHelper.GetRestrictedPlantIdAsync(connection, _userInfo);
            if (userPlantId.HasValue)
            {
                var owned = await connection.QuerySingleOrDefaultAsync<int>(RowLevelSecurityHelper.AppendPlantWhere(EquipmentRegistrySQLQuery.GetById, "EquipmentRegistry", userPlantId), new { Id = equipmentregistry.ID, UserPlantId = userPlantId });
                if (owned == 0) throw new UnauthorizedAccessException("Access denied: record belongs to another plant.");
                RowLevelSecurityHelper.StampPlantId(equipmentregistry, userPlantId);
            }
            var id= await connection.ExecuteScalarAsync<Int32>(EquipmentRegistrySQLQuery.UpdateEquipmentRegistryForm, equipmentregistry);
             return new CreationResponseModel<Int32>{Id=equipmentregistry.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        private async Task<IEnumerable<EquipmentRegistryReferenceResponse>> GetEquipmentRegistryDocumentReferencesAsync(Int32 equipmentregistryId)
        {
            using var connection = _context.CreateConnection();

            var response = new EquipmentRegistryReferenceResponse()
            {
                EquipmentRegistryId = equipmentregistryId,
                ChildTableNames = new List<string>(),
                NamesByTable = new Dictionary<string, List<string>>(),
                MoreCountByTable = new Dictionary<string, int>(),
                DocumentName = new List<string>()
            };

            var childTableMappings = new List<(string TableName, string ForeignKey, string FormName)>
            {
                ("EquipmentRegistryFormDocument", "EquipmentRegistryFormId", "EquipmentRegistryFormDocument")
            };
            foreach (var map in childTableMappings)
            {
                var sql = $@"
                SELECT D.Name
                FROM [app].{map.TableName} CT
                INNER JOIN [admin].Documents D ON D.Id = CT.DocumentID
                WHERE CT.{map.ForeignKey} = @equipmentregistryId";
            var refs = (await connection.QueryAsync<string>(sql, new { equipmentregistryId })).ToList();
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

            return new List<EquipmentRegistryReferenceResponse> { response };
        }
        public async Task<IEnumerable<EquipmentRegistryReferenceResponse>> GetEquipmentRegistryReferencesAsync(Int32 equipmentregistryId)
        {
            var allResponses = new List<EquipmentRegistryReferenceResponse>();

            var documentResponses = await GetEquipmentRegistryDocumentReferencesAsync(equipmentregistryId);
            if (documentResponses != null && documentResponses.Any())
            allResponses.AddRange(documentResponses);

            return allResponses;
        }

        #endregion

    }
}
