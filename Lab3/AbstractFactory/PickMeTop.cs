using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class PickMeTop : ITop
    {
        public void Wear()
        {
            Console.WriteLine("Надеваем кофту в стиле пикми — розувую, с блестками, с открытыми плечами, чтобы все спрашивали где такую купить.");
        }
    }
}
