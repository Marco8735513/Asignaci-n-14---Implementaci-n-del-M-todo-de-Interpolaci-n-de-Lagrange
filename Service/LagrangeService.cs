using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class LagrangeService
    {
        /// <summary>
        /// Calcula la multiplicatoria L_i(x) del término i
        /// </summary>
        private double Multiplicatoria(int i, double[,] puntos, int n, double x)
        {
            double producto = 1.0;
            for (int j = 0; j <= n; j++)
            {
                if (j != i)
                {
                    producto *= (x - puntos[j, 0]) / (puntos[i, 0] - puntos[j, 0]);
                }
            }
            return producto;
        }

        /// <summary>
        /// Interpola un valor x usando el método de Lagrange
        /// </summary>
        /// <param name="puntos">Arreglo de puntos [x, f(x)]</param>
        /// <param name="n">Grado del polinomio (n+1 puntos)</param>
        /// <param name="x">Valor a interpolar</param>
        /// <returns>Valor interpolado f(x)</returns>
        public double Interpolacion(double[,] puntos, int n, double x)
        {
            double suma = 0.0;
            for (int i = 0; i <= n; i++)
            {
                suma += Multiplicatoria(i, puntos, n, x) * puntos[i, 1];
            }
            return suma;
        }

    }
}
