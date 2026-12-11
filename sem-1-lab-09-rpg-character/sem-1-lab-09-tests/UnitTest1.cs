using NUnit.Framework;
using sem_1_lab_09_rpg_character;

namespace sem_1_lab_09_tests
{
    public class CharacterTests
    {
        [Test]
        public void TakeDamage_DoesNotMakeHealthNegative()
        {
            var character = new Character("Mage", "Mage", 100, 1, 0, 50, 12, 5);
            character.TakeDamage(150);
            Assert.That(character.Health, Is.EqualTo(0));
        }
    }
}