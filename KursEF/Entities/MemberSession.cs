using System;
using System.Collections.Generic;
using System.Text;

namespace KursEF.Entities
{
    public class MemberSession
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public int SessionId { get; set; }

        public Member Member { get; set; } = null!;
        public Session Session { get; set; } = null!;
    }
}
