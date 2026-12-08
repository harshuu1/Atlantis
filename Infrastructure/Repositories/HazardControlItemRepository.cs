using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.HazardControlItem;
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
using Application.Modules.HazardControlItem.Queries;
using Entities.Models.Auth;

using DTOs.HazardControlItem.List;
using Services.Helper;
namespace Repositories
{
    public class HazardControlItemRepository(DbContext context, UserInfo userInfo) : IHazardControlItem
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<HazardControlItemModel?> GetHazardControlItemById(Int32  hazardcontrolitem)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<HazardControlItemModel?>(HazardControlItemSQLQuery.GetById, new { Id = hazardcontrolitem });


                return result;
        }
        public async Task<List<HazardControlItemModel>> GetAllHazardControlItem()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<HazardControlItemModel>(HazardControlItemSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetHazardControlItem(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HazardControlItem.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HazardControlItemSQLQuery.BaseQuery,
                HazardControlItemSQLQuery.CountQuery,
                orderBy: "HazardControlItem.Id",
                tableAlias: "HazardControlItem",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<HazardControlItemModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetHazardControlItem_HazardControlItemListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "HazardControlItem.Id",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                HazardControlItemSQLQuery.BaseQuery_HazardControlItemListProfile,
                HazardControlItemSQLQuery.CountQuery_HazardControlItemListProfile,
                orderBy: "HazardControlItem.Id",
                tableAlias: "HazardControlItem",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<HazardControlItemListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateHazardControlItem(HazardControlItemModel hazardcontrolitem)
        {
            hazardcontrolitem.CREATEDBY = _userInfo.UserId;
            hazardcontrolitem.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(HazardControlItemSQLQuery.Create, hazardcontrolitem);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create HazardControlItem" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateHazardControlItem(HazardControlItemModel hazardcontrolitem)
        {
            hazardcontrolitem.MODIFIEDBY = _userInfo.UserId;
            hazardcontrolitem.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(HazardControlItemSQLQuery.Update, hazardcontrolitem);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = hazardcontrolitem.ID,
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

        public async Task<bool> DeleteHazardControlItem(Int32 hazardcontrolitem)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(HazardControlItemSQLQuery.Delete, new { Id = hazardcontrolitem });
            return rows > 0;
        }

        #endregion

        #region Post & Put for HazardControlItemForm
        public async Task<CreationResponseModel<Int32>> CreateHazardControlItemForm(HazardControlItemModel hazardcontrolitem)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(HazardControlItemSQLQuery.CreateHazardControlItemForm, hazardcontrolitem);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateHazardControlItemForm(HazardControlItemModel hazardcontrolitem)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(HazardControlItemSQLQuery.UpdateHazardControlItemForm, hazardcontrolitem);
             return new CreationResponseModel<Int32>{Id=hazardcontrolitem.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<HazardControlItemReferenceResponse>> GetHazardControlItemReferencesAsync(Int32 hazardcontrolitemId)
        {
            var allResponses = new List<HazardControlItemReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
