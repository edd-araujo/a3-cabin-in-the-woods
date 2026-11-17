using CabinInTheWoods.Interaction;
using NUnit.Framework;

namespace CabinInTheWoods.Tests
{
    public class SwitchTests
    {
        [Test]
        public void ANewSwitch_IsOff_AndOffersToTurnOn()
        {
            var lamp = new Switch("ligar a luminária", "desligar a luminária");

            Assert.That(lamp.IsOn, Is.False);
            Assert.That(lamp.Hint, Is.EqualTo("ligar a luminária"));
        }

        [Test]
        public void InteractingWithASwitchThatIsOff_TurnsItOn_AndOffersToTurnOff()
        {
            var fireplace = new Switch("acender a lareira", "apagar a lareira");

            fireplace.Interact();

            Assert.That(fireplace.IsOn, Is.True);
            Assert.That(fireplace.Hint, Is.EqualTo("apagar a lareira"));
        }

        [Test]
        public void InteractingWithASwitchThatIsOn_TurnsItOff_AndOffersToTurnOnAgain()
        {
            var lamp = new Switch("ligar a luminária", "desligar a luminária");
            lamp.Interact();

            lamp.Interact();

            Assert.That(lamp.IsOn, Is.False);
            Assert.That(lamp.Hint, Is.EqualTo("ligar a luminária"));
        }

        [Test]
        public void ASwitchMadeToStartOn_IsOn_AndOffersToTurnOff()
        {
            var fireplace = new Switch("acender a lareira", "apagar a lareira", startsOn: true);

            Assert.That(fireplace.IsOn, Is.True);
            Assert.That(fireplace.Hint, Is.EqualTo("apagar a lareira"));
        }
    }
}
