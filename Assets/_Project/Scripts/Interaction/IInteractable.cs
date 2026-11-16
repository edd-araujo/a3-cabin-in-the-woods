namespace CabinInTheWoods.Interaction
{
    /// <summary>
    /// Something the player can use with the Interact key (E): the door, a lamp, the fireplace.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>
        /// What interacting will do right now, in PT-BR, completing "Pressione E para…"
        /// (for example "abrir a porta").
        /// </summary>
        string Hint { get; }

        void Interact();
    }
}
