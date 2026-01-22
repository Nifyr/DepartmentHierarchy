using CsvHelper;
using DepartmentHierarchy.Models.Csv;
using DepartmentHierarchy.Models.Dto;
using System.Globalization;

namespace DepartmentHierarchy.Services
{
    public class DepartmentCsvService(IWebHostEnvironment env) : IDepartmentService
    {
        private readonly string DATA_PATH = Path.Combine("Data", "departments.csv");

        public IEnumerable<DepartmentDto> GetDepartmentHierarchy()
        {
            string path = Path.Combine(env.ContentRootPath, DATA_PATH);
            if (!File.Exists(path))
                throw new FileNotFoundException("The CSV data file was not found.", path);

            try
            {
                using StreamReader reader = new(path);
                using CsvReader csv = new(reader, CultureInfo.InvariantCulture);

                List<DepartmentCsvRow> rows = [.. csv.GetRecords<DepartmentCsvRow>()];

                Dictionary<ulong, DepartmentDto> dtos = rows.Select(r => new DepartmentDto
                {
                    Oid = r.OID,
                    Title = r.Title,
                    Color = r.Color,
                    Departments = [],
                }).ToDictionary(dto => dto.Oid);

                // If for some reason there happens to be cyclic references in the csv data:
                // 1. Why have you done this
                // 2. This code will not detect such cycles and will simply exclude any departments involved in one
                List<DepartmentDto> departmentHierarchy = [];
                foreach (DepartmentCsvRow row in rows)
                {
                    if (!row.DepartmentParent_OID.HasValue)
                    {
                        // Root department detected
                        departmentHierarchy.Add(dtos[row.OID]);
                        continue;
                    }

                    // Child department detected
                    DepartmentDto parentDto = dtos[row.DepartmentParent_OID.Value];
                    DepartmentDto childDto = dtos[row.OID];
                    parentDto.Departments.Add(childDto);
                }

                // Recursively update the number of descendants for each department
                UpdateNumDescendants(departmentHierarchy);

                return departmentHierarchy;
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("Failed to parse CSV data file.", ex);
            }
        }

        private static void UpdateNumDescendants(IEnumerable<DepartmentDto> departmentHierarchy)
        {
            foreach (DepartmentDto dto in departmentHierarchy)
                UpdateNumDescendantsRec(dto);
        }

        // Recursively count and update the number of descendants for a department
        private static uint UpdateNumDescendantsRec(DepartmentDto dto)
        {
            uint count = (uint)dto.Departments.Count;
            foreach (DepartmentDto child in dto.Departments)
            {
                count += UpdateNumDescendantsRec(child);
            }
            dto.NumDescendants = count;
            return count;
        }
    }
}
