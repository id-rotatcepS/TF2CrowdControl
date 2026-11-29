namespace EffectSystem
{
    /// <summary>
    /// Attempting to set the status for the Effect is not possible right now.
    /// </summary>
    [Serializable]
    public class CannotStatusEffectException : Exception
    {
        public CannotStatusEffectException()
        {
        }

        public CannotStatusEffectException(string? message) : base(message)
        {
        }

        public CannotStatusEffectException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }


}