using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class ClothingStore
    {
        private readonly ISkirt _skirt;
        private readonly ITop _top;

        public ClothingStore(IClothingFactory factory)
        {
            _skirt = factory.CreateSkirt();
            _top = factory.CreateTop();
        }

        public void ShowOutfit()
        {
            _skirt.Wear();
            _top.Wear();
        }
    }
}
