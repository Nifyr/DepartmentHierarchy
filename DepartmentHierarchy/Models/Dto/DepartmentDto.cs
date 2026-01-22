namespace DepartmentHierarchy.Models.Dto
{
    public class DepartmentDto
    {
        public ulong Oid { get; set; }

        public string Title { get; set; } = "";

        public uint NumDescendants { get; set; }

        public string Color { get; set; } = "";

        public List<DepartmentDto> Departments { get; set; } = [];
    }
}
