using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;

namespace LearnMe.DriveMe.Betting
{
    public class GameType
    {
        public string Name { get; set; }
        public bool IsProcessed { get; set; }

    }

    public class EventType
    {
        public string Name { get; set; }
        public bool IsProcessed { get; set; }

    }

    public class EventGame
    {
        public string Name { get; set; }
        public bool IsProcessed { get; set; }

        public DateTime StartTime { get; set; }

    }


    public class BettingCategory
    {
        public string Name { get; set; }
        public bool IsProcessed { get; set; }
    }


    public class BettingOption
    {
        public string Name { get; set; }
        public double Odds { get; set; }


        public bool IsProcessed { get; set; }
    }

   
    public class  BetOptionFlatTable
    {
        public string GameTypeName { get; set; }
        public string EventTypeName { get; set; }
        public string StartTime { get; set; }
        public string GameName { get; set; }

        public string BettingCategoryName { get; set; }
        public string BettingOptionName { get; set; }

        public double Odds { get; set; }
        public bool IsActivated { get; set; }
    }
}
