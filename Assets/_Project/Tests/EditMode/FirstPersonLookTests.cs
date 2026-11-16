using CabinInTheWoods.Player;
using NUnit.Framework;
using UnityEngine;

namespace CabinInTheWoods.Tests
{
    public class FirstPersonLookTests
    {
        const float Tolerance = 0.001f;

        [Test]
        public void MovingTheMouseRight_TurnsTheBodyRight()
        {
            var look = new FirstPersonLook(sensitivity: 0.1f, maxPitch: 85f);

            look.Apply(new Vector2(900f, 0f)); // 900 px * 0.1 °/px = 90°

            var facing = look.BodyRotation * Vector3.forward;
            Assert.That(facing.x, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(facing.z, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void MovingTheMouseUp_TiltsTheHeadUp()
        {
            var look = new FirstPersonLook(sensitivity: 0.1f, maxPitch: 85f);

            look.Apply(new Vector2(0f, 300f)); // 30° up

            var facing = look.HeadRotation * Vector3.forward;
            Assert.That(facing.y, Is.EqualTo(0.5f).Within(Tolerance)); // sin 30°
            Assert.That(facing.z, Is.GreaterThan(0f));
        }

        [TestCase(1f)]
        [TestCase(-1f)]
        public void TiltingTheHeadPastTheLimit_StopsAtTheLimit(float direction)
        {
            var look = new FirstPersonLook(sensitivity: 0.1f, maxPitch: 60f);

            look.Apply(new Vector2(0f, direction * 5000f)); // far past 60°
            look.Apply(new Vector2(0f, -direction * 100f)); // then back 10°

            var facing = look.HeadRotation * Vector3.forward;
            Assert.That(facing.y, Is.EqualTo(direction * 0.766f).Within(Tolerance)); // sin 50°
            Assert.That(facing.z, Is.GreaterThan(0f));
        }
    }
}
