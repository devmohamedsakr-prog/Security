using System;

namespace Backend.Core.Exceptions
{
    /// <summary>
    /// Exception thrown when user lacks required permissions
    /// </summary>
    public class AuthorizationException : Exception
    {
        public string? RequiredPermission { get; set; }
        
        public string? ResourceId { get; set; }
        
        public AuthorizationException(string message) : base(message)
        {
        }
        
        public AuthorizationException(string message, string requiredPermission) : base(message)
        {
            RequiredPermission = requiredPermission;
        }
        
        public AuthorizationException(string message, string requiredPermission, string resourceId) 
            : base(message)
        {
            RequiredPermission = requiredPermission;
            ResourceId = resourceId;
        }
    }
}
