using DepartmentHierarchy.Models.Dto;

namespace DepartmentHierarchy.Services
{
    public interface IDepartmentService
    {
        public IEnumerable<DepartmentDto> GetDepartmentHierarchy();
    }
}
