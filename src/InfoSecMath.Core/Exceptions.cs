using System;

namespace InfoSecMath.Core
{
    public class NotPrimeException : Exception
    {
        public NotPrimeException() : base("Both factors must be prime numbers") { }
        public NotPrimeException(string message) : base(message) { }
        public NotPrimeException(string message, Exception inner) : base(message, inner) { }
    }

    public class NotPositiveException : Exception
    {
        public NotPositiveException() : base("All key parameters must be positive") { }
        public NotPositiveException(string message) : base(message) { }
        public NotPositiveException(string message, Exception inner) : base(message, inner) { }
    }

    public class RsaKeyTooSmallException : Exception
    {
        public RsaKeyTooSmallException() { }
        public RsaKeyTooSmallException(string message) : base(message) { }
        public RsaKeyTooSmallException(string message, Exception inner) : base(message, inner) { }
    }
}
