using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Builder
{
    public interface ICakeBuilder
    {
        void BuildBase();
        void BuildCream();
        void BuildFilling();
        void BuildDecor();
        Cake GetResult();
    }
}
