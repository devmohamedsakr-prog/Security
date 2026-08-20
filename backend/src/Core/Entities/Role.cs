using System;
using System.Collections.Generic;

namespace Backend.Core.Entities
{
    /// <summary>
    /// Role entity for role-based access control (RBAC)
    /// </summary>
    public class Role
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        /// <summary>
        /// System role (cannot be deleted)
        /// </summary>
        public bool IsSystemRole { get; set; }
        
        /// <summary>
        /// Role is active and can be assigned
        /// </summary>
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<Permission> Permissions { get; set; } = new List<Permission>();
        
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
