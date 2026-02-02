using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    ///Implementa operações atitmeticas.
    /// </summary>
    internal class Aritmetica
    {
        
        /// <summary>
        /// Operação soma.
        /// </summary>
        /// <returns> Retorna a soma de dois números. </returns>
        public int Somar(int x,int y)
        {
            return x + y;

        }
        /// <summary>
        /// Operação de subtração.
        /// </summary>
        /// <returns> Retorna a subtração de dois números. </returns>
        public int Subtrair(int x, int y)
        {
            return x - y;
        }
    }
}