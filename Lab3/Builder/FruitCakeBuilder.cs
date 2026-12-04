using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Builder
{
    public class FruitCakeBuilder : ICakeBuilder
    {
        private Cake _cake = new Cake();

        public void BuildBase() => _cake.Base = "ванильные коржи";
        public void BuildCream() => _cake.Cream = "ванильный сливочный крем";
        public void BuildFilling() => _cake.Filling = "клубника и манго";
        public void BuildDecor() => _cake.Decor = "свежие клубника, манго и малина";

        public Cake GetResult() => _cake;
    }
}
