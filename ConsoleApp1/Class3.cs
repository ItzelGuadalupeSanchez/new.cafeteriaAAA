using System;
using System.Collections.Generic;
using System.Text;

using System;

namespace Materia3A.Cafeteria
{
    internal class BebidaFria : Bebida
    {
        private int CantidadHielo;

      
        public int cantidadHielo
        {
            get { return CantidadHielo; }
            set { CantidadHielo = value; }
        }

       
        public BebidaFria(string _nombre,
                          string _tamaño,
                          int _cantidadHielo,
                          float _precio)
            : base(_nombre, _tamaño, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        
        public override string Preparar()
        {
            return "Estamos preparando un : " + nombre +
                   " Helado (Con " + CantidadHielo +
                   " cubos de hielo) tamaño : " + tamaño;
        }
    }
}