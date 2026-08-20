using System;

namespace Backend.Core.Entities
{
    /// <summary>
    /// Join entity for User-Role relationship (many-to-many)
    /// </summary>
    public class UserRole
    {
        public Guid Id { get; set; }
        
        public Guid UserId { get; set; }
        
        public Guid RoleId { get; set; }
        
        /// <summary>
        /// When the role assignment expires
        /// </summary>
        public DateTime? ExpiresAt { get; set; }
        
        public DateTime AssignedAt { get; set; }
        
        // Navigation properties
        public User? User { get; set; }
        
        public Role? Role { get; set; }
    }
}
