using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UML2
{
    class SqlQuery
    {
        public String Table { get; set; }
        public List<String> Column { get; set; } = new();
        public List<String> WhereConditions { get; set; } = new();
        public String OrderBy { get; set; }
        public override string ToString()
        {
            //эти 6 рядков любезно предложил капилотик
            var sb = new StringBuilder();
            sb.AppendLine($"Table: {Table}");
            sb.AppendLine($"Columns: {(Column.Count > 0 ? string.Join(", ", Column) : "none")}");
            sb.AppendLine($"WhereConditions: {(WhereConditions.Count > 0 ? string.Join(" AND ", WhereConditions) : "none")}");
            sb.AppendLine($"OrderBy: {(string.IsNullOrEmpty(OrderBy) ? "none" : OrderBy)}");
            return sb.ToString();
        }
    }


    class SqlQueryBuilder
    {
        public SqlQuery GetQuery()
        {
            return query;
        }

        private readonly SqlQuery query = new();

        public void SetTable(string table)
        {
            query.Table = table;
        }

        public void AddColumn(string column)
        {
            query.Column.Add(column);
        }

        public void AddWhereCondition(string condition)
        {
            query.WhereConditions.Add(condition);
        }

        public void SetOrderBy(string orderBy)
        {
            query.OrderBy = orderBy;
        }

        public string Build()
        {
            var sb = new StringBuilder();
            sb.Append("SELECT");
            if (query.Column.Count > 0)
                sb.Append(string.Join(", ", query.Column));
            else
                sb.Append("*");

            sb.Append(" FROM ").Append(query.Table);

            if (query.WhereConditions.Count > 0)
                sb.Append(" WHERE").Append(string.Join("AND", query.WhereConditions));

            if (!string.IsNullOrEmpty(query.OrderBy))
                sb.Append("ORDER BY").Append(query.OrderBy);

            return sb.ToString();
        }
    }
}

