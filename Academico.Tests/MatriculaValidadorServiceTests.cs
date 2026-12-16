using Academico.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Tests
{
    public class MatriculaValidadorServiceTests
    {
        private readonly MatriculaValidadorService _validador = new();

        [Fact]
        public void ValidarSolicitud_DatosValidos_RetornaTrue()
        {
            // Arrange
            int alumnoId = 1;
            int periodoId = 20261;
            var seccionIds = new[] { 10, 20 };

            // Act
            var resultado = _validador.ValidarSolicitud(alumnoId, periodoId, seccionIds);

            // Assert
            Assert.True(resultado.EsValido);
            Assert.Equal(string.Empty, resultado.Error);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-50)]
        public void ValidarSolicitud_AlumnoIdInvalido_RetornaFalse(int alumnoIdInvalido)
        {
            // Arrange
            int periodoId = 1;
            var seccionIds = new[] { 1 };

            // Act
            var resultado = _validador.ValidarSolicitud(alumnoIdInvalido, periodoId, seccionIds);

            // Assert
            Assert.False(resultado.EsValido);
            Assert.Contains("alumno", resultado.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void ValidarSolicitud_PeriodoIdInvalido_RetornaFalse(int periodoIdInvalido)
        {
            // Arrange
            int alumnoId = 1;
            var seccionIds = new[] { 1 };

            // Act
            var resultado = _validador.ValidarSolicitud(alumnoId, periodoIdInvalido, seccionIds);

            // Assert
            Assert.False(resultado.EsValido);
            Assert.Contains("periodo", resultado.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ValidarSolicitud_SinSecciones_RetornaFalse()
        {
            // Arrange
            int alumnoId = 1;
            int periodoId = 1;
            var seccionIds = Array.Empty<int>();

            // Act
            var resultado = _validador.ValidarSolicitud(alumnoId, periodoId, seccionIds);

            // Assert
            Assert.False(resultado.EsValido);
            Assert.Contains("sección", resultado.Error, StringComparison.OrdinalIgnoreCase);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public void ValidarSolicitud_SeccionIdInvalido_RetornaFalse(int seccionIdInvalido)
        {
            // Arrange
            int alumnoId = 1;
            int periodoId = 1;
            var seccionIds = new[] { 1, seccionIdInvalido };

            // Act
            var resultado = _validador.ValidarSolicitud(alumnoId, periodoId, seccionIds);

            // Assert
            Assert.False(resultado.EsValido);
            Assert.Contains("sección", resultado.Error, StringComparison.OrdinalIgnoreCase);
        }
    }
}
