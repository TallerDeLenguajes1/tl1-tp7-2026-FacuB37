using System.Diagnostics.Contracts;
using System.Dynamic;

namespace SpaceCalculator
{
    class Calculadora
    {
        double dato;
        double resultado;
        public double Get()
        {
            return resultado;
        }
        public void Set(Double valor)
        {
            dato=valor;
            resultado=dato;
        }
        public void Sumar(double termino)
        {
            dato+=termino;
            resultado=dato;
        }
        public void Restar(double termino)
        {
            dato-=termino;
            resultado=dato;
        }
        public void Multiplicar(double termino)
        {
            dato*=termino;
            resultado=dato;
        }
        public void Dividir(double termino)
        {
            dato/=termino;
            resultado=dato;
        }
        public void Limpiar()
        {
            dato=0;
            resultado=0;
        }

    }
}