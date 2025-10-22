using System.Diagnostics.Tracing;
using System.Runtime.InteropServices.Marshalling;
using System.Text.RegularExpressions;
using System.Collections;
using System.Text;
using System.Reflection.PortableExecutable;
using System;
using UML2;
namespace At_day__at_night
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Yellow;
            SqlQueryBuilder builder = new SqlQueryBuilder();
            SqlQueryBuilder query2 = builder; //поменял тип на SqlQueryBuilder
            builder.SetTable("Employees");
            builder.AddColumn("Name");
            builder.AddColumn("Position");
            builder.AddWhereCondition("Salary > 50000");
            builder.SetOrderBy("Name ASC");
            builder.Build();
            Console.WriteLine(query2);

            SqlQuery query = builder.GetQuery();
            Console.WriteLine(query.ToString());
            /////////////////////////////////////
            ///

        }
    }
}
