using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Service; // tu namespace donde está LagrangeService

namespace Test
{
    [TestClass]
    public class LagrangeTest
    {
        private LagrangeService service;

        [TestInitialize]
        public void Setup()
        {
            service = new LagrangeService();
        }

        [TestMethod]
        public void Interpolacion_Lineal_Correcta()
        {
            // Datos de prueba lineal
            double[,] puntos = new double[,] { { 3, 5.25 }, { 5, 19.75 } };
            double x = 4.0; // valor a interpolar

            double resultado = service.Interpolacion(puntos, 1, x);

            
            Assert.AreEqual(12.5, resultado, 0.0001, "Interpolación lineal incorrecta");
        }

        [TestMethod]
        public void Interpolacion_Cuadratica()
        {
            double[,] puntos = new double[,] { { 2, 4 }, { 3, 5.25 }, { 5, 19.75 } };
            double x = 4.0;
            double resultado = service.Interpolacion(puntos, 2, x);

            // Valor exacto calculado con Lagrange: 10.5
            Assert.AreEqual(10.5, resultado, 0.0001, "Interpolación cuadrática incorrecta");
        }

        [TestMethod]
        public void Interpolacion_Cubica()
        {
            double[,] puntos = new double[,] { { 2, 4 }, { 3, 5.25 }, { 5, 19.75 }, { 6, 36 } };
            double x = 4.0;
            double resultado = service.Interpolacion(puntos, 3, x);

            // Valor exacto calculado con Lagrange: 10
            Assert.AreEqual(10.0, resultado, 0.0001, "Interpolación cúbica incorrecta");
        }

        [TestMethod]
        public void Interpolacion_ValorIgualAPunto()
        {
            // Verifica que si x es exactamente un punto de la tabla, devuelva el mismo valor
            double[,] puntos = new double[,] { { 1, 2 }, { 2, 4 }, { 3, 6 } };
            double x = 2.0;

            double resultado = service.Interpolacion(puntos, 2, x);

            Assert.AreEqual(4.0, resultado, 0.0001, "Interpolación en punto exacto incorrecta");
        }
    }
}
