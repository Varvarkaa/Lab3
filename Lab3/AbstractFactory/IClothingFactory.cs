using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public interface IClothingFactory
    {
        ISkirt CreateSkirt();
        ITop CreateTop();
    }
}
