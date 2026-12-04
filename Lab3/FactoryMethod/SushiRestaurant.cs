using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.FactoryMethod
{
    public class SushiRestaurant : Restaurant
    {
        public override IDish CreateDish()
        {
            return new Sushi();
        }
    }
}
