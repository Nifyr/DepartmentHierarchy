using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Moq;
using Xunit;
using DepartmentHierarchy.Services;
using DepartmentHierarchy.Models.Dto;

namespace DepartmentHierarchy.Tests
{
    public class DepartmentCsvServiceTests : IDisposable
    {
        private readonly string _tmpRoot;

        public DepartmentCsvServiceTests()
        {
            _tmpRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tmpRoot);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            try { Directory.Delete(_tmpRoot, true); } catch { }
        }

        [Fact]
        public void GetDepartmentHierarchy_ReturnsHierarchy_WhenCsvIsValid()
        {
            // Arrange
            string dataDir = Path.Combine(_tmpRoot, "Data");
            Directory.CreateDirectory(dataDir);
            string csv = "OID,Title,Color,DepartmentParent_OID\n" +
                         "1,Root,#FFFFFF,\n" +
                         "2,Child,#000000,1\n" +
                         "3,Grandchild,#111111,2\n";
            File.WriteAllText(Path.Combine(dataDir, "departments.csv"), csv);

            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(_tmpRoot);

            var service = new DepartmentCsvService(envMock.Object);

            // Act
            var result = service.GetDepartmentHierarchy().ToList();

            // Assert
            Assert.Single(result); // one root
            DepartmentDto root = result[0];
            Assert.Equal(1UL, root.Oid);
            Assert.Equal((uint)2, root.NumDescendants); // child + grandchild
            Assert.Single(root.Departments);
            var child = root.Departments[0];
            Assert.Equal(2UL, child.Oid);
            Assert.Equal((uint)1, child.NumDescendants); // grandchild
            Assert.Single(child.Departments);
            Assert.Equal(3UL, child.Departments[0].Oid);
        }

        [Fact]
        public void GetDepartmentHierarchy_ThrowsFileNotFoundException_WhenCsvMissing()
        {
            // Arrange: content root exists but contains no Data/departments.csv
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(_tmpRoot);

            var service = new DepartmentCsvService(envMock.Object);

            // Act & Assert
            Assert.Throws<FileNotFoundException>(() => service.GetDepartmentHierarchy());
        }
    }
}