using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculadora;

namespace Calculadora.Tests
{
    [TestClass]
    public class CalculadoraTests
    {
        [TestMethod]
        public void Suma_DosNumeros_RetornaResultadoCorrecto()
        {
            // Act
            int resultado = Calculadora.Suma(2, 3);

            // Assert
            Assert.AreEqual(5, resultado);
        }

        [TestMethod]
        public void Resta_DosNumeros_RetornaResultadoCorrecto()
        {
            int resultado = Calculadora.Resta(5, 3);

            Assert.AreEqual(2, resultado);
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Division_PorCero_LanzaExcepcion()
        {
            Calculadora.Division(5, 0);
        }
    }
}