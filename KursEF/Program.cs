using KursEF.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var db = new AppDbContext();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        if (!db.Games.Any())
        {
            var games = new[]
            {
                new Game { Title="Catan", Genre="Strategy", MinPlayers=3, MaxPlayers=4 },
                new Game { Title="Carcassonne", Genre="Tile", MinPlayers=2, MaxPlayers=5 },
                new Game { Title="Monopoly", Genre="Economic", MinPlayers=2, MaxPlayers=6 },
                new Game { Title="Uno", Genre="Card", MinPlayers=2, MaxPlayers=10 },
                new Game { Title="Chess", Genre="Abstract", MinPlayers=2, MaxPlayers=2 }
            };

            var members = new[]
            {
                new Member { FullName="Ivan Ivanov", JoinDate=DateTime.Now.AddMonths(-5)},
                new Member { FullName="Petro Petrov", JoinDate=DateTime.Now.AddMonths(-3)},
                new Member { FullName="Anna Shevchenko", JoinDate=DateTime.Now.AddMonths(-2)},
                new Member { FullName="Oleg Bondar", JoinDate=DateTime.Now.AddMonths(-1)},
                new Member { FullName="Maria Koval", JoinDate=DateTime.Now }
            };

            db.Games.AddRange(games);
            db.Members.AddRange(members);
            db.SaveChanges();

            var rand = new Random();

            for (int i = 0; i < 10; i++)
            {
                var game = db.Games
                    .AsEnumerable()                  // материализуем на клиенте
                    .OrderBy(_ => Guid.NewGuid())    // рандом на клиенте
                    .First();

                var session = new Session
                {
                    GameId = game.Id,
                    Date = DateTime.Now.AddDays(-rand.Next(30)),
                    DurationMinutes = rand.Next(30, 180)
                };

                db.Sessions.Add(session);

                var randomMembers = db.Members
                    .AsEnumerable()                  // материализуем на клиенте
                    .OrderBy(_ => Guid.NewGuid())    // рандом на клиенте
                    .Take(rand.Next(2, 5))
                    .ToList();

                foreach (var m in randomMembers)
                {
                    db.MemberSessions.Add(new MemberSession
                    {
                        MemberId = m.Id,
                        Session = session
                    });
                }

                db.SaveChanges();
            }
        }

        Console.WriteLine("БД створена і заповнена!");
    }
}