using System;

namespace Backend.Core.Exceptions
{
    /// <summary>
    /// Exception thrown for security-related errors
    /// </summary>
    public class SecurityException : Exception
    {
        public string? SecurityIssue { get; set; }
        
        public SecuritySeverity Severity { get; set; }
        
        public SecurityException(string message) : base(message)
        {
            Severity = SecuritySeverity.Medium;
        }
        
        public SecurityException(string message, SecuritySeverity severity) : base(message)
        {
            Severity = severity;
        }
        
        public SecurityException(string message, string securityIssue, SecuritySeverity severity) 
            : base(message)
        {
            SecurityIssue = securityIssue;
            Severity = severity;
        }
    }
    
    /// <summary>
    /// Security issue severity levels
    /// </summary>
    public enum SecuritySeverity
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }
}
