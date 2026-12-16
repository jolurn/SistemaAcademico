using Academico.Core.Enums;
using Academico.Core.Interfaces;
using Academico.Core.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Tests
{
    public class MatriculaRepositoryMockTests
    {
        [Fact]
        public async Task ObtenerPorIdAsync_IdExistente_RetornaMatricula()
        {
            // Arrange
            var mockRepo = new Mock<IMatriculaRepository>();
            var esperada = new Matricula
            {
                Id = 10,
                Estado = EstadoMatricula.PENDIENTE,
                Observaciones = "Matrícula regular",
                Activo = true
            };

            mockRepo.Setup(r => r.ObtenerPorIdAsync(10))
                .ReturnsAsync(esperada);

            // Act
            var resultado = await mockRepo.Object.ObtenerPorIdAsync(10);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(10, resultado!.Id);
            Assert.Equal(EstadoMatricula.PENDIENTE, resultado.Estado);
            mockRepo.Verify(r => r.ObtenerPorIdAsync(10), Times.Once);
        }

        [Fact]
        public async Task ObtenerPorIdAsync_IdInexistente_RetornaNull()
        {
            // Arrange
            var mockRepo = new Mock<IMatriculaRepository>();
            mockRepo.Setup(r => r.ObtenerPorIdAsync(999))
                .ReturnsAsync((Matricula?)null);

            // Act
            var resultado = await mockRepo.Object.ObtenerPorIdAsync(999);

            // Assert
            Assert.Null(resultado);
            mockRepo.Verify(r => r.ObtenerPorIdAsync(999), Times.Once);
        }

        [Fact]
        public async Task AgregarAsync_MatriculaValida_InvocaRepositorioUnaVez()
        {
            // Arrange
            var mockRepo = new Mock<IMatriculaRepository>();
            var nuevaMatricula = new Matricula
            {
                AlumnoProgramaId = 2,
                PeriodoId = 1,
                Estado = EstadoMatricula.PENDIENTE,
                Observaciones = "Prueba unitaria"
            };

            mockRepo.Setup(r => r.AgregarAsync(It.IsAny<Matricula>()))
                .Returns(Task.CompletedTask);

            // Act
            await mockRepo.Object.AgregarAsync(nuevaMatricula);

            // Assert
            mockRepo.Verify(r => r.AgregarAsync(It.Is<Matricula>(m => m.AlumnoProgramaId == 2)), Times.Once);
        }

        [Fact]
        public async Task EliminarLogicoAsync_IdValido_EjecutaSoftDeleteUnaVez()
        {
            // Arrange
            var mockRepo = new Mock<IMatriculaRepository>();
            mockRepo.Setup(r => r.EliminarLogicoAsync(4))
                .Returns(Task.CompletedTask);

            // Act
            await mockRepo.Object.EliminarLogicoAsync(4);

            // Assert
            mockRepo.Verify(r => r.EliminarLogicoAsync(4), Times.Once);
        }
    }
}
