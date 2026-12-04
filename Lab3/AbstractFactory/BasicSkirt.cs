using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class BasicSkirt : ISkirt
    {
        public void Wear()
        {
            Console.WriteLine("Надеваем базовую юбку — чёрная, скучная, никакой индивидуальности, чтобы быть нормисом.");
        }
    }
}
