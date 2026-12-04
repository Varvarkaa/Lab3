using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class BasicClothingFactory : IClothingFactory
    {
        public ISkirt CreateSkirt() => new BasicSkirt();
        public ITop CreateTop() => new BasicTop();
    }
}
