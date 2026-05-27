using System;
using System;
using System.Collections.Generic;
using System.Text;


        using System;

namespace Materia3A.Cafeteria
{
    internal class Bebida
    {
        
        private float Precio;
        private string Nombre;
        private string Tamaño;

    
        public float precio
        {
            get { return Precio; }

            set
            {
                if (value > 0)
                {
                    Precio = value;
                }
                else
                {
                    Precio = 0;
                }
            }
        }

       
        public string nombre
        {
            get { return Nombre; }
            set { Nombre = value; }
        }

      
        public string tamaño
        {
            get { return Tamaño; }
            set { Tamaño = value; }
        }

      
        public Bebida(string _nombre, string _tamaño, float _precio)
        {
            Nombre = _nombre;
            Tamaño = _tamaño;
            Precio = _precio;
        }

      
        public virtual string Preparar()
        {
            return "Preparando bebida...";
        }
    }
}