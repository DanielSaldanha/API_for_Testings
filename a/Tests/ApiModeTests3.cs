using Moq;
using NUnit.Framework;
using a.Controllers;
using a.Data;
using a.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace a.Tests
{
    [TestFixture]
    public class ApiModeTests3
    {
        private CardapioController _controller;
        private Mock<DbSet<ApiMode>> _mockSet;
        private Mock<AppDbContext> _mockContext;

        [SetUp]
        public void Setup()
        {
            _mockSet = new Mock<DbSet<ApiMode>>();
            _mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            _controller = new CardapioController(_mockContext.Object);
        }

        private void SetupMockData(List<ApiMode> data)
        {
            var queryableData = data.AsQueryable();
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.Provider).Returns(queryableData.Provider);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.Expression).Returns(queryableData.Expression);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.ElementType).Returns(queryableData.ElementType);
            _mockSet.As<IQueryable<ApiMode>>().Setup(m => m.GetEnumerator()).Returns(queryableData.GetEnumerator());

            _mockContext.Setup(c => c.Cardapio).Returns(_mockSet.Object);
        }
        [Test]
        public async Task Get_FoiBemSucedido()
        {
            // Arrange
            var cardapioItems = new List<ApiMode>
            {
                //new ApiMode { Id = 1, prato = "Pizza" },
                new ApiMode { Id = 2, prato = "Aipim" }
                //new ApiMode { Id = 3, prato = "Aipo" },
            };
            SetupMockData(cardapioItems);

            //mockagem do FindAsync utilizado para a obtenção do id do dado desejado
            _mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((object[] ids) =>
            {
                return cardapioItems.FirstOrDefault(i => i.Id == (int)ids[0]);
            });

            // Act
            var result = await _controller.get(2);

            // Assert
            var OKRes = result as OkObjectResult;
            Assert.IsNotNull(OKRes);
            Assert.AreEqual(200, OKRes.StatusCode);
        }
        

        [Test]
        public async Task Delete_FoiBemSucedido()
        {
            // Arrange
            var cardapioItems = new List<ApiMode>
            {
                //new ApiMode { Id = 1, prato = "Pizza" },
                new ApiMode { Id = 2, prato = "Aipim" }
                //new ApiMode { Id = 3, prato = "Aipo" },
            };
            SetupMockData(cardapioItems);

            //mockagem do FindAsync utilizado para a obtenção do id do dado desejado
            _mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((object[] ids) =>
            {
                return cardapioItems.FirstOrDefault(i => i.Id == (int)ids[0]);
            });

            // Act
            var result = await _controller.delete(2);

            // Assert
            var noContentRes = result as NoContentResult;
            Assert.IsNotNull(noContentRes);
            Assert.AreEqual(204, noContentRes.StatusCode);
        }

        [Test]
        public async Task Delete_MalSucedido()
        {
            // Arrange
            var cardapioItems = new List<ApiMode>
            {
                //new ApiMode { Id = 1, prato = "Pizza" },
                new ApiMode { Id = 2, prato = "Aipim" }
                //new ApiMode { Id = 3, prato = "Aipo" },
            };
            SetupMockData(cardapioItems);

            //mockagem do FindAsync utilizado para a obtenção do id do dado desejado
            _mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((object[] ids) =>
            {
                return cardapioItems.FirstOrDefault(i => i.Id == (int)ids[0]);
            });

            // Act
            var result = await _controller.delete(1);

            // Assert
            var BadRes = result as BadRequestObjectResult;
            Assert.IsNotNull(BadRes);
            Assert.AreEqual(400, BadRes.StatusCode);
        }

        [Test]
        public async Task Post_BarradoQuandoQueijo()
        {
            // Arrange
            ApiMode invalidApiMode = new ApiMode
            {
                prato = "queijo"
            }; // Modelo nulo para simular um erro


            // Act
            var result = await _controller.post(invalidApiMode); // Chama o método com o modelo nulo

            // Assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            //Assert.AreEqual(400, badRequestResult.StatusCode); // Verifica se o status é 400 Bad Request
            Assert.AreEqual("Modelo inválido.", badRequestResult.Value); // Verifica a mensagem de erro
        }


        [Test]
        public async Task Post_Criado()
        {
            ApiMode am = new ApiMode
            {
                prato = "cebolinha"
            };

           // Configurando o mock para simular a adição de um item
            _mockSet.Setup(m => m.AddAsync(It.IsAny<ApiMode>(), default)).ReturnsAsync((ApiMode item, CancellationToken token) =>
            {
                // Aqui você deve simular que o ID é atribuído
                item.Id = (int)(new Random().Next(2, 100)); // Atribuindo um ID aleatório. Pode ser alterado conforme a lógica desejada.
                return new EntityEntry<ApiMode>(null); // Retornar um EntityEntry simulando um banco. item
            });

            // Configure o mock do DbContext para ter o DbSet simulado
            _mockContext.Setup(c => c.Cardapio).Returns(_mockSet.Object);


            var res = await _controller.post(am);

            var createdAtActionResult = res as CreatedAtActionResult;

            Assert.IsNotNull(createdAtActionResult);
            Assert.AreEqual(201, createdAtActionResult.StatusCode);
            Assert.IsNotNull(createdAtActionResult.Value);

            var returnedApiMode = createdAtActionResult.Value as ApiMode;
            Assert.AreEqual(am.Id, returnedApiMode.Id);
            Assert.AreEqual(am.prato, returnedApiMode.prato);
        }

        [Test]
        public async Task Post_BarradoQuandoNulo()
        {
            // Arrange
            var invalidApiMode = new ApiMode { Id = 1, prato = null }; // Prato vazio para simular um erro

            // Act
            var result = await _controller.post(invalidApiMode);

            // Assert
            var badRequestResult = result as BadRequestObjectResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode); // Verifica se o status é 400 Bad Request
            Assert.AreEqual("Modelo inválido.", badRequestResult.Value); // Verifica a mensagem de erro
        }


        [Test]
        public async Task testantoSe_OGet_Funciona()
        {
            // Arrange
            var cardapioItems = new List<ApiMode>
            {
              new ApiMode { Id = 1, prato = "Pizza" },
              new ApiMode { Id = 2, prato = "Aipim" }
            };

            SetupMockData(cardapioItems);

            // Mockagem do FindAsync utilizado para a obtenção do item pelo ID
            _mockSet.Setup(m => m.FindAsync(It.IsAny<object[]>())).ReturnsAsync((object[] ids) =>
            {
                return cardapioItems.FirstOrDefault(i => i.Id == (int)ids[0]);
            });

            // Act
            var res = await _controller.get(1); // Buscando pelo ID 1 que existe

            // Assert
            var ok = res as OkObjectResult;
            Assert.IsNotNull(ok);
            Assert.AreEqual(200, ok.StatusCode);
            Assert.IsNotNull(ok.Value);

            var returnedApiMode = ok.Value as ApiMode; // Aqui fazemos o cast do valor retornado
            Assert.IsNotNull(returnedApiMode); // Verificamos se o retorno não é nulo
            Assert.AreEqual(cardapioItems[0], returnedApiMode);
            Assert.AreEqual(1, returnedApiMode.Id); // Verificamos se o ID é o esperado
            Assert.AreEqual("Pizza", returnedApiMode.prato); // Verificamos se o prato corresponde ao esperado
           // Assert.AreEqual(new ApiMode{Id = 1,prato = "Pizza",}, returnedApiMode);
        }

        [Test]
        public async Task Put_UpdatesApiMode_WhenIdMatches()
        {
            // Arrange
            int id = 2;
            var initialItem = new ApiMode { Id = id, prato = "Pizza" };

            // Configurando o mock para retornar o item inicial no DbSet
            var items = new List<ApiMode>
            {
                   initialItem
            };

            SetupMockData(items);

            // Mockar o comportamento de Entry
            _mockContext.Setup(m => m.Entry(It.IsAny<ApiMode>())).Callback<ApiMode>(item =>
            {
                // Simular que o estado do item foi modificado
            });

            // Mockando SaveChangesAsync para não fazer nada, mas ainda retornar Task.CompletedTask
            _mockContext.Setup(m => m.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

            // O item que queremos atualizar
            var updatedItem = new ApiMode { Id = id, prato = "Pizza Atualizada" };

            // Act
            var result = await _controller.put(id, updatedItem);

            // Assert
            var noContentResult = result as NoContentResult;
            Assert.IsNotNull(noContentResult);
            Assert.AreEqual(204, noContentResult.StatusCode);

            // Verificação se SaveChangesAsync foi chamado
            _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task Put_FalhaQuando_Id_NaoE_Compativel()
        {
            // Configurando o mock para retornar o item inicial
            var items = new List<ApiMode>
            {
                 new ApiMode { Id = 1, prato = "Pizza" }
            };
            SetupMockData(items);

            //sem mock pois o tratamento de erros vem antes

            var dados = new ApiMode { Id = 2, prato = "Pizza Atualizada" }; // ID diferente do que foi passado

            // Act
            var result = await _controller.put(1, dados);

            // Assert
            var badRequestResult = result as BadRequestResult;
            Assert.IsNotNull(badRequestResult);
            Assert.AreEqual(400, badRequestResult.StatusCode);
        }
    }
}