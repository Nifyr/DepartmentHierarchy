namespace DepartmentHierarchy.Models.Csv
{
    public class DepartmentCsvRow
    {
        public ulong OID { get; set; }

        public string Title { get; set; } = "";

        public string Color { get; set; } = "";

        public ulong? DepartmentParent_OID { get; set; }
    }
}
