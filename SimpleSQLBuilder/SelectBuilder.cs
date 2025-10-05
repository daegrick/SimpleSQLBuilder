using Dapper;
using System.Text;

namespace SimpleSQLBuilder
{
    public class SelectBuilder
    {
        private readonly StringBuilder select = new();
        private readonly StringBuilder from = new();
        private readonly StringBuilder where = new();
        private readonly StringBuilder orderBy = new();
        private readonly StringBuilder groupBy = new();
        private readonly StringBuilder having = new();
        private readonly DynamicParameters parameters = new();

        public SelectBuilder Select(string field, string? tableAlias = null, string? fieldAlias = null)
        {
            if (select.Length > 0)
                select.Append(", ");
            if (!string.IsNullOrEmpty(tableAlias))
                select.Append($"{tableAlias}.");
            select.Append(field);
            if (!string.IsNullOrEmpty(fieldAlias))
                select.Append($" AS {fieldAlias}");
            return this;
        }

        public SelectBuilder From(string table, string? alias = null)
        {
            from.Append(table);
            if (!string.IsNullOrEmpty(alias))
                from.Append($" AS {alias}");
            return this;
        }

        public SelectBuilder Where(string field, ConditionOperator condition, object value, string? tableAlias = null, OrAndMember orAndMember = OrAndMember.And)
        {
            if (where.Length > 0)
                where.Append(orAndMember == OrAndMember.And ? " AND " : " OR ");
            where.Append($"{GetFieldWithAlias(field, tableAlias)} {GetSqlOperator(condition)} @{field}");
            parameters.Add($"@{field}", value);
            return this;
        }

        public SelectBuilder OrderBy(string field, bool ascending = true, string? tableAlias = null)
        {
            if (orderBy.Length > 0)
                orderBy.Append(", ");
            orderBy.Append($"{GetFieldWithAlias(field, tableAlias)} {(ascending ? "ASC" : "DESC")}");
            return this;
        }

        public SelectBuilder GroupBy(string field, string? tableAlias = null)
        {
            if (groupBy.Length > 0)
                groupBy.Append(", ");
            groupBy.Append(GetFieldWithAlias(field, tableAlias));
            return this;
        }

        public SelectBuilder Having(string field, ConditionOperator condition, object value, string? tableAlias = null, OrAndMember orAndMember = OrAndMember.And)
        {
            if (having.Length > 0)
                having.Append(orAndMember == OrAndMember.And ? " AND " : " OR ");
            having.Append($"{GetFieldWithAlias(field, tableAlias)} {GetSqlOperator(condition)} @{field}_having");
            parameters.Add($"@{field}_having", value);
            return this;
        }

        public string BuildQuery()
        {
            var query = new StringBuilder();
            query.Append("SELECT ");
            query.Append(select.Length > 0 ? select.ToString() : "*");
            query.Append(" FROM ");
            query.Append(from);
            if (where.Length > 0)
            {
                query.Append(" WHERE ");
                query.Append(where);
            }
            if (groupBy.Length > 0)
            {
                query.Append(" GROUP BY ");
                query.Append(groupBy);
            }
            if (having.Length > 0)
            {
                query.Append(" HAVING ");
                query.Append(having);
            }
            if (orderBy.Length > 0)
            {
                query.Append(" ORDER BY ");
                query.Append(orderBy);
            }
            return query.ToString();
        }

        private static string GetSqlOperator(ConditionOperator condition)
        {
            return condition switch
            {
                ConditionOperator.Equal => "=",
                ConditionOperator.NotEqual => "<>",
                ConditionOperator.GreaterThan => ">",
                ConditionOperator.LessThan => "<",
                ConditionOperator.GreaterThanOrEqual => ">=",
                ConditionOperator.LessThanOrEqual => "<=",
                ConditionOperator.Like => "LIKE",
                ConditionOperator.In => "IN",
                ConditionOperator.NotIn => "NOT IN",
                ConditionOperator.IsNull => "IS NULL",
                ConditionOperator.IsNotNull => "IS NOT NULL",
                ConditionOperator.Between => "BETWEEN",
                _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, null)
            };
        }

        private string GetFieldWithAlias(string field, string? tableAlias) => !string.IsNullOrEmpty(tableAlias) ? $"{tableAlias}.{field}" : field;
    }
}
