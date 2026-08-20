using System;
using System.Collections.Generic;

namespace Backend.Core.Entities
{
    /// <summary>
    /// User entity representing an application user with security properties
    /// </summary>
    public class User
    {
        public Guid Id { get; set; }
        
        public string Username { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        
        /// <summary>
        /// Encrypted password hash (Argon2)
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;
        
        public string? FirstName { get; set; }
        
        public string? LastName { get; set; }
        
        /// <summary>
        /// Account status (Active, Suspended, Locked, Deleted)
        /// </summary>
        public UserStatus Status { get; set; } = UserStatus.Active;
        
        /// <summary>
        /// Two-factor authentication enabled
        /// </summary>
        public bool IsMfaEnabled { get; set; }
        
        /// <summary>
        /// TOTP secret for authenticator apps (encrypted)
        /// </summary>
        public string? MfaSecret { get; set; }
        
        /// <summary>
        /// Phone number for SMS 2FA (encrypted)
        /// </summary>
        public string? PhoneNumber { get; set; }
        
        public bool IsPhoneNumberVerified { get; set; }
        
        /// <summary>
        /// Email verification status
        /// </summary>
        public bool IsEmailVerified { get; set; }
        
        /// <summary>
        /// Last login timestamp
        /// </summary>
        public DateTime? LastLoginAt { get; set; }
        
        /// <summary>
        /// Last password change date
        /// </summary>
        public DateTime? LastPasswordChangedAt { get; set; }
        
        /// <summary>
        /// Account locked until timestamp (for failed login attempts)
        /// </summary>
        public DateTime? LockedUntil { get; set; }
        
        /// <summary>
        /// Failed login attempts counter
        /// </summary>
        public int FailedLoginAttempts { get; set; }
        
        /// <summary>
        /// Password expiry date
        /// </summary>
        public DateTime? PasswordExpiresAt { get; set; }
        
        /// <summary>
        /// Session tokens (for invalidating all sessions)
        /// </summary>
        public string? SessionTokenHash { get; set; }
        
        /// <summary>
        /// IP address whitelist (comma-separated, encrypted)
        /// </summary>
        public string? AllowedIpAddresses { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public DateTime UpdatedAt { get; set; }
        
        public DateTime? DeletedAt { get; set; }
        
        // Navigation properties
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        
        public ICollection<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
    }
    
    /// <summary>
    /// User status enumeration
    /// </summary>
    public enum UserStatus
    {
        Active = 1,
        Inactive = 2,
        Suspended = 3,
        Locked = 4,
        Deleted = 5,
        PendingVerification = 6
    }
}
