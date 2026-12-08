using System;
using System.Data;
using System.Reflection;
using System.Threading.Tasks;
using Dapper;
using Entities.Enums;
using Entities.Models.Auth;

namespace Services
{
    /// <summary>
    /// Enforces Multi-Plant Row-Level Security (WHERE PlantId = @UserPlantId) across
    /// generated repositories and grid queries.
    /// </summary>
    public static class RowLevelSecurityHelper
    {
        public static async Task<int?> GetRestrictedPlantIdAsync(IDbConnection connection, IUserInfo? userInfo)
        {
            if (userInfo == null || !userInfo.UserId.HasValue || userInfo.UserId.Value <= 0)
                return null;

            if (userInfo.IsAdministrator)
                return null;

            if (userInfo.PlantId.HasValue && userInfo.PlantId.Value > 0)
                return userInfo.PlantId.Value;

            try
            {
                string adminSchema = DatabaseSchema.admin.ToString();
                var row = await connection.QueryFirstOrDefaultAsync<(int? PlantId, bool IsAdministrator)>($@"
                    IF COL_LENGTH('[{adminSchema}].[AppUser]', 'PlantId') IS NOT NULL
                    BEGIN
                        SELECT U.[PlantId], ISNULL(R.[IsAdministrator], 0) AS IsAdministrator
                        FROM [{adminSchema}].[AppUser] U
                        LEFT JOIN [{adminSchema}].[Role] R ON U.[RoleId] = R.[ID]
                        WHERE U.[ID] = @UserId;
                    END",
                    new { UserId = userInfo.UserId.Value });

                if (row.IsAdministrator)
                    return null;

                return row.PlantId.HasValue && row.PlantId.Value > 0 ? row.PlantId.Value : null;
            }
            catch
            {
                return null;
            }
        }

        public static string AppendPlantWhere(string sql, string tableAlias, int? plantId, string columnName = "PlantId")
        {
            if (!plantId.HasValue || plantId.Value <= 0 || string.IsNullOrWhiteSpace(sql))
                return sql;

            string predicate = string.IsNullOrWhiteSpace(tableAlias)
                ? $"[{columnName}] = @UserPlantId"
                : $"[{tableAlias}].[{columnName}] = @UserPlantId";

            int clauseIdx = FindOuterClauseIndex(sql);
            string head = clauseIdx >= 0 ? sql.Substring(0, clauseIdx).TrimEnd() : sql.TrimEnd();
            string tail = clauseIdx >= 0 ? " " + sql.Substring(clauseIdx) : string.Empty;

            bool hasTrailingSemi = head.EndsWith(";", StringComparison.Ordinal);
            if (hasTrailingSemi)
                head = head.Substring(0, head.Length - 1).TrimEnd();

            bool hasWhere = HasOuterWhereClause(head);

            string connector = hasWhere ? " AND " : " WHERE ";
            string result = head + connector + predicate + tail;
            if (hasTrailingSemi && clauseIdx < 0)
                result += ";";
            return result;
        }

        private static int FindOuterClauseIndex(string sql)
        {
            int depth = 0;
            bool inSingleQuote = false;
            int earliest = -1;

            for (int i = 0; i < sql.Length; i++)
            {
                char ch = sql[i];
                if (inSingleQuote)
                {
                    if (ch == '\'' && i + 1 < sql.Length && sql[i + 1] == '\'') { i++; continue; }
                    if (ch == '\'') inSingleQuote = false;
                    continue;
                }
                if (ch == '\'') { inSingleQuote = true; continue; }
                if (ch == '(') { depth++; continue; }
                if (ch == ')') { if (depth > 0) depth--; continue; }

                if (depth == 0 && (i == 0 || char.IsWhiteSpace(sql[i - 1]) || sql[i - 1] == ')'))
                {
                    if (MatchesKeywordPhrase(sql, i, "GROUP", "BY")
                        || MatchesKeywordOnly(sql, i, "HAVING")
                        || MatchesKeywordPhrase(sql, i, "ORDER", "BY"))
                    {
                        earliest = i;
                        break;
                    }
                }
            }
            return earliest;
        }

        private static bool HasOuterWhereClause(string sql)
        {
            int depth = 0;
            bool inSingleQuote = false;
            for (int i = 0; i < sql.Length; i++)
            {
                char ch = sql[i];
                if (inSingleQuote)
                {
                    if (ch == '\'' && i + 1 < sql.Length && sql[i + 1] == '\'') { i++; continue; }
                    if (ch == '\'') inSingleQuote = false;
                    continue;
                }
                if (ch == '\'') { inSingleQuote = true; continue; }
                if (ch == '(') { depth++; continue; }
                if (ch == ')') { if (depth > 0) depth--; continue; }

                if (depth == 0 && (i == 0 || char.IsWhiteSpace(sql[i - 1]) || sql[i - 1] == ')'))
                {
                    if (MatchesKeywordOnly(sql, i, "WHERE"))
                        return true;
                }
            }
            return false;
        }

        private static bool MatchesKeywordOnly(string sql, int idx, string kw)
        {
            if (idx + kw.Length > sql.Length) return false;
            if (string.Compare(sql, idx, kw, 0, kw.Length, StringComparison.OrdinalIgnoreCase) != 0) return false;
            int end = idx + kw.Length;
            return end == sql.Length || char.IsWhiteSpace(sql[end]);
        }

        private static bool MatchesKeywordPhrase(string sql, int idx, string kw1, string kw2)
        {
            if (idx + kw1.Length >= sql.Length) return false;
            if (string.Compare(sql, idx, kw1, 0, kw1.Length, StringComparison.OrdinalIgnoreCase) != 0) return false;
            int p = idx + kw1.Length;
            if (p >= sql.Length || !char.IsWhiteSpace(sql[p])) return false;
            while (p < sql.Length && char.IsWhiteSpace(sql[p])) p++;
            return MatchesKeywordOnly(sql, p, kw2);
        }

        public static DynamicParameters BuildQueryParams(object? baseParams, int? plantId)
        {
            var dp = new DynamicParameters(baseParams);
            dp.Add("UserPlantId", plantId);
            return dp;
        }

        public static void StampPlantId<T>(T model, int? plantId, string columnName = "PlantId")
        {
            if (model == null || !plantId.HasValue || plantId.Value <= 0)
                return;

            var prop = typeof(T).GetProperty(
                columnName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (prop == null || !prop.CanWrite)
                return;

            var targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
            if (targetType == typeof(int))
                prop.SetValue(model, plantId.Value);
            else if (targetType == typeof(long))
                prop.SetValue(model, (long)plantId.Value);
        }
    }
}
