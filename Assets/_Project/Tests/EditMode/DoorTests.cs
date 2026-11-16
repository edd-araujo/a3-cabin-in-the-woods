using CabinInTheWoods.Interaction;
using NUnit.Framework;

namespace CabinInTheWoods.Tests
{
    public class DoorTests
    {
        [Test]
        public void ANewDoor_IsClosed_AndOffersToOpen()
        {
            var door = new Door();

            Assert.That(door.IsOpen, Is.False);
            Assert.That(door.Hint, Is.EqualTo("abrir a porta"));
        }

        [Test]
        public void InteractingWithAClosedDoor_OpensIt_AndOffersToClose()
        {
            var door = new Door();

            door.Interact();

            Assert.That(door.IsOpen, Is.True);
            Assert.That(door.Hint, Is.EqualTo("fechar a porta"));
        }

        [Test]
        public void InteractingWithAnOpenDoor_ClosesIt_AndOffersToOpenAgain()
        {
            var door = new Door();
            door.Interact();

            door.Interact();

            Assert.That(door.IsOpen, Is.False);
            Assert.That(door.Hint, Is.EqualTo("abrir a porta"));
        }
    }
}
