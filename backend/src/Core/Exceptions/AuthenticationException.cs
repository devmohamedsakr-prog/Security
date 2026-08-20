using System;

namespace Backend.Core.Exceptions
{
    /// <summary>
    /// Exception thrown during authentication failures
    /// </summary>
    public class AuthenticationException : Exception
    {
        public string? ErrorCode { get; set; }
        
        public AuthenticationException(string message) : base(message)
        {
        }
        
        public AuthenticationException(string message, string errorCode) : base(message)
        {
            ErrorCode = errorCode;
        }
        
        public AuthenticationException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }
}
