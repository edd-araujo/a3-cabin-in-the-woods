namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// Open/closed state of a door, independent of the scene.
    /// </summary>
    public class Door : IInteractable
    {
        public bool IsOpen { get; private set; }

        public string Hint => IsOpen ? "fechar a porta" : "abrir a porta";

        public void Interact()
        {
            IsOpen = !IsOpen;
        }
    }
}
