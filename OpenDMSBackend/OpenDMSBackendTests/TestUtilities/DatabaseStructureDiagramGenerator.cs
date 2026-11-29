using GRYLibrary.Core.APIServer.Services.Database;
using GRYLibrary.Core.APIServer.Utilities;
using GRYLibrary.Core.Logging.GRYLogger;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;

namespace OpenDMSBackend.Tests.TestUtilities
{
    /// <summary>
    /// Reads the current schema (tables, columns, foreign keys) of an already-migrated database and writes it
    /// as a PlantUML entity-relationship diagram. Used by <c>DatabaseStructureTestsForMariaDB</c> and
    /// <c>DatabaseStructureTestsForPostgreSQL</c>, one diagram per database-type, because the two database-types
    /// differ in the details of their column-types.
    /// </summary>
    /// <remarks>
    /// Everything project-specific is passed in as a parameter (the database-connection and the target file),
    /// so this class has no dependency on OpenDMSBackend beyond the generic GRYLibrary database
    /// abstraction - it is meant to be reusable as-is (and eventually move into GRYLibrary itself) for any
    /// project built on <see cref="IProjectSpecificDatabaseInteractor"/>.
    /// </remarks>
    internal static class DatabaseStructureDiagramGenerator
    {
        private const string MigrationBookkeepingTableName = "GRYMigrationInformation";

        /// <param name="database">The database-connection to read the schema from. Its migrations must already have been run.</param>
        /// <param name="log">The logger used while querying the database.</param>
        /// <param name="title">The title shown at the top of the generated diagram.</param>
        /// <param name="targetFile">The file the generated PlantUML diagram is written to.</param>
        /// <returns>The generated PlantUML diagram content.</returns>
        // Only the columns/tables which the SQL standard defines identically for both MariaDB and PostgreSQL are used
        // here (unlike e.g. MySQL's proprietary COLUMN_TYPE/COLUMN_KEY or REFERENCED_TABLE_NAME on KEY_COLUMN_USAGE,
        // which PostgreSQL does not have), so this one query works for both database-types without a per-type branch.
        // TABLE_SCHEMA is filtered to exclude the built-in system schemas of both engines - what remains is exactly
        // the tables of this application, since each database-type runs in its own dedicated, single-purpose
        // container for the tests (see DatabaseTestFrameworkForMariaDB/DatabaseTestFrameworkForPostgreSQL).
        private static readonly string[] SystemSchemas = { "information_schema", "pg_catalog", "mysql", "performance_schema", "sys" };

        internal static string Generate<TProjectSpecificDatabaseInteractor>(TProjectSpecificDatabaseInteractor database, IGRYLog log, string title, string targetFile) where TProjectSpecificDatabaseInteractor : IProjectSpecificDatabaseInteractor
        {
            IList<ColumnInformation> columns = DBUtilities.RunTransaction<IList<ColumnInformation>, TProjectSpecificDatabaseInteractor>(nameof(Generate), log, database, true, (command) =>
            {
                IList<ColumnInformation> result = new List<ColumnInformation>();
                command.CommandText = @"
                    SELECT c.TABLE_NAME, c.COLUMN_NAME, c.DATA_TYPE, c.IS_NULLABLE,
                           CASE WHEN pk.COLUMN_NAME IS NOT NULL THEN 'PRI' ELSE '' END AS COLUMN_KEY
                    FROM information_schema.COLUMNS c
                    LEFT JOIN (
                        SELECT kcu.TABLE_SCHEMA, kcu.TABLE_NAME, kcu.COLUMN_NAME
                        FROM information_schema.TABLE_CONSTRAINTS tc
                        JOIN information_schema.KEY_COLUMN_USAGE kcu
                            ON kcu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME AND kcu.TABLE_SCHEMA = tc.TABLE_SCHEMA
                        WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                    ) pk ON pk.TABLE_SCHEMA = c.TABLE_SCHEMA AND pk.TABLE_NAME = c.TABLE_NAME AND pk.COLUMN_NAME = c.COLUMN_NAME
                    WHERE c.TABLE_NAME <> @MigrationTableName AND c.TABLE_SCHEMA NOT IN (@SystemSchema0, @SystemSchema1, @SystemSchema2, @SystemSchema3, @SystemSchema4)
                    ORDER BY c.TABLE_NAME, c.ORDINAL_POSITION;";
                command.Parameters.Add(database.GetGenericDatabaseInteractor().GetParameter("MigrationTableName", MigrationBookkeepingTableName));
                for (int index = 0; index < SystemSchemas.Length; index++)
                {
                    command.Parameters.Add(database.GetGenericDatabaseInteractor().GetParameter($"SystemSchema{index}", SystemSchemas[index]));
                }
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new ColumnInformation(
                        tableName: reader.GetString(0),
                        columnName: reader.GetString(1),
                        columnType: reader.GetString(2),
                        isNullable: reader.GetString(3) == "YES",
                        isPrimaryKey: reader.GetString(4) == "PRI"));
                }
                return result;
            })[0]!;

            // Composite foreign keys are paired by matching ordinal position between the referencing and the
            // referenced key columns. This project only has single-column keys, so that pairing is unambiguous here.
            IList<ForeignKeyInformation> foreignKeys = DBUtilities.RunTransaction<IList<ForeignKeyInformation>, TProjectSpecificDatabaseInteractor>(nameof(Generate), log, database, true, (command) =>
            {
                IList<ForeignKeyInformation> result = new List<ForeignKeyInformation>();
                command.CommandText = @"
                    SELECT kcu.TABLE_NAME, kcu.COLUMN_NAME, ccu.TABLE_NAME AS REFERENCED_TABLE_NAME, ccu.COLUMN_NAME AS REFERENCED_COLUMN_NAME
                    FROM information_schema.KEY_COLUMN_USAGE kcu
                    JOIN information_schema.REFERENTIAL_CONSTRAINTS rc
                        ON rc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME AND rc.CONSTRAINT_SCHEMA = kcu.TABLE_SCHEMA
                    JOIN information_schema.KEY_COLUMN_USAGE ccu
                        ON ccu.CONSTRAINT_NAME = rc.UNIQUE_CONSTRAINT_NAME AND ccu.TABLE_SCHEMA = rc.UNIQUE_CONSTRAINT_SCHEMA AND ccu.ORDINAL_POSITION = kcu.ORDINAL_POSITION
                    WHERE kcu.TABLE_SCHEMA NOT IN (@SystemSchema0, @SystemSchema1, @SystemSchema2, @SystemSchema3, @SystemSchema4)
                    ORDER BY kcu.TABLE_NAME, kcu.COLUMN_NAME;";
                for (int index = 0; index < SystemSchemas.Length; index++)
                {
                    command.Parameters.Add(database.GetGenericDatabaseInteractor().GetParameter($"SystemSchema{index}", SystemSchemas[index]));
                }
                using DbDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new ForeignKeyInformation(
                        tableName: reader.GetString(0),
                        columnName: reader.GetString(1),
                        referencedTableName: reader.GetString(2),
                        referencedColumnName: reader.GetString(3)));
                }
                return result;
            })[0]!;

            string plantUml = GeneratePlantUml(title, columns, foreignKeys);
            Directory.CreateDirectory(Path.GetDirectoryName(targetFile)!);
            File.WriteAllText(targetFile, plantUml, new UTF8Encoding(false));
            return plantUml;
        }

        private static string GeneratePlantUml(string title, IList<ColumnInformation> columns, IList<ForeignKeyInformation> foreignKeys)
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("@startuml");
            builder.AppendLine($"title {title}");
            builder.AppendLine("hide circle");
            // Routes every relationship-line as a sequence of horizontal/vertical segments (right angles only),
            // instead of PlantUML's default diagonal/curved routing.
            builder.AppendLine("skinparam linetype ortho");
            builder.AppendLine();

            foreach (IGrouping<string, ColumnInformation> table in columns.GroupBy(c => c.TableName))
            {
                builder.AppendLine($"entity \"{table.Key}\" {{");
                IList<ColumnInformation> primaryKeyColumns = table.Where(c => c.IsPrimaryKey).ToList();
                IList<ColumnInformation> otherColumns = table.Where(c => !c.IsPrimaryKey).ToList();
                foreach (ColumnInformation column in primaryKeyColumns)
                {
                    builder.AppendLine($"  * {column.ColumnName} : {column.ColumnType} <<PK>>");
                }
                if (primaryKeyColumns.Count > 0 && otherColumns.Count > 0)
                {
                    builder.AppendLine("  --");
                }
                foreach (ColumnInformation column in otherColumns)
                {
                    string nullability = column.IsNullable ? "" : " <<NOT NULL>>";
                    builder.AppendLine($"  {column.ColumnName} : {column.ColumnType}{nullability}");
                }
                builder.AppendLine("}");
                builder.AppendLine();
            }

            foreach (ForeignKeyInformation foreignKey in foreignKeys)
            {
                builder.AppendLine($"\"{foreignKey.TableName}\" }}o--|| \"{foreignKey.ReferencedTableName}\" : {foreignKey.ColumnName}");
            }

            builder.AppendLine("@enduml");
            return builder.ToString();
        }

        private sealed class ColumnInformation
        {
            public string TableName { get; }
            public string ColumnName { get; }
            public string ColumnType { get; }
            public bool IsNullable { get; }
            public bool IsPrimaryKey { get; }

            public ColumnInformation(string tableName, string columnName, string columnType, bool isNullable, bool isPrimaryKey)
            {
                this.TableName = tableName;
                this.ColumnName = columnName;
                this.ColumnType = columnType;
                this.IsNullable = isNullable;
                this.IsPrimaryKey = isPrimaryKey;
            }
        }

        private sealed class ForeignKeyInformation
        {
            public string TableName { get; }
            public string ColumnName { get; }
            public string ReferencedTableName { get; }
            public string ReferencedColumnName { get; }

            public ForeignKeyInformation(string tableName, string columnName, string referencedTableName, string referencedColumnName)
            {
                this.TableName = tableName;
                this.ColumnName = columnName;
                this.ReferencedTableName = referencedTableName;
                this.ReferencedColumnName = referencedColumnName;
            }
        }
    }
}
