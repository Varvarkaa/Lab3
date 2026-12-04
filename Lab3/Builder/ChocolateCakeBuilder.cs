using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Builder
{
    public class ChocolateCakeBuilder : ICakeBuilder
    {
        private Cake _cake = new Cake();

        public void BuildBase() => _cake.Base = "шоколадные коржи";
        public void BuildCream() => _cake.Cream = "шоколадный сливочный крем";
        public void BuildFilling() => _cake.Filling = "вишня";
        public void BuildDecor() => _cake.Decor = "тёртый белый шоколад";

        public Cake GetResult() => _cake;
    }
}
