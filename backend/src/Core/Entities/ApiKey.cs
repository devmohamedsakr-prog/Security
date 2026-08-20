using System;

namespace Backend.Core.Entities
{
    /// <summary>
    /// API Key entity for service-to-service authentication
    /// </summary>
    public class ApiKey
    {
        public Guid Id { get; set; }
        
        public Guid UserId { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// API key hash (salted)
        /// </summary>
        public string KeyHash { get; set; } = string.Empty;
        
        /// <summary>
        /// Key prefix for identification (first 8 chars)
        /// </summary>
        public string Prefix { get; set; } = string.Empty;
        
        /// <summary>
        /// Scope of permissions (comma-separated)
        /// </summary>
        public string Scope { get; set; } = string.Empty;
        
        /// <summary>
        /// Expiry date
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        
        /// <summary>
        /// Last used timestamp
        /// </summary>
        public DateTime? LastUsedAt { get; set; }
        
        /// <summary>
        /// Is the key active
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        /// <summary>
        /// IP addresses allowed to use this key (comma-separated, encrypted)
        /// </summary>
        public string? AllowedIpAddresses { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
    }
}
