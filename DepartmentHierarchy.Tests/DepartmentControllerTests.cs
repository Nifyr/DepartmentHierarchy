using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using DepartmentHierarchy.Controllers;
using DepartmentHierarchy.Services;
using DepartmentHierarchy.Models.Dto;

namespace DepartmentHierarchy.Tests
{
    public class DepartmentControllerTests
    {
        [Fact]
        public void Get_ReturnsOk_WithServiceData()
        {
            // Arrange
            var sample = new List<DepartmentDto>
            {
                new() { Oid = 1, Title = "Root", NumDescendants = 0 }
            };
            var svcMock = new Mock<IDepartmentService>();
            svcMock.Setup(s => s.GetDepartmentHierarchy()).Returns(sample);

            var controller = new DepartmentController(svcMock.Object);

            // Act
            var result = controller.Get();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(sample, ok.Value);
        }

        [Fact]
        public void Get_Returns500_WithFileNotFoundMessage()
        {
            // Arrange
            var svcMock = new Mock<IDepartmentService>();
            svcMock.Setup(s => s.GetDepartmentHierarchy()).Throws<FileNotFoundException>();

            var controller = new DepartmentController(svcMock.Object);

            // Act
            var result = controller.Get();

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
            Assert.NotNull(obj.Value);
        }

        [Fact]
        public void Get_Returns500_WithInvalidDataMessage()
        {
            // Arrange
            var svcMock = new Mock<IDepartmentService>();
            svcMock.Setup(s => s.GetDepartmentHierarchy()).Throws<InvalidDataException>();

            var controller = new DepartmentController(svcMock.Object);

            // Act
            var result = controller.Get();

            // Assert
            var obj = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, obj.StatusCode);
            Assert.NotNull(obj.Value);
        }
    }
}