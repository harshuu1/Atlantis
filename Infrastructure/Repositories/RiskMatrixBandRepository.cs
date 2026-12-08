using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.RiskMatrixBand;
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
using Application.Modules.RiskMatrixBand.Queries;
using Entities.Models.Auth;

using DTOs.RiskMatrixBand.List;
using Services.Helper;
namespace Repositories
{
    public class RiskMatrixBandRepository(DbContext context, UserInfo userInfo) : IRiskMatrixBand
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<RiskMatrixBandModel?> GetRiskMatrixBandById(Int32  riskmatrixband)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<RiskMatrixBandModel?>(RiskMatrixBandSQLQuery.GetById, new { Id = riskmatrixband });


                return result;
        }
        public async Task<List<RiskMatrixBandModel>> GetAllRiskMatrixBand()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<RiskMatrixBandModel>(RiskMatrixBandSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetRiskMatrixBand(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RiskMatrixBand.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RiskMatrixBandSQLQuery.BaseQuery,
                RiskMatrixBandSQLQuery.CountQuery,
                orderBy: "RiskMatrixBand.Id",
                tableAlias: "RiskMatrixBand",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RiskMatrixBandModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetRiskMatrixBand_RiskMatrixBandListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "RiskMatrixBand.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                RiskMatrixBandSQLQuery.BaseQuery_RiskMatrixBandListProfile,
                RiskMatrixBandSQLQuery.CountQuery_RiskMatrixBandListProfile,
                orderBy: "RiskMatrixBand.Id",
                tableAlias: "RiskMatrixBand",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<RiskMatrixBandListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateRiskMatrixBand(RiskMatrixBandModel riskmatrixband)
        {
            riskmatrixband.CREATEDBY = _userInfo.UserId;
            riskmatrixband.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(RiskMatrixBandSQLQuery.Create, riskmatrixband);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create RiskMatrixBand" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateRiskMatrixBand(RiskMatrixBandModel riskmatrixband)
        {
            riskmatrixband.MODIFIEDBY = _userInfo.UserId;
            riskmatrixband.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(RiskMatrixBandSQLQuery.Update, riskmatrixband);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = riskmatrixband.ID,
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

        public async Task<bool> DeleteRiskMatrixBand(Int32 riskmatrixband)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(RiskMatrixBandSQLQuery.Delete, new { Id = riskmatrixband });
            return rows > 0;
        }

        #endregion

        #region Post & Put for RiskMatrixBandForm
        public async Task<CreationResponseModel<Int32>> CreateRiskMatrixBandForm(RiskMatrixBandModel riskmatrixband)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RiskMatrixBandSQLQuery.CreateRiskMatrixBandForm, riskmatrixband);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateRiskMatrixBandForm(RiskMatrixBandModel riskmatrixband)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(RiskMatrixBandSQLQuery.UpdateRiskMatrixBandForm, riskmatrixband);
             return new CreationResponseModel<Int32>{Id=riskmatrixband.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
         private async Task<IEnumerable<RiskMatrixBandReferenceResponse>> GetRiskMatrixBandAllControlReferencesAsync(Int32 riskmatrixbandId)
         {
             using var connection = _context.CreateConnection();
             var response = new RiskMatrixBandReferenceResponse
             {
                RiskMatrixBandId = riskmatrixbandId,
                 ChildTableNames = new List<string>(),
                 NamesByTable = new Dictionary<string, List<string>>(),
                 MoreCountByTable = new Dictionary<string, int>(),
                 ParentFieldByTable = new Dictionary<string, List<string>>(),
                 HasChildReferences = false
             };

              var fkMappings = new List<(string ChildTable,string ChildFkColumn,string ParentTable,string ParentDisplayColumn,string UiDisplayName,string FormName)>{
               ("ChangeManagement","RiskMatrixId","RiskMatrixBand","BandName","Risk Rating","ChangeManagementForm"),
               ("CoshhAssessment","RiskBandId","RiskMatrixBand","BandName","Residual Risk Band","CoshhAssessmentForm"),
              };

              var checkBoxGroupMappings = new List<(string JunctionTable,string ParentTable,string ParentIdColumn,string ChildTable,string ParentField,string ChildFieldLabel,string ChildField,string ChildPk,string FormName)>{
              };

            foreach (var map in fkMappings)
            {
                InitResponseBuckets(response, map.FormName, map.UiDisplayName);
               var sql = $@" SELECT P.{map.ParentDisplayColumn} FROM [app].{map.ChildTable} C INNER JOIN [app].{map.ParentTable} P ON P.ID = C.{map.ChildFkColumn}  WHERE P.ID = @riskmatrixbandId";

               var values = (await connection.QueryAsync<string>(sql, new { riskmatrixbandId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });
                if (values.Any())
                   response.HasChildReferences = true;
            }

            foreach (var map in checkBoxGroupMappings)
            {
                InitResponseBuckets(response, map.FormName, map.ChildFieldLabel);
               var sql = $@"SELECT P.{map.ParentField} FROM [app].{map.JunctionTable} CC INNER JOIN [app].{map.ParentTable} P ON P.ID = CC.{map.ParentIdColumn} WHERE CC.{map.ParentIdColumn} = @riskmatrixbandId";

               var values = (await connection.QueryAsync<string>(sql, new { riskmatrixbandId })).Where(v => !string.IsNullOrWhiteSpace(v) && v.Trim() != "-").ToList();

                response.NamesByTable[map.FormName].AddRange(values.Any() ? values : new List<string> { null });

                if (values.Any())
                   response.HasChildReferences = true;
            }
            return new List<RiskMatrixBandReferenceResponse> { response };
         }
         private static void InitResponseBuckets(RiskMatrixBandReferenceResponse response,string formName,string uiLabel)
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
        public async Task<IEnumerable<RiskMatrixBandReferenceResponse>> GetRiskMatrixBandReferencesAsync(Int32 riskmatrixbandId)
        {
            var allResponses = new List<RiskMatrixBandReferenceResponse>();

            var checkboxResponses = await GetRiskMatrixBandAllControlReferencesAsync(riskmatrixbandId);
            if (checkboxResponses != null && checkboxResponses.Any())
                allResponses.AddRange(checkboxResponses);

            var radioDropdownResponses = await GetRiskMatrixBandAllControlReferencesAsync(riskmatrixbandId);
            if (radioDropdownResponses != null && radioDropdownResponses.Any())
                allResponses.AddRange(radioDropdownResponses);

            return allResponses;
        }

        #endregion

    }
}
