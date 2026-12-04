using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Builder
{
    public class CakeDirector
    {
        private readonly ICakeBuilder _builder;

        public CakeDirector(ICakeBuilder builder)
        {
            _builder = builder;
        }

        public void ConstructCake()
        {
            _builder.BuildBase();
            _builder.BuildCream();
            _builder.BuildFilling();
            _builder.BuildDecor();
        }

        public Cake GetCake()
        {
            return _builder.GetResult();
        }
    }
}
