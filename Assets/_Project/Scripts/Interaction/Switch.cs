namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// On/off state of something the player switches, such as a lamp or the fireplace,
    /// independent of the scene.
    /// </summary>
    public class Switch : IInteractable
    {
        readonly string turnOnHint;
        readonly string turnOffHint;

        /// <param name="turnOnHint">Hint while off, for example "ligar a luminária".</param>
        /// <param name="turnOffHint">Hint while on, for example "desligar a luminária".</param>
        /// <param name="startsOn">Whether it starts on; otherwise it starts off.</param>
        public Switch(string turnOnHint, string turnOffHint, bool startsOn = false)
        {
            this.turnOnHint = turnOnHint;
            this.turnOffHint = turnOffHint;
            IsOn = startsOn;
        }

        public bool IsOn { get; private set; }

        public string Hint => IsOn ? turnOffHint : turnOnHint;

        public void Interact()
        {
            IsOn = !IsOn;
        }
    }
}
