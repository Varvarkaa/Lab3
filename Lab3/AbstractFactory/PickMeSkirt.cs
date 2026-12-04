using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.AbstractFactory
{
    public class PickMeSkirt : ISkirt
    {
        public void Wear()
        {
            Console.WriteLine("Надеваем юбку в стиле пикми — розовая, милая, короткая, чтобы быть самой модной и крутой.");
        }
    }
}
