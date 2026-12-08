using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.CompanyEntity;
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
using Application.Modules.CompanyEntity.Queries;
using Entities.Models.Auth;

using DTOs.CompanyEntity.List;
using Services.Helper;
namespace Repositories
{
    public class CompanyEntityRepository(DbContext context, UserInfo userInfo) : ICompanyEntity
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<CompanyEntityModel?> GetCompanyEntityById(Int32  companyentity)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<CompanyEntityModel?>(CompanyEntitySQLQuery.GetById, new { Id = companyentity });


                return result;
        }
        public async Task<List<CompanyEntityModel>> GetAllCompanyEntity()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<CompanyEntityModel>(CompanyEntitySQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetCompanyEntity(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CompanyEntity.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CompanyEntitySQLQuery.BaseQuery,
                CompanyEntitySQLQuery.CountQuery,
                orderBy: "CompanyEntity.Id",
                tableAlias: "CompanyEntity",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CompanyEntityModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetCompanyEntity_CompanyEntityListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "CompanyEntity.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                CompanyEntitySQLQuery.BaseQuery_CompanyEntityListProfile,
                CompanyEntitySQLQuery.CountQuery_CompanyEntityListProfile,
                orderBy: "CompanyEntity.Id",
                tableAlias: "CompanyEntity",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<CompanyEntityListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateCompanyEntity(CompanyEntityModel companyentity)
        {
            companyentity.CREATEDBY = _userInfo.UserId;
            companyentity.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(CompanyEntitySQLQuery.Create, companyentity);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create CompanyEntity" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateCompanyEntity(CompanyEntityModel companyentity)
        {
            companyentity.MODIFIEDBY = _userInfo.UserId;
            companyentity.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(CompanyEntitySQLQuery.Update, companyentity);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = companyentity.ID,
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

        public async Task<bool> DeleteCompanyEntity(Int32 companyentity)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(CompanyEntitySQLQuery.Delete, new { Id = companyentity });
            return rows > 0;
        }

        #endregion

        #region Post & Put for CompanyEntityForm
        public async Task<CreationResponseModel<Int32>> CreateCompanyEntityForm(CompanyEntityModel companyentity)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CompanyEntitySQLQuery.CreateCompanyEntityForm, companyentity);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateCompanyEntityForm(CompanyEntityModel companyentity)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(CompanyEntitySQLQuery.UpdateCompanyEntityForm, companyentity);
             return new CreationResponseModel<Int32>{Id=companyentity.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<CompanyEntityReferenceResponse>> GetCompanyEntityAllControlReferencesAsync(Int32 companyentityId)
         {
             using var connection = _context.CreateConnection();
             var response = new CompanyEntityReferenceResponse
             {
                CompanyEntityId = companyentityId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("BusinessUnit","CompanyId","CompanyEntity","CompanyName","Company","BusinessUnitForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @companyentityId";

               var values = (await connection.QueryAsync<string>(sql, new { companyentityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @companyentityId";

               var values = (await connection.QueryAsync<string>(sql, new { companyentityId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<CompanyEntityReferenceResponse> { response };
         }
         private static void InitResponseBuckets(CompanyEntityReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<CompanyEntityReferenceResponse>> GetCompanyEntityReferencesAsync(Int32 companyentityId)
        {
            var allResponses = new List<CompanyEntityReferenceResponse>();

            var checkboxResponses = await GetCompanyEntityAllControlReferencesAsync(companyentityId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetCompanyEntityAllControlReferencesAsync(companyentityId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
