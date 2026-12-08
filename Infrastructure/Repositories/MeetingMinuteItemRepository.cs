using Dapper;
using Entities.Models.CreationResponse;
using Entities.Models.MeetingMinuteItem;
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
using Application.Modules.MeetingMinuteItem.Queries;
using Entities.Models.Auth;

using DTOs.MeetingMinuteItem.List;
using Services.Helper;
namespace Repositories
{
    public class MeetingMinuteItemRepository(DbContext context, UserInfo userInfo) : IMeetingMinuteItem
    {

        #region MEMBER VARIABLES

        private readonly DbContext _context = context;
        private readonly IUserInfo _userInfo = userInfo;

        #endregion

        #region GET

        public async Task<MeetingMinuteItemModel?> GetMeetingMinuteItemById(Int32  meetingminuteitem)
        {

            using var connection = _context.CreateConnection();
                var result = await connection.QuerySingleOrDefaultAsync<MeetingMinuteItemModel?>(MeetingMinuteItemSQLQuery.GetById, new { Id = meetingminuteitem });


                return result;
        }
        public async Task<List<MeetingMinuteItemModel>> GetAllMeetingMinuteItem()
        {

            using (var connection = _context.CreateConnection())
            {
               var result= await connection.QueryAsync<MeetingMinuteItemModel>(MeetingMinuteItemSQLQuery.Get);
               return result.ToList();
            }
        }
        public async Task<Response> GetMeetingMinuteItem(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MeetingMinuteItem.Id",
                ["OwnerEmpId_Employee"] = "Employee_alias1.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MeetingMinuteItemSQLQuery.BaseQuery,
                MeetingMinuteItemSQLQuery.CountQuery,
                orderBy: "MeetingMinuteItem.Id",
                tableAlias: "MeetingMinuteItem",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<MeetingMinuteItemModel>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

        public async Task<Response> GetMeetingMinuteItem_MeetingMinuteItemListProfile(Request request)
        {
            var fieldMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = "MeetingMinuteItem.Id",
                ["OwnerEmpId_Employee"] = "Employee_alias1.FirstName",
            };
            using var connection = _context.CreateConnection();
            string sql = GridQueryBuilder.BuildGetAllQuery(
                request,
                MeetingMinuteItemSQLQuery.BaseQuery_MeetingMinuteItemListProfile,
                MeetingMinuteItemSQLQuery.CountQuery_MeetingMinuteItemListProfile,
                orderBy: "MeetingMinuteItem.Id",
                tableAlias: "MeetingMinuteItem",
                fieldMappings: fieldMappings
            );
            using var multi = await connection.QueryMultipleAsync(sql, request);
            var result = await multi.ReadAsync<MeetingMinuteItemListProfileDTO>();
            var total = await multi.ReadSingleAsync<int>();
            var aggregates = new Dictionary<string, Dictionary<string, string>>();
            bool isGrouped = false;
            return new Response(result.ToList(), aggregates, total, isGrouped);
        }

           #endregion
        #region POST & PUT

        public async Task<CreationResponseModel<Int32>> CreateMeetingMinuteItem(MeetingMinuteItemModel meetingminuteitem)
        {
            meetingminuteitem.CREATEDBY = _userInfo.UserId;
            meetingminuteitem.CREATEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Insert the new user and get the newly created user ID
            var newUserId = await connection.QuerySingleAsync<Int32>(MeetingMinuteItemSQLQuery.Create, meetingminuteitem);

            if (newUserId > 0)
            {
                return new CreationResponseModel<Int32> { Id = (Int32) newUserId, Message = "created and actions applied successfully" };
            }
            else
            {
                return new CreationResponseModel<Int32> { Id = (Int32) 0, Message = "Failed to create MeetingMinuteItem" };
            }
        }
        public async Task<CreationResponseModel<Int32>> UpdateMeetingMinuteItem(MeetingMinuteItemModel meetingminuteitem)
        {
            meetingminuteitem.MODIFIEDBY = _userInfo.UserId;
            meetingminuteitem.MODIFIEDDATE = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            // Execute the update query and check how many rows were affected
            var result = await connection.ExecuteAsync(MeetingMinuteItemSQLQuery.Update, meetingminuteitem);

            if (result > 0)
            {
                return new CreationResponseModel<Int32>
                {
                    Id = meetingminuteitem.ID,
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

        public async Task<bool> DeleteMeetingMinuteItem(Int32 meetingminuteitem)
        {

            using var connection = _context.CreateConnection();
            int rows = await connection.ExecuteAsync(MeetingMinuteItemSQLQuery.Delete, new { Id = meetingminuteitem });
            return rows > 0;
        }

        #endregion

        #region Post & Put for MeetingMinuteItemForm
        public async Task<CreationResponseModel<Int32>> CreateMeetingMinuteItemForm(MeetingMinuteItemModel meetingminuteitem)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(MeetingMinuteItemSQLQuery.CreateMeetingMinuteItemForm, meetingminuteitem);
             return new CreationResponseModel<Int32>{Id=id};
        }

        public async Task<CreationResponseModel<Int32>> UpdateMeetingMinuteItemForm(MeetingMinuteItemModel meetingminuteitem)
        {
            using var connection = _context.CreateConnection();
            var id= await connection.ExecuteScalarAsync<Int32>(MeetingMinuteItemSQLQuery.UpdateMeetingMinuteItemForm, meetingminuteitem);
             return new CreationResponseModel<Int32>{Id=meetingminuteitem.ID};
        }

        #endregion

        #region REFERENCE METHOD(Deletion popup)
        public async Task<IEnumerable<MeetingMinuteItemReferenceResponse>> GetMeetingMinuteItemReferencesAsync(Int32 meetingminuteitemId)
        {
            var allResponses = new List<MeetingMinuteItemReferenceResponse>();

            return allResponses;
        }

        #endregion

    }
}
