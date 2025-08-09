using Moq;
using NUnit.Framework;
using Microsoft.AspNetCore.Mvc;
using a.Controllers;
using a.Data;
using a.Model;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace a.Tests
{
    [TestFixture]
    public class TesteComMock
    {
        private CardapioController _controller;
        private Mock<DbSet<ApiMode>> _mockSet;
        private Mock<AppDbContext> _mockContext;

        [SetUp]
        public void Setup()
        {
            _mockSet = new Mock<DbSet<ApiMode>>();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            // O mock do DbContext é configurado aqui
            _mockContext = new Mock<AppDbContext>(options);
            _controller = new CardapioController(_mockContext.Object);
        }

        [Test]
        public async Task Get_ReturnsOk_WhenItemExists()
        {
            // Arrange
            var stubData = new List<ApiMode>
            {
                new ApiMode { Id = 1, prato = "Pizza" }
            };

            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.Provider).Returns(stubData.AsQueryable().Provider);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.Expression).Returns(stubData.AsQueryable().Expression);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.ElementType).Returns(stubData.AsQueryable().ElementType);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.GetEnumerator()).Returns(stubData.GetEnumerator());

            // Configura o DbSet no DbContext
            _mockContext.Setup(c => c.Cardapio).Returns(_mockSet.Object);

            // Act
            var result = await _controller.get(1);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
        }

        [Test]
        public async Task Get_CallsFindAsync_WithCorrectId()
        {
            // Arrange
            var stubData = new List<ApiMode>
            {
                new ApiMode { Id = 1, prato = "Pizza" }
            };

            _mockSet.Setup(m => m.FindAsync(1)).ReturnsAsync(stubData[0]);
            _mockContext.Setup(c => c.Cardapio).Returns(_mockSet.Object);

            // Act
            var result = await _controller.get(1);

            // Assert
            // Verifica se FindAsync foi chamado com o ID correto
            _mockSet.Verify(m => m.FindAsync(1), Times.Once);
        }

        [Test]
        public async Task Get_ReturnsNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            _mockSet.Setup(m => m.FindAsync(3)).ReturnsAsync((ApiMode)null);
            _mockContext.Setup(c => c.Cardapio).Returns(_mockSet.Object);

            // Act
            var result = await _controller.get(3);

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(result);
        }
    }
}