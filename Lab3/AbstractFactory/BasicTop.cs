using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class BasicTop : ITop
    {
        public void Wear()
        {
            Console.WriteLine("Надеваем базовую кофту — белая, оверсайз, чтобы не выделяться из толпы.");
        }
    }
}
