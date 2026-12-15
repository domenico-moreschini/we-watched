using System;

namespace WeWatched.Exceptions
{
    [Serializable]
    public class DependentClassCallDuringUnitTestException : Exception
    {
        public DependentClassCallDuringUnitTestException(string message) 
            : base(message) { }
    }
}