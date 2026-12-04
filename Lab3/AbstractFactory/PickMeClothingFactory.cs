using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class PickMeClothingFactory : IClothingFactory
    {
        public ISkirt CreateSkirt() => new PickMeSkirt();
        public ITop CreateTop() => new PickMeTop();
    }
}
