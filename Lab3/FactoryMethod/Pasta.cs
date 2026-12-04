using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.FactoryMethod
{
    public class Pasta : IDish
    {
        public void Prepare()
        {
            Console.WriteLine("Готовим пасту: варим макароны, жарим бекон, добавляем соус карбонара.");
        }
    }
}
