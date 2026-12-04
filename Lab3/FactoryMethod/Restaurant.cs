using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.FactoryMethod
{
    public abstract class Restaurant
    {
        public abstract IDish CreateDish();

        public void OrderDish()
        {
            IDish dish = CreateDish();
            dish.Prepare();
        }
    }
}
