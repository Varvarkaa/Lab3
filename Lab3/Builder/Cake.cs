using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Builder
{
    public class Cake
    {
        public string Base { get; set; }      // коржи
        public string Cream { get; set; }     // крем
        public string Filling { get; set; }   // начинка
        public string Decor { get; set; }     // украшение

        public override string ToString()
        {
            return $"Торт: коржи={Base}, крем={Cream}, начинка={Filling}, декор={Decor}";
        }
    }
}
