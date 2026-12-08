using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HseLossDetail;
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
using Application.Modules.HseLossDetail.Queries;
using Entities.Models.Auth;

using DTOs.HseLossDetail.List;
using Services.Helper;
namespace Repositories
{
    public class HseLossDetailRepository(DbContext context, UserInfo userInfo) : IHseLossDetail
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<HseLossDetailModel?> GetHseLossDetailById(Int32  hselossdetail)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<HseLossDetailModel?>(HseLossDetailSQLQuery.GetById, new { Id = hselossdetail });


                return result;
        }
        public async Task<List<HseLossDetailModel>> GetAllHseLossDetail()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<HseLossDetailModel>(HseLossDetailSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetHseLossDetail(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseLossDetail.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseLossDetailSQLQuery.BaseQuery,
                HseLossDetailSQLQuery.CountQuery,
                orderBy: "HseLossDetail.Id",
                tableAlias: "HseLossDetail",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<HseLossDetailModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHseLossDetail_HseLossDetailListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HseLossDetail.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HseLossDetailSQLQuery.BaseQuery_HseLossDetailListProfile,
                HseLossDetailSQLQuery.CountQuery_HseLossDetailListProfile,
                orderBy: "HseLossDetail.Id",
                tableAlias: "HseLossDetail",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<HseLossDetailListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHseLossDetail(HseLossDetailModel hselossdetail)
        {
            hselossdetail.CREATEDBY = _userInfo.UserId;
            hselossdetail.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HseLossDetailSQLQuery.Create, hselossdetail);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HseLossDetail" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHseLossDetail(HseLossDetailModel hselossdetail)
        {
            hselossdetail.MODIFIEDBY = _userInfo.UserId;
            hselossdetail.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HseLossDetailSQLQuery.Update, hselossdetail);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hselossdetail.ID,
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

        public async Task<bool> DeleteHseLossDetail(Int32 hselossdetail)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(HseLossDetailSQLQuery.Delete, new { Id = hselossdetail });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HseLossDetailForm
        public async Task<CreationResponseModel<Int32>> CreateHseLossDetailForm(HseLossDetailModel hselossdetail)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(HseLossDetailSQLQuery.CreateHseLossDetailForm, hselossdetail);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHseLossDetailForm(HseLossDetailModel hselossdetail)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(HseLossDetailSQLQuery.UpdateHseLossDetailForm, hselossdetail);
             return new CreationResponseModel<Int32>{Id=hselossdetail.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<HseLossDetailReferenceResponse>> GetHseLossDetailReferencesAsync(Int32 hselossdetailId)
        {
            var allResponses = new List<HseLossDetailReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
