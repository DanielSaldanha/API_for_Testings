using a.Data;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using a.Tests;
using a.Model;
using a.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace a.Tests
{
    [TestFixture]
    public class TesteComStub
    {
        private CardapioController _controller;
        private Mock<DbSet<ApiMode>> _mockSet;
        private Mock<AppDbContext> _mockContext;

        [SetUp]
        public void Setup()
        {
            _mockSet = new Mock<DbSet<ApiMode>>();

            // Configurando opções dummy para o DbContext
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase") // Usando um banco de dados em memória
                .Options;

            _mockContext = new Mock<AppDbContext>(options);
            _controller = new CardapioController(_mockContext.Object);
        }

        [Test]
        public async Task Get_ReturnsOk_WhenItemExists()
        {
            // Arrange
            var stubData = new List<ApiMode>
            {
                new ApiMode { Id = 1, prato = "Pizza" },
                new ApiMode { Id = 2, prato = "Aipim" }
            };

            // STUB para simular o comportamento do DbContext
            _mockContext.Setup(c => c.Cardapio.FindAsync(1)).ReturnsAsync(stubData[0]);

            // Act
            var result = await _controller.get(1);

            // Assert
            var okResult = result as OkObjectResult;
            Assert.IsNotNull(okResult);
            Assert.AreEqual(200, okResult.StatusCode);
            Assert.AreEqual(stubData[0], okResult.Value);
        }

        [Test]
        public async Task Get_ReturnsNotFound_WhenItemDoesNotExist()
        {
            // Arrange
            // STUB que simula a inexistência do item
            _mockContext.Setup(c => c.Cardapio.FindAsync(3)).ReturnsAsync((ApiMode)null);

            // Act
            var result = await _controller.get(3);

            // Assert
            Assert.IsInstanceOf<NotFoundResult>(result);
        }
    }
}