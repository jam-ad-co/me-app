namespace App.Infrastructures.Persistence.Entities
{
    public class ColumnTypes
    {
        public const string Money = "decimal(19, 4)";
        public const string Inventory = "decimal(19, 4)";
        public const string Percent = "decimal(5, 2)";
        public const string DateTime = "datetime2(0)";
        public const string Date = "date";
        public const string Enum = "int";
    }
}
