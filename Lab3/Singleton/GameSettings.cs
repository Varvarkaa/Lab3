using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3.Singleton
{
    public class GameSettings
    {
        private static GameSettings instance;

        public int Volume { get; set; }
        public string Language { get; set; }

        private GameSettings()
        {
            Volume = 50;
            Language = "English";
        }

        public static GameSettings GetInstance()
        {
            if (instance == null)
            {
                instance = new GameSettings();
            }
            return instance;
        }
    }
}
