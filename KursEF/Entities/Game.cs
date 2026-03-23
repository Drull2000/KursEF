using System;
using System.Collections.Generic;
using System.Text;
using static System.Collections.Specialized.BitVector32;

namespace KursEF.Entities
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }

        public List<Session> Sessions { get; set; } = new();
    }
}
