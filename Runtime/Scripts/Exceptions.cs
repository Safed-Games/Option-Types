using System;

namespace SafedGames.UnionTypes
{
    public sealed class AccessingNoneException : Exception
    {
        public AccessingNoneException() : base("Attempting to access value of a None typed Option.") { }

        public AccessingNoneException(string message) : base(message) { }
    }
}
