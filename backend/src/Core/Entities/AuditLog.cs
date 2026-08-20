using System;

namespace Backend.Core.Entities
{
    /// <summary>
    /// Audit log for tracking all security-related actions
    /// </summary>
    public class AuditLog
    {
        public Guid Id { get; set; }
        
        public Guid UserId { get; set; }
        
        public string Action { get; set; } = string.Empty;
        
        public string Resource { get; set; } = string.Empty;
        
        public string Details { get; set; } = string.Empty;
        
        public string? OldValue { get; set; }
        
        public string? NewValue { get; set; }
        
        /// <summary>
        /// HTTP status code
        /// </summary>
        public int? StatusCode { get; set; }
        
        /// <summary>
        /// User's IP address
        /// </summary>
        public string? IpAddress { get; set; }
        
        /// <summary>
        /// User agent / browser info
        /// </summary>
        public string? UserAgent { get; set; }
        
        /// <summary>
        /// Success status
        /// </summary>
        public bool IsSuccess { get; set; }
        
        /// <summary>
        /// Error message if failed
        /// </summary>
        public string? ErrorMessage { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
    }
}
