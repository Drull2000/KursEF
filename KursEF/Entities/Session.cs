using System;
using System.Collections.Generic;
using System.Text;

namespace KursEF.Entities
{
    public class Session
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public DateTime Date { get; set; }
        public int DurationMinutes { get; set; }

        public Game Game { get; set; } = null!;
        public List<MemberSession> MemberSessions { get; set; } = new();
    }
}
