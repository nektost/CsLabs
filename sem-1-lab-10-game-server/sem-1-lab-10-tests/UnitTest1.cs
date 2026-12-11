using NUnit.Framework;
using sem_1_lab_10_game_server;

namespace sem_1_lab_10_tests
{
    public class GameServerTests
    {
        [Test]
        public void FindByLogin_ReturnsExpectedPlayer()
        {
            var server = GameServer.Load("players.csv");
            Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
        }
    }
}