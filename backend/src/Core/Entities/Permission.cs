using System;
using System.Collections.Generic;

namespace Backend.Core.Entities
{
    /// <summary>
    /// Permission entity for fine-grained access control
    /// </summary>
    public class Permission
    {
        public Guid Id { get; set; }
        
        public string Name { get; set; } = string.Empty;
        
        public string Description { get; set; } = string.Empty;
        
        /// <summary>
        /// Permission resource (e.g., "users", "reports")
        /// </summary>
        public string Resource { get; set; } = string.Empty;
        
        /// <summary>
        /// Permission action (e.g., "read", "write", "delete")
        /// </summary>
        public string Action { get; set; } = string.Empty;
        
        /// <summary>
        /// System permission (cannot be deleted)
        /// </summary>
        public bool IsSystemPermission { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}
