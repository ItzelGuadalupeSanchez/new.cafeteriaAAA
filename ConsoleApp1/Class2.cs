using Materia3A.Cafeteria;
using System;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;



internal class BebidaCaliente : Bebida
{
   
    private float temperatura;

   
    public float Temperatura
    {
        get { return temperatura; }
        set { temperatura = value; }
    }

    
    public BebidaCaliente(string _nombre,
                          string _tamaño,
                          float _temperatura,
                          float _precio)
        : base(_nombre, _tamaño, _precio)
    {
        temperatura = _temperatura;
    }

    
    public override string Preparar()
    {
        return "Estamos preparando un : " + nombre +
               " caliente a una temperatura de : " +
               temperatura + "° tamaño : " + tamaño;
    }
}