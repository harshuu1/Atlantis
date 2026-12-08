using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.ContractorFirm;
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
using Application.Modules.ContractorFirm.Queries;
using Entities.Models.Auth;

using DTOs.ContractorFirm.List;
using Services.Helper;
namespace Repositories
{
    public class ContractorFirmRepository(DbContext context, UserInfo userInfo) : IContractorFirm
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<ContractorFirmModel?> GetContractorFirmById(Int32  contractorfirm)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<ContractorFirmModel?>(ContractorFirmSQLQuery.GetById, new { Id = contractorfirm });


                return result;
        }
        public async Task<List<ContractorFirmModel>> GetAllContractorFirm()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<ContractorFirmModel>(ContractorFirmSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetContractorFirm(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ContractorFirm.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ContractorFirmSQLQuery.BaseQuery,
                ContractorFirmSQLQuery.CountQuery,
                orderBy: "ContractorFirm.Id",
                tableAlias: "ContractorFirm",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ContractorFirmModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetContractorFirm_ContractorFirmListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "ContractorFirm.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                ContractorFirmSQLQuery.BaseQuery_ContractorFirmListProfile,
                ContractorFirmSQLQuery.CountQuery_ContractorFirmListProfile,
                orderBy: "ContractorFirm.Id",
                tableAlias: "ContractorFirm",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<ContractorFirmListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateContractorFirm(ContractorFirmModel contractorfirm)
        {
            contractorfirm.CREATEDBY = _userInfo.UserId;
            contractorfirm.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(ContractorFirmSQLQuery.Create, contractorfirm);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create ContractorFirm" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateContractorFirm(ContractorFirmModel contractorfirm)
        {
            contractorfirm.MODIFIEDBY = _userInfo.UserId;
            contractorfirm.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(ContractorFirmSQLQuery.Update, contractorfirm);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = contractorfirm.ID,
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

        public async Task<bool> DeleteContractorFirm(Int32 contractorfirm)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(ContractorFirmSQLQuery.Delete, new { Id = contractorfirm });
            return rows > 0;
        }

        #endregion

        #region Post & Put for ContractorFirmForm
        public async Task<CreationResponseModel<Int32>> CreateContractorFirmForm(ContractorFirmModel contractorfirm)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ContractorFirmSQLQuery.CreateContractorFirmForm, contractorfirm);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateContractorFirmForm(ContractorFirmModel contractorfirm)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(ContractorFirmSQLQuery.UpdateContractorFirmForm, contractorfirm);
             return new CreationResponseModel<Int32>{Id=contractorfirm.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<ContractorFirmReferenceResponse>> GetContractorFirmAllControlReferencesAsync(Int32 contractorfirmId)
         {
             using var connection = _context.CreateConnection();
             var response = new ContractorFirmReferenceResponse
             {
                ContractorFirmId = contractorfirmId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("PermitToWork","ContractorId","ContractorFirm","ContractorName","Performing Contractor","PermitToWorkForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @contractorfirmId";

               var values = (await connection.QueryAsync<string>(sql, new { contractorfirmId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @contractorfirmId";

               var values = (await connection.QueryAsync<string>(sql, new { contractorfirmId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<ContractorFirmReferenceResponse> { response };
         }
         private static void InitResponseBuckets(ContractorFirmReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<ContractorFirmReferenceResponse>> GetContractorFirmReferencesAsync(Int32 contractorfirmId)
        {
            var allResponses = new List<ContractorFirmReferenceResponse>();

            var checkboxResponses = await GetContractorFirmAllControlReferencesAsync(contractorfirmId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetContractorFirmAllControlReferencesAsync(contractorfirmId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
