using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.FactoryMethod
{
    public class Sushi : IDish
    {
        public void Prepare()
        {
            Console.WriteLine("Готовим суши: кладем рис на нори, добавляем лосось и авокадо.");
        }
    }
}
