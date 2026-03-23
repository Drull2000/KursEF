using System;
using System.Collections.Generic;
using System.Text;

namespace KursEF.Entities
{
    public class Member
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public DateTime JoinDate { get; set; }

        public List<MemberSession> MemberSessions { get; set; } = new();
    }
}
