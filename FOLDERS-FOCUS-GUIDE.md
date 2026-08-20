# Folders Focus Guide - Deep Implementation Details

**Purpose**: Comprehensive guide explaining each folder, its security focus points, and inner implementation details.

---

## 📂 Table of Contents

1. [Backend Folder](#backend-folder)
2. [Frontend Folders](#frontend-folders)
3. [Database Folder](#database-folder)
4. [Shared Folder](#shared-folder)
5. [Infrastructure Folder](#infrastructure-folder)
6. [Docs Folder](#docs-folder)
7. [CI/CD Workflows](#cicd-workflows)

---

## BACKEND FOLDER

### 📍 Location: `/backend`

### 🎯 Purpose
Enterprise-grade .NET 8 backend API with security-first architecture implementing:
- Secure authentication & authorization
- Zero-trust architecture
- Comprehensive audit logging
- OWASP Top 10 protections
- Multi-framework API support

### 📁 Structure with Focus Points

```
backend/
├── src/
│   ├── Core/                          [CORE DOMAIN LAYER]
│   │   ├── Entities/                  → Domain models (User, Role, Permission, etc)
│   │   ├── Enums/                     → Status enumerations
│   │   ├── Exceptions/                → Custom security exceptions
│   │   └── Interfaces/                → Service contracts
│   │
│   ├── Features/                      [FEATURE MODULES - CQRS Pattern]
│   │   ├── Authentication/            → Login, Register, MFA, Logout
│   │   ├── Authorization/             → Role assignment, permissions
│   │   ├── Users/                     → User management CRUD
│   │   ├── Roles/                     → Role management CRUD
│   │   ├── Permissions/               → Permission management CRUD
│   │   ├── ApiKeys/                   → API key lifecycle
│   │   ├── AuditLogs/                 → Audit trail queries
│   │   └── Reports/                   → Compliance & security reports
│   │
│   ├── Security/                      [SECURITY LAYER]
│   │   ├── Authentication/            → JWT, OAuth, Token management
│   │   ├── Authorization/             → Claims, Policies, RBAC
│   │   ├── Encryption/                → AES, RSA, Key management
│   │   ├── Validation/                → Input validation, sanitization
│   │   ├── RateLimiting/              → DDoS protection
│   │   └── CsrfProtection/            → CSRF token generation/validation
│   │
│   ├── Infrastructure/                [DATA & SYSTEM LAYER]
│   │   ├── Persistence/               → EF Core contexts, repositories
│   │   ├── Logging/                   → Serilog, security event logging
│   │   ├── Caching/                   → Redis, memory cache
│   │   ├── Configuration/             → Settings, secrets
│   │   └── ExternalServices/          → Email, SMS, OAuth providers
│   │
│   ├── Middleware/                    [REQUEST PIPELINE]
│   │   ├── ExceptionHandlingMiddleware
│   │   ├── SecurityHeadersMiddleware
│   │   ├── RequestValidationMiddleware
│   │   ├── RateLimitingMiddleware
│   │   ├── AuditLoggingMiddleware
│   │   └── AuthenticationMiddleware
│   │
│   ├── Dto/                           [DATA TRANSFER OBJECTS]
│   │   ├── Auth/                      → Login, Register, Token DTOs
│   │   ├── User/                      → User request/response DTOs
│   │   ├── Authorization/             → Role, Permission DTOs
│   │   └── Common/                    → Pagination, Error DTOs
│   │
│   ├── Validators/                    [FLUENT VALIDATION]
│   │   ├── UserDtoValidator
│   │   ├── LoginRequestValidator
│   │   ├── PasswordValidator
│   │   └── PermissionValidator
│   │
│   ├── Mappers/                       [AUTOMAPPER PROFILES]
│   │   ├── UserProfile
│   │   ├── RoleProfile
│   │   ├── PermissionProfile
│   │   └── MappingConfiguration
│   │
│   ├── Extensions/                    [EXTENSION METHODS]
│   │   ├── ServiceCollectionExtensions
│   │   ├── ApplicationBuilderExtensions
│   │   └── ClaimsPrincipalExtensions
│   │
│   └── Program.cs                     → Application entry point
│
├── tests/
│   ├── Unit/                          → Unit tests (MSAT, Moq)
│   ├── Integration/                   → Integration tests
│   └── Security/                      → Security-specific tests
│
├── appsettings.json                   → Base configuration
├── appsettings.production.json        → Production config
├── backend.csproj                     → Project file
├── Dockerfile                         → Container image
└── README.md                          → Backend documentation
```

### 🔐 Security Focus Points by Folder

#### **Core/Entities**
**Focus**: Domain-driven security model design

**Key Security Features**:
- User entity with MFA support, account lockout, password expiry
- Role entity with permission association
- Permission entity for fine-grained access control
- ApiKey entity for service authentication
- AuditLog entity for compliance tracking
- UserRole join table for flexible assignment

**Implementation Details**:
```csharp
// User entity includes:
- PasswordHash (never plain text, Argon2)
- MfaSecret (encrypted TOTP)
- FailedLoginAttempts (lockout tracking)
- LastPasswordChangedAt (expiry policy)
- IpAddressWhitelist (location-based security)
- SessionTokenHash (session invalidation)
```

**Why This Matters**:
- Entities define security boundary
- Prevent SQL injection (parameterized EF Core)
- Enable audit trail (AuditLog entity)
- Support zero-trust (IP whitelist, session tracking)

---

#### **Core/Exceptions**
**Focus**: Security-aware error handling

**Key Security Features**:
- `AuthenticationException` - Login failures (no info leakage)
- `AuthorizationException` - Permission denied tracking
- `ValidationException` - Input error details
- `SecurityException` - Severity levels (Critical, High, Medium, Low)

**Implementation Details**:
```csharp
// Never expose: "User not found" 
// Instead: "Invalid credentials"
// Log actual error internally for audit trail
```

**Why This Matters**:
- Prevent user enumeration attacks
- No stack trace exposure to clients
- Proper security event logging
- Compliance with GDPR (no sensitive data leakage)

---

#### **Features/Authentication**
**Focus**: Secure credential management & MFA

**Security Implementations**:
- Argon2 password hashing (not BCrypt)
- TOTP support (Google Authenticator)
- SMS 2FA integration
- Email verification
- Passwordless authentication (FIDO2)
- Token rotation on refresh
- Session timeout enforcement

**Commands to Implement**:
```
RegisterUserCommand         → Validate, hash, audit
LoginCommand               → Rate limit, attempt tracking, MFA
RefreshTokenCommand        → Rotate tokens, validate refresh
LogoutCommand              → Invalidate tokens, clean sessions
EnableMfaCommand           → Generate secrets, send verification
VerifyMfaCommand           → Validate TOTP code, enable MFA
```

**Security Checks**:
- ✓ Prevent timing attacks (constant-time comparison)
- ✓ Log failed attempts (DDoS detection)
- ✓ Enforce password policy (min 12 chars, complexity)
- ✓ MFA mandatory for admins
- ✓ Account lockout after 5 failed attempts

---

#### **Features/Authorization**
**Focus**: Fine-grained access control

**Security Implementations**:
- Role-based access control (RBAC)
- Attribute-based access control (ABAC)
- Claims-based authorization
- Resource-level permissions
- Scope-based API access

**Queries to Implement**:
```
GetUserRolesQuery              → List user roles (cached)
GetRolePermissionsQuery        → Permission set (cached)
CheckPermissionQuery           → Authorization decision
GetAccessControlListQuery      → Resource-level ACL
```

**Security Patterns**:
- Resource ownership validation
- Prevent privilege escalation
- Audit permission changes
- Cache authorization decisions (with TTL)

---

#### **Security/Authentication**
**Focus**: Token & session lifecycle management

**Key Components**:
- `JwtTokenProvider.cs` - Token generation with claims
- `TokenRefreshService.cs` - Refresh logic with rotation
- `TokenBlacklistService.cs` - Logout invalidation
- `SessionManager.cs` - Session lifecycle
- `MfaService.cs` - MFA delivery (SMS, Email, TOTP)
- `PasswordHasher.cs` - Secure hashing

**Implementation Details**:
```
Token Lifecycle:
  1. Generate JWT (15 min expiry, HS256 signature)
  2. Issue refresh token (7 days, HttpOnly cookie)
  3. Client uses JWT for API calls
  4. Refresh token → new JWT pair (rotation)
  5. Logout → add to blacklist (Redis, 1 day TTL)
  6. Session expires → force re-login
```

**Security Guarantees**:
- ✓ JWT signed (cannot be forged)
- ✓ Refresh in HttpOnly cookie (XSS safe)
- ✓ Token rotation (prevent token reuse)
- ✓ Blacklist on logout (prevent use after logout)

---

#### **Security/Authorization**
**Focus**: Permission validation & ACL enforcement

**Key Components**:
- `RoleBasedAuthorizationHandler.cs` - RBAC policy
- `PermissionValidator.cs` - Fine-grained checks
- `AccessControlListService.cs` - Resource-level ACL

**Authorization Decision Tree**:
```
User Request
  ↓
Is user authenticated? → NO → 401 Unauthorized
  ↓ YES
Does user have required role? → NO → 403 Forbidden
  ↓ YES
Does role have permission? → NO → 403 Forbidden
  ↓ YES
Is resource accessible to user? → NO → 403 Forbidden
  ↓ YES
Grant access & audit
```

---

#### **Security/Encryption**
**Focus**: Data protection at rest & in transit

**Key Components**:
- `AesEncryptionService.cs` - AES-256 for PII
- `RsaEncryptionService.cs` - RSA for key wrapping
- `KeyManagementService.cs` - Key rotation, storage
- `HashingService.cs` - HMAC for verification

**Encryption Strategy**:
```
Sensitive Fields:
  - User.PhoneNumber → AES-256 encrypted
  - User.MfaSecret → AES-256 encrypted
  - ApiKey.AllowedIpAddresses → AES-256 encrypted
  - User.AllowedIpAddresses → AES-256 encrypted

Keys Storage:
  - Development: DPAPI (local)
  - Production: Azure Key Vault / AWS Secrets Manager

Key Rotation:
  - Every 90 days
  - Old keys kept for decryption
  - New key used for encryption
```

---

#### **Security/Validation**
**Focus**: Input sanitization & injection prevention

**Key Components**:
- `InputValidator.cs` - General validation
- `PasswordValidator.cs` - Password policy
- `SqlInjectionDetector.cs` - Pattern detection

**Validation Strategy**:
```
All Input:
  1. Validate format (regex, length, type)
  2. Sanitize (remove dangerous chars)
  3. Parameterized queries (EF Core)
  4. Log suspicious patterns

Password Validation:
  - Minimum 12 characters
  - Uppercase + lowercase + numbers + special chars
  - Not in breach database (haveibeenpwned API)
  - Compare to weak password list

Email Validation:
  - RFC 5322 compliance
  - DNS MX record verification
  - Confirmation email sent
```

---

#### **Security/RateLimiting**
**Focus**: DDoS & brute force protection

**Key Components**:
- `RateLimitingService.cs` - Rate limit orchestration
- `IpBasedRateLimiter.cs` - Per-IP limits
- `UserBasedRateLimiter.cs` - Per-user limits

**Rate Limit Rules**:
```
Global:
  - 100 requests/15 minutes (authenticated)
  - 20 requests/15 minutes (unauthenticated)

Login Endpoint:
  - 5 attempts/15 minutes per IP
  - 10 attempts/hour per user

API Endpoint:
  - 1000 requests/hour (per user)
  - 500 requests/hour (anonymous)
```

---

#### **Infrastructure/Persistence**
**Focus**: Secure data access layer

**Key Components**:
- `ApplicationDbContext.cs` - Main data context
- `UserRepository.cs` - User data access
- `AuditDbContext.cs` - Audit log context (separate DB)
- Database migrations (EF Core)

**Security Patterns**:
- Parameterized queries (EF Core automatic)
- Shadow properties for audit (CreatedAt, UpdatedAt, DeletedAt)
- Query filters for soft delete
- Transaction management for consistency

**Example - Secure Query**:
```csharp
// ✓ SAFE - Parameterized (EF Core)
var user = await _context.Users
  .Where(u => u.Email == email)
  .FirstOrDefaultAsync();

// ✗ DANGEROUS - String concatenation
var user = await _context.Users
  .FromSqlInterpolated($"SELECT * FROM Users WHERE Email = '{email}'");
```

---

#### **Infrastructure/Logging**
**Focus**: Audit trail & security event tracking

**Key Components**:
- `SecurityLogger.cs` - Security event logging
- `AuditLogger.cs` - Audit trail creation
- `PerformanceLogger.cs` - Performance monitoring
- Serilog enrichment (Machine, Thread, Timestamps)

**Security Events to Log**:
```
Authentication:
  - Login attempts (success/failure)
  - MFA enabled/disabled
  - Password changed
  - Account locked

Authorization:
  - Permission denied (with context)
  - Role assignment/removal
  - Admin actions

Data Access:
  - Sensitive data accessed
  - Report generated
  - Export/download

System:
  - Configuration changes
  - Error rates spike
  - Failed dependency calls
```

**Log Format (JSON)**:
```json
{
  "Timestamp": "2026-08-21T10:30:00Z",
  "Level": "Information",
  "Event": "UserLoggedIn",
  "UserId": "guid",
  "IpAddress": "192.168.1.1",
  "UserAgent": "Mozilla/5.0...",
  "StatusCode": 200,
  "Duration": "145ms",
  "Properties": { "MfaVerified": true }
}
```

---

#### **Infrastructure/Caching**
**Focus**: Performance with security

**Strategy**:
- Cache authorization decisions (5 min TTL)
- Cache role permissions (5 min TTL)
- Invalidate on role/permission change
- Use Redis for distributed cache

**Security Consideration**:
- Never cache sensitive data (passwords, tokens)
- Cache only authorization results
- Use cache keys that include user context
- Implement cache key versioning for updates

---

#### **Middleware**
**Focus**: Request pipeline security

**Execution Order**:
```
1. ExceptionHandlingMiddleware      → Catch all errors
2. SecurityHeadersMiddleware        → Add security headers
3. RequestValidationMiddleware      → Validate request
4. RateLimitingMiddleware          → Check rate limits
5. AuthenticationMiddleware        → Verify JWT
6. Authorization                   → Check permissions (built-in)
7. Business Logic
8. Response logging                → Audit trail
```

**Key Security Headers Added**:
```
Strict-Transport-Security: max-age=31536000; includeSubDomains
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Content-Security-Policy: default-src 'self'
Referrer-Policy: strict-origin-when-cross-origin
```

---

### 📋 Implementation Checklist

**Phase 1: Foundation**
- [ ] Create all entity models
- [ ] Define exceptions
- [ ] Setup DbContext with migrations
- [ ] Create repositories

**Phase 2: Security Layer**
- [ ] Implement authentication service
- [ ] Implement authorization handler
- [ ] Implement encryption service
- [ ] Implement validation service
- [ ] Implement rate limiting
- [ ] Implement CSRF protection

**Phase 3: Features**
- [ ] Authentication endpoints (Register, Login, MFA)
- [ ] User management endpoints
- [ ] Role management endpoints
- [ ] Permission management endpoints
- [ ] API key management endpoints

**Phase 4: Middleware & Logging**
- [ ] All middleware components
- [ ] Security logging
- [ ] Audit trail
- [ ] Performance monitoring

**Phase 5: Testing & Hardening**
- [ ] Unit tests (80% coverage minimum)
- [ ] Integration tests
- [ ] Security tests (injection, XSS, etc)
- [ ] Performance tests
- [ ] Load testing

---

---

## FRONTEND FOLDERS

### 📍 Location: `/frontend`

### 🎯 Purpose
Multiple frontend implementations (Angular, React, Next.js) with:
- Secure authentication flows
- Protected route systems
- Secure state management
- API request security
- XSS/CSRF prevention
- Secure storage patterns

---

### FRONTEND/ANGULAR - Angular 18 SPA

#### 📁 Structure with Focus

```
frontend/angular/src/
├── app/
│   ├── core/                         [CORE SERVICES & GUARDS]
│   │   ├── guards/
│   │   │   ├── auth.guard.ts         → Block unauthenticated access
│   │   │   ├── role.guard.ts         → Check user roles
│   │   │   ├── permission.guard.ts   → Check permissions
│   │   │   └── unsaved-changes.guard.ts
│   │   │
│   │   ├── interceptors/
│   │   │   ├── auth.interceptor.ts   → Add JWT to requests
│   │   │   ├── error.interceptor.ts  → Handle 401/403
│   │   │   ├── security.interceptor.ts → Add CSRF tokens
│   │   │   └── logging.interceptor.ts → Request/response logging
│   │   │
│   │   ├── services/
│   │   │   ├── auth.service.ts       → Authentication logic
│   │   │   ├── security.service.ts   → Security utilities
│   │   │   ├── token.service.ts      → Token management
│   │   │   └── permission.service.ts → Permission checking
│   │   │
│   │   └── models/
│   │       ├── user.model.ts
│   │       ├── auth.model.ts
│   │       └── permission.model.ts
│   │
│   ├── shared/                       [SHARED COMPONENTS]
│   │   ├── components/
│   │   │   ├── permission-gate.component.ts → Conditional rendering
│   │   │   ├── error-display.component.ts
│   │   │   └── loading.component.ts
│   │   │
│   │   ├── pipes/
│   │   │   ├── safe.pipe.ts          → Sanitize HTML
│   │   │   ├── mask-data.pipe.ts     → Mask PII in templates
│   │   │   └── decrypt.pipe.ts       → Display encrypted data
│   │   │
│   │   ├── directives/
│   │   │   ├── has-permission.directive.ts
│   │   │   ├── has-role.directive.ts
│   │   │   └── highlight-error.directive.ts
│   │   │
│   │   └── shared.module.ts
│   │
│   ├── features/                     [FEATURE MODULES]
│   │   ├── auth/
│   │   │   ├── pages/
│   │   │   │   ├── login.component.ts
│   │   │   │   ├── register.component.ts
│   │   │   │   └── mfa.component.ts
│   │   │   └── auth-routing.module.ts
│   │   │
│   │   ├── dashboard/
│   │   ├── users/
│   │   ├── admin/
│   │   └── audit/
│   │
│   ├── store/                        [NGRX STATE MANAGEMENT]
│   │   ├── auth/
│   │   │   ├── auth.actions.ts
│   │   │   ├── auth.reducer.ts
│   │   │   ├── auth.effects.ts
│   │   │   └── auth.facade.ts
│   │   │
│   │   ├── user/
│   │   └── security/
│   │
│   └── app-routing.module.ts
│
├── assets/
│   └── styles/
│       ├── variables.scss
│       ├── mixins.scss
│       └── global.scss
│
└── environments/
    ├── environment.ts
    └── environment.production.ts
```

#### 🔐 Security Focus Points

**auth.guard.ts**:
```typescript
// Prevents unauthenticated access to protected routes
canActivate(): boolean {
  if (!this.authService.isAuthenticated()) {
    this.router.navigate(['/auth/login']);
    return false;
  }
  return true;
}
```

**role.guard.ts**:
```typescript
// Checks if user has required role
canActivate(route: ActivatedRouteSnapshot): boolean {
  const requiredRole = route.data['requiredRole'];
  if (!this.authService.hasRole(requiredRole)) {
    this.router.navigate(['/unauthorized']);
    return false;
  }
  return true;
}
```

**auth.interceptor.ts**:
```typescript
// Adds JWT token to all outgoing requests
intercept(req, next): Observable<HttpEvent<any>> {
  const token = this.tokenService.getAccessToken();
  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }
  return next.handle(req);
}
```

**error.interceptor.ts**:
```typescript
// Handles 401 (unauthorized) - refresh or re-login
if (error.status === 401) {
  return this.authService.refreshToken().pipe(
    switchMap(() => next.handle(this.attachToken(req))),
    catchError(() => this.handleLogout())
  );
}
```

**safe.pipe.ts**:
```typescript
// Sanitizes HTML to prevent XSS
transform(html: string): SafeHtml {
  return this.sanitizer.sanitize(SecurityContext.HTML, html);
}
```

**auth.store (NgRx)**:
```
Auth State:
  - isAuthenticated: boolean
  - user: UserModel
  - permissions: string[]
  - roles: string[]
  - loading: boolean
  - error: string | null

Actions:
  - LoginAction
  - LoginSuccessAction
  - LoginFailureAction
  - LogoutAction
  - RefreshTokenAction
  
Effects:
  - Login$ → Call API → Navigate to dashboard
  - Logout$ → Call API → Clear token → Navigate to login
  - Refresh$ → Call API → Update token
```

---

### FRONTEND/REACT - React 18 SPA

#### 📁 Structure with Focus

```
frontend/react/src/
├── components/
│   ├── common/
│   │   ├── ProtectedRoute.tsx         → Conditional rendering
│   │   ├── AuthProvider.tsx           → Context provider
│   │   └── PermissionGate.tsx         → Permission wrapper
│   │
│   ├── auth/
│   │   ├── LoginForm.tsx
│   │   ├── RegisterForm.tsx
│   │   └── MfaForm.tsx
│   │
│   └── error/
│       ├── ErrorBoundary.tsx          → Catch React errors
│       └── ErrorFallback.tsx
│
├── hooks/
│   ├── useAuth.ts                     → Auth state & methods
│   ├── usePermissions.ts              → Check permissions
│   ├── useTokenRefresh.ts             → Token refresh logic
│   └── useSecureStorage.ts            → Secure localStorage
│
├── services/
│   ├── authService.ts                 → API calls for auth
│   ├── tokenService.ts                → Token management
│   ├── encryptionService.ts           → Client-side encryption
│   └── apiService.ts                  → Axios instance with interceptors
│
├── store/
│   ├── auth/
│   │   ├── authSlice.ts               → Redux slice
│   │   ├── authThunks.ts              → Async actions
│   │   └── authSelectors.ts           → Selectors
│   │
│   ├── security/
│   └── store.ts                       → Redux config
│
├── types/
│   ├── auth.types.ts
│   ├── user.types.ts
│   └── api.types.ts
│
└── utils/
    ├── cryptoUtils.ts
    ├── validationUtils.ts
    └── storageUtils.ts
```

#### 🔐 Security Focus Points

**useAuth.ts Hook**:
```typescript
// Manages authentication state and provides methods
const useAuth = () => {
  const { auth } = useSelector(selectAuth);
  const dispatch = useDispatch();
  
  return {
    isAuthenticated: !!auth.token,
    user: auth.user,
    login: (credentials) => dispatch(loginThunk(credentials)),
    logout: () => dispatch(logoutThunk()),
    refreshToken: () => dispatch(refreshTokenThunk())
  };
};
```

**ProtectedRoute.tsx**:
```typescript
// Prevents unauthenticated access
const ProtectedRoute = ({ children, requiredRole }) => {
  const { isAuthenticated, user } = useAuth();
  
  if (!isAuthenticated) {
    return <Navigate to="/login" />;
  }
  
  if (requiredRole && !user.roles.includes(requiredRole)) {
    return <Navigate to="/unauthorized" />;
  }
  
  return children;
};
```

**apiService.ts with Axios Interceptors**:
```typescript
// Setup: Add token to requests, handle refresh on 401
const api = axios.create({
  baseURL: process.env.VITE_API_URL
});

api.interceptors.request.use((config) => {
  const token = tokenService.getAccessToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      return refreshAndRetry(error.config);
    }
  }
);
```

**AuthProvider.tsx (Context)**:
```typescript
// Central auth state management
export const AuthContext = createContext();

export const AuthProvider = ({ children }) => {
  const [auth, setAuth] = useState(null);
  
  const login = async (credentials) => {
    const response = await authService.login(credentials);
    tokenService.setTokens(response);
    setAuth(response.user);
  };
  
  return (
    <AuthContext.Provider value={{ auth, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
};
```

**Token Storage Strategy**:
```
Access Token:
  - Short-lived (15 minutes)
  - Stored in memory (safe from XSS)
  - Sent in Authorization header

Refresh Token:
  - Long-lived (7 days)
  - Stored in HttpOnly cookie (safe from XSS)
  - Never accessible to JavaScript
  - Automatic refresh on 401
```

---

### FRONTEND/NEXTJS - Next.js 14 SSR/SSG

#### 📁 Structure with Focus

```
frontend/nextjs/src/app/
├── api/                              [API ROUTES - BACKEND]
│   ├── auth/
│   │   ├── login/route.ts            → Serverless login endpoint
│   │   ├── logout/route.ts
│   │   ├── refresh/route.ts
│   │   └── mfa/route.ts
│   │
│   ├── users/route.ts
│   └── admin/route.ts
│
├── (auth)/                           [PUBLIC ROUTES GROUP]
│   ├── layout.tsx
│   ├── page.tsx
│   ├── login/page.tsx
│   ├── register/page.tsx
│   └── mfa/page.tsx
│
├── (dashboard)/                      [PROTECTED ROUTES GROUP]
│   ├── layout.tsx                    → Layout with ProtectedLayout
│   ├── page.tsx                      → Dashboard home
│   ├── profile/page.tsx
│   ├── users/page.tsx
│   ├── admin/page.tsx
│   └── audit/page.tsx
│
├── middleware.ts                     [REQUEST MIDDLEWARE]
├── layout.tsx                        [ROOT LAYOUT]
├── page.tsx                          [HOME PAGE]
└── globals.css
```

#### 🔐 Security Focus Points

**middleware.ts - Protect Routes at Edge**:
```typescript
// Runs before request reaches page
export function middleware(request: NextRequest) {
  const token = request.cookies.get('accessToken')?.value;
  const pathname = request.nextUrl.pathname;
  
  // Protect /dashboard routes
  if (pathname.startsWith('/dashboard')) {
    if (!token) {
      return NextResponse.redirect(new URL('/login', request.url));
    }
  }
  
  return NextResponse.next();
}

export const config = {
  matcher: ['/dashboard/:path*', '/admin/:path*']
};
```

**api/auth/login/route.ts - Server-Side Auth**:
```typescript
// Server-side authentication (secure)
export async function POST(request: NextRequest) {
  const { email, password } = await request.json();
  
  // Validate input
  if (!email || !password) {
    return NextResponse.json({ error: 'Invalid' }, { status: 400 });
  }
  
  // Call backend API
  const response = await fetch(`${process.env.BACKEND_URL}/auth/login`, {
    method: 'POST',
    body: JSON.stringify({ email, password })
  });
  
  if (!response.ok) {
    return NextResponse.json({ error: 'Invalid credentials' }, { status: 401 });
  }
  
  const { accessToken, refreshToken } = await response.json();
  
  // Set HttpOnly cookie (server-side only)
  const res = NextResponse.json({ success: true });
  res.cookies.set('accessToken', accessToken, { httpOnly: true });
  res.cookies.set('refreshToken', refreshToken, { httpOnly: true });
  return res;
}
```

**(dashboard)/layout.tsx - Protected Layout**:
```typescript
// Server-side verification
export default async function DashboardLayout({ children }) {
  const session = await getSession();
  
  if (!session) {
    redirect('/login');
  }
  
  return (
    <div>
      <Header user={session.user} />
      <Sidebar permissions={session.permissions} />
      <main>{children}</main>
    </div>
  );
}
```

**lib/auth.ts - Server-Side Auth Logic**:
```typescript
// Server-side session management
export async function getSession() {
  const { cookies } = await import('next/headers');
  const token = (await cookies()).get('accessToken')?.value;
  
  if (!token) return null;
  
  try {
    const decoded = jwt.verify(token, process.env.JWT_SECRET);
    return {
      user: decoded.sub,
      permissions: decoded.permissions,
      roles: decoded.roles
    };
  } catch {
    return null;
  }
}
```

**Security Advantages**:
- ✓ Session on server (cannot be accessed by client)
- ✓ Tokens in HttpOnly cookies (XSS safe)
- ✓ Authentication checks at middleware level
- ✓ SSR renders with user context
- ✓ Environment variables isolated server-side

---

---

## DATABASE FOLDER

### 📍 Location: `/database`

### 🎯 Purpose
Database schemas, migrations, seed data, and security procedures

```
database/
├── schemas/                          [SQL SCHEMAS]
│   ├── 001_identity.sql              → Users, Roles, UserRoles
│   ├── 002_authorization.sql         → Permissions, RolePermissions
│   ├── 003_audit.sql                 → AuditLogs, SecurityEvents
│   ├── 004_api_keys.sql              → ApiKeys, ApiKeyLogs
│   └── 005_security.sql              → Encryption keys, Settings
│
├── migrations/                       [EF CORE MIGRATIONS]
│   ├── 001_InitialCreate.cs
│   ├── 002_AddSecurityTables.cs
│   ├── 003_AddAuditColumns.cs
│   ├── 004_AddEncryptionColumns.cs
│   └── migration.runner.ts
│
├── seeds/                            [SEED DATA]
│   ├── roles.sql
│   ├── permissions.sql
│   ├── users.sql (demo data)
│   └── seeder.runner.ts
│
├── stored_procedures/                [DATABASE PROCEDURES]
│   ├── sp_audit_log.sql
│   ├── sp_check_permission.sql
│   ├── sp_mask_sensitive_data.sql
│   ├── sp_rotate_keys.sql
│   └── sp_cleanup_expired_sessions.sql
│
├── functions/                        [SQL FUNCTIONS]
│   ├── fn_mask_pii.sql
│   ├── fn_validate_password.sql
│   ├── fn_check_permission.sql
│   └── fn_audit_user_action.sql
│
├── views/                            [DATABASE VIEWS]
│   ├── vw_user_audit_trail.sql
│   ├── vw_security_events.sql
│   ├── vw_access_control_list.sql
│   └── vw_compliance_report.sql
│
├── triggers/                         [TRIGGERS]
│   ├── tr_audit_user_changes.sql
│   ├── tr_audit_role_changes.sql
│   ├── tr_mask_sensitive_data.sql
│   └── tr_enforce_security.sql
│
├── setup.sql                         → Complete database setup
├── teardown.sql                      → Database cleanup
└── README.md                         → Database documentation
```

### 🔐 Security Focus Points

#### **schemas/001_identity.sql - Identity Tables**

```sql
-- Users table with security fields
CREATE TABLE Users (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  Username NVARCHAR(255) NOT NULL UNIQUE,
  Email NVARCHAR(255) NOT NULL UNIQUE,
  PasswordHash NVARCHAR(MAX) NOT NULL,  -- Argon2 hash
  
  -- Security
  MfaEnabled BIT NOT NULL DEFAULT 0,
  MfaSecret NVARCHAR(MAX),              -- Encrypted TOTP
  FailedLoginAttempts INT DEFAULT 0,
  LockedUntil DATETIME2,
  
  -- Auditing
  CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
  UpdatedAt DATETIME2 NOT NULL,
  DeletedAt DATETIME2,                  -- Soft delete
  LastLoginAt DATETIME2,
  LastPasswordChangedAt DATETIME2,
  
  -- Encryption at rest (TDE)
  CONSTRAINT CK_Email CHECK (Email LIKE '%@%.%')
);

-- Roles table
CREATE TABLE Roles (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  Name NVARCHAR(255) NOT NULL UNIQUE,
  IsSystemRole BIT NOT NULL DEFAULT 0,  -- Cannot delete
  IsActive BIT NOT NULL DEFAULT 1,
  CreatedAt DATETIME2 NOT NULL
);

-- User-Role mapping (many-to-many)
CREATE TABLE UserRoles (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  UserId UNIQUEIDENTIFIER NOT NULL,
  RoleId UNIQUEIDENTIFIER NOT NULL,
  ExpiresAt DATETIME2,                  -- Temporary role assignment
  AssignedAt DATETIME2 NOT NULL,
  
  FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
  FOREIGN KEY (RoleId) REFERENCES Roles(Id),
  UNIQUE (UserId, RoleId)
);

-- Permissions table
CREATE TABLE Permissions (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  Name NVARCHAR(255) NOT NULL UNIQUE,
  Resource NVARCHAR(100) NOT NULL,      -- e.g., "users"
  Action NVARCHAR(100) NOT NULL,        -- e.g., "read", "write"
  IsSystemPermission BIT NOT NULL DEFAULT 0,
  CreatedAt DATETIME2 NOT NULL,
  
  UNIQUE (Resource, Action)
);

-- Role-Permission mapping (many-to-many)
CREATE TABLE RolePermissions (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  RoleId UNIQUEIDENTIFIER NOT NULL,
  PermissionId UNIQUEIDENTIFIER NOT NULL,
  
  FOREIGN KEY (RoleId) REFERENCES Roles(Id) ON DELETE CASCADE,
  FOREIGN KEY (PermissionId) REFERENCES Permissions(Id),
  UNIQUE (RoleId, PermissionId)
);
```

#### **schemas/003_audit.sql - Audit Logging**

```sql
-- Comprehensive audit trail
CREATE TABLE AuditLogs (
  Id UNIQUEIDENTIFIER PRIMARY KEY,
  UserId UNIQUEIDENTIFIER NOT NULL,
  Action NVARCHAR(100) NOT NULL,        -- e.g., "UserCreated", "PermissionDenied"
  Resource NVARCHAR(100),                -- e.g., "User", "Role"
  ResourceId NVARCHAR(MAX),
  
  OldValue NVARCHAR(MAX),                -- Previous value (encrypted)
  NewValue NVARCHAR(MAX),                -- New value (encrypted)
  
  -- Request context
  IpAddress NVARCHAR(50),                -- IP address
  UserAgent NVARCHAR(MAX),               -- Browser info
  
  -- Result
  IsSuccess BIT NOT NULL,
  ErrorMessage NVARCHAR(MAX),
  StatusCode INT,
  Duration INT,                         -- Milliseconds
  
  CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
  
  FOREIGN KEY (UserId) REFERENCES Users(Id),
  INDEX IX_UserId_CreatedAt CLUSTERED (UserId, CreatedAt DESC),
  INDEX IX_Action_CreatedAt (Action, CreatedAt DESC),
  INDEX IX_ResourceId (ResourceId)
);

-- Compliance view - User activity report
CREATE VIEW vw_user_audit_trail AS
SELECT 
  u.Username,
  a.Action,
  a.Resource,
  a.IsSuccess,
  a.IpAddress,
  a.CreatedAt
FROM AuditLogs a
JOIN Users u ON a.UserId = u.Id
WHERE a.CreatedAt >= DATEADD(MONTH, -1, GETUTCDATE());
```

#### **stored_procedures/sp_check_permission.sql**

```sql
-- Check if user has permission (efficient)
CREATE PROCEDURE sp_check_permission
  @UserId UNIQUEIDENTIFIER,
  @Resource NVARCHAR(100),
  @Action NVARCHAR(100)
AS
BEGIN
  SELECT TOP 1 1
  FROM Users u
  JOIN UserRoles ur ON u.Id = ur.UserId
  JOIN RolePermissions rp ON ur.RoleId = rp.RoleId
  JOIN Permissions p ON rp.PermissionId = p.Id
  WHERE u.Id = @UserId
    AND p.Resource = @Resource
    AND p.Action = @Action
    AND (ur.ExpiresAt IS NULL OR ur.ExpiresAt > GETUTCDATE())
    AND u.DeletedAt IS NULL;
END;
```

#### **triggers/tr_audit_user_changes.sql**

```sql
-- Automatic audit on user changes
CREATE TRIGGER tr_audit_user_changes
ON Users
AFTER UPDATE
AS
BEGIN
  INSERT INTO AuditLogs (
    Id, UserId, Action, Resource, 
    OldValue, NewValue, IsSuccess, CreatedAt
  )
  SELECT 
    NEWID(),
    INSERTED.Id,
    'UserUpdated',
    'User',
    JSON_OBJECT('status', DELETED.Status),
    JSON_OBJECT('status', INSERTED.Status),
    1,
    GETUTCDATE()
  FROM INSERTED
  JOIN DELETED ON INSERTED.Id = DELETED.Id;
END;
```

---

---

## SHARED FOLDER

### 📍 Location: `/shared`

### 🎯 Purpose
Shared types, validators, utilities, and constants across all frontend frameworks

```
shared/
├── types/                            [TYPESCRIPT TYPES]
│   ├── auth.types.ts
│   ├── user.types.ts
│   ├── permission.types.ts
│   ├── api.types.ts
│   └── security.types.ts
│
├── validators/                       [INPUT VALIDATORS]
│   ├── passwordValidator.ts
│   ├── emailValidator.ts
│   ├── userValidator.ts
│   └── formValidator.ts
│
├── utils/                            [UTILITY FUNCTIONS]
│   ├── cryptoUtils.ts
│   ├── encryptionUtils.ts
│   ├── storageUtils.ts
│   ├── validationUtils.ts
│   └── formatUtils.ts
│
├── constants/                        [APP CONSTANTS]
│   ├── securityConstants.ts
│   ├── roleConstants.ts
│   ├── permissionConstants.ts
│   └── errorMessages.ts
│
├── enums/                            [ENUMERATIONS]
│   ├── roleEnum.ts
│   ├── statusEnum.ts
│   ├── encryptionEnum.ts
│   └── methodEnum.ts
│
└── package.json
```

### 🔐 Security Focus Points

**types/auth.types.ts**:
```typescript
export interface AuthToken {
  accessToken: string;         // JWT
  refreshToken: string;        // HttpOnly cookie
  expiresIn: number;           // Seconds
  tokenType: 'Bearer';
}

export interface User {
  id: string;
  email: string;
  username: string;
  roles: string[];
  permissions: string[];
  mfaEnabled: boolean;
}

export interface AuthState {
  isAuthenticated: boolean;
  user: User | null;
  token: AuthToken | null;
  loading: boolean;
  error: string | null;
}
```

**validators/passwordValidator.ts**:
```typescript
export const validatePassword = (password: string): ValidationResult => {
  const errors: string[] = [];
  
  if (password.length < 12) {
    errors.push('Minimum 12 characters');
  }
  
  if (!/[A-Z]/.test(password)) {
    errors.push('Requires uppercase letter');
  }
  
  if (!/[a-z]/.test(password)) {
    errors.push('Requires lowercase letter');
  }
  
  if (!/[0-9]/.test(password)) {
    errors.push('Requires number');
  }
  
  if (!/[!@#$%^&*]/.test(password)) {
    errors.push('Requires special character');
  }
  
  return {
    isValid: errors.length === 0,
    errors
  };
};
```

**utils/encryptionUtils.ts**:
```typescript
// Client-side encryption for sensitive data
export const encryptData = (data: string, key: string): string => {
  const encrypted = CryptoJS.AES.encrypt(data, key).toString();
  return encrypted;
};

export const decryptData = (encrypted: string, key: string): string => {
  const decrypted = CryptoJS.AES.decrypt(encrypted, key)
    .toString(CryptoJS.enc.Utf8);
  return decrypted;
};
```

**constants/securityConstants.ts**:
```typescript
export const SECURITY = {
  TOKEN_REFRESH_INTERVAL: 15 * 60 * 1000,  // 15 minutes
  TOKEN_EXPIRY: 24 * 60 * 60 * 1000,       // 24 hours
  SESSION_TIMEOUT: 30 * 60 * 1000,         // 30 minutes
  MAX_LOGIN_ATTEMPTS: 5,
  ACCOUNT_LOCKOUT_DURATION: 15 * 60 * 1000, // 15 minutes
  PASSWORD_MIN_LENGTH: 12,
  CSRF_TOKEN_NAME: 'X-CSRF-Token'
};
```

---

---

## INFRASTRUCTURE FOLDER

### 📍 Location: `/infrastructure`

### 🎯 Purpose
Infrastructure as Code, containerization, orchestration

```
infrastructure/
├── terraform/                        [IaC - PROVISIONING]
│   ├── environments/
│   │   ├── dev/
│   │   ├── staging/
│   │   └── production/
│   │
│   └── modules/
│       ├── networking/               → VPC, subnets, security groups
│       ├── database/                 → RDS, PostgreSQL setup
│       ├── compute/                  → EC2, container registry
│       ├── security/                 → IAM, secrets manager
│       └── monitoring/               → CloudWatch, alarms
│
├── kubernetes/                       [ORCHESTRATION]
│   ├── manifests/
│   │   ├── namespaces/
│   │   ├── deployments/
│   │   ├── services/
│   │   ├── configmaps/
│   │   ├── secrets/
│   │   ├── ingress/
│   │   ├── rbac/                     → Service accounts, roles
│   │   ├── networkpolicies/          → Network isolation
│   │   └── podsecuritypolicies/
│   │
│   └── helm/                         → Package management
│       ├── charts/
│       └── values/
│
├── docker/                           [CONTAINERIZATION]
│   ├── Dockerfile.backend
│   ├── Dockerfile.frontend
│   └── docker-compose.yml
│
└── scripts/
    ├── deploy.sh
    ├── rollback.sh
    ├── backup.sh
    └── health-check.sh
```

### 🔐 Security Focus Points

**terraform/modules/security**:
```hcl
# IAM roles for least privilege
resource "aws_iam_role" "app_role" {
  name = "secure-app-role"
  
  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect = "Allow"
      Principal = {
        Service = "ecs-tasks.amazonaws.com"
      }
      Action = "sts:AssumeRole"
    }]
  })
}

# Secrets management
resource "aws_secretsmanager_secret" "db_password" {
  name = "secure-app/db-password"
}

# Encryption
resource "aws_kms_key" "app_key" {
  description = "Encryption key for app data"
  enable_key_rotation = true
  rotation_period_in_days = 90
}
```

**kubernetes/manifests/secrets/jwt-secret.yaml**:
```yaml
apiVersion: v1
kind: Secret
metadata:
  name: jwt-secrets
  namespace: production
type: Opaque
stringData:
  JWT_SECRET: ${JWT_SECRET}
  JWT_REFRESH_SECRET: ${JWT_REFRESH_SECRET}
```

**kubernetes/manifests/networkpolicies**:
```yaml
# Allow only necessary traffic
apiVersion: networking.k8s.io/v1
kind: NetworkPolicy
metadata:
  name: backend-network-policy
spec:
  podSelector:
    matchLabels:
      app: backend
  policyTypes:
    - Ingress
    - Egress
  ingress:
    - from:
        - podSelector:
            matchLabels:
              app: frontend
      ports:
        - protocol: TCP
          port: 5000
  egress:
    - to:
        - podSelector:
            matchLabels:
              app: database
```

**Dockerfile.backend - Security Best Practices**:
```dockerfile
# Multi-stage build (reduce final image size)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /build
COPY . .
RUN dotnet build

FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app

# Non-root user (security)
RUN useradd -m appuser

# Copy only necessary files
COPY --from=build /build/dist .

# Run as non-root
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

ENTRYPOINT ["dotnet", "backend.dll"]
```

---

---

## DOCS FOLDER

### 📍 Location: `/docs`

### 🎯 Purpose
Comprehensive documentation for security, API, deployment, and compliance

```
docs/
├── 01-SECURITY-OVERVIEW.md           → Security implementation guide
├── 02-API-DOCUMENTATION.md           → API endpoints & Swagger
├── 03-AUTHENTICATION.md              → Auth flows & MFA setup
├── 04-AUTHORIZATION.md               → RBAC & permissions
├── 05-DATA-PROTECTION.md             → Encryption & PII handling
├── 06-DEPLOYMENT.md                  → Deployment guide
├── 07-MONITORING.md                  → Logging & alerting
├── 08-INCIDENT-RESPONSE.md           → IR procedures
├── 09-TROUBLESHOOTING.md             → Common issues & fixes
├── 10-COMPLIANCE.md                  → GDPR, PCI-DSS, SOC 2
├── 11-BEST-PRACTICES.md              → Secure coding
├── 12-DATABASE-GUIDE.md              → DB admin
├── 13-PERFORMANCE-TUNING.md          → Optimization
├── 14-DEPENDENCY-MANAGEMENT.md       → Updates & security
│
├── examples/
│   ├── api-requests/
│   │   ├── login-example.sh
│   │   ├── mfa-verification.sh
│   │   └── api-call-with-jwt.sh
│   │
│   ├── code-snippets/
│   │   ├── auth-interceptor.ts
│   │   ├── secure-storage.ts
│   │   └── encryption-example.ts
│   │
│   └── configuration/
│       ├── nginx-config.conf
│       ├── ssl-config.conf
│       └── cors-config.yaml
│
├── diagrams/
│   ├── architecture-diagram.md
│   ├── authentication-flow.md
│   ├── authorization-flow.md
│   ├── data-flow-diagram.md
│   └── deployment-diagram.md
│
└── templates/
    ├── incident-report-template.md
    ├── security-audit-template.md
    ├── code-review-checklist.md
    └── deployment-checklist.md
```

---

---

## CI/CD WORKFLOWS

### 📍 Location: `/.github/workflows`

### 🎯 Purpose
Automated security, testing, and deployment pipelines

```
.github/workflows/
├── 01-code-quality.yml               → ESLint, SonarQube, type-check
├── 02-security-scan.yml              → SAST, dependency scan, secret scan
├── 03-unit-tests.yml                 → Unit test suite
├── 04-integration-tests.yml          → API & database tests
├── 05-e2e-tests.yml                  → End-to-end user flows
├── 06-build.yml                      → Build artifacts
├── 07-container-scan.yml             → Trivy, security scan
├── 08-deploy-staging.yml             → Deploy to staging
├── 09-deploy-production.yml          → Deploy to production
├── 10-post-deployment-tests.yml      → Smoke tests
└── 11-notifications.yml              → Slack/email alerts
```

### 🔐 Security Focus Points

**02-security-scan.yml - Pre-commit Security**:
```yaml
name: Security Scanning

on: [push, pull_request]

jobs:
  sast:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      
      # Static Application Security Testing
      - name: SonarCloud Scan
        uses: SonarSource/sonarcloud-github-action@master
        env:
          GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
          SONAR_TOKEN: ${{ secrets.SONAR_TOKEN }}
      
      # Dependency Vulnerability Scanning
      - name: Dependabot Check
        uses: dependabot/fetch-metadata@v1
      
      # Secret Scanning
      - name: TruffleHog Secret Scan
        uses: trufflesecurity/trufflehog@main
        with:
          path: ./
          base: ${{ github.event.repository.default_branch }}
          head: HEAD
      
      # Container Scanning
      - name: Build Container
        run: docker build -t app:latest .
      
      - name: Trivy Vulnerability Scan
        uses: aquasecurity/trivy-action@master
        with:
          image-ref: 'app:latest'
          exit-code: '1'
          severity: 'CRITICAL,HIGH'
```

---

## 🎯 IMPLEMENTATION SUMMARY

Each folder follows security-first principles:

| Folder | Focus | Key Security |
|--------|-------|--------------|
| **Backend** | Business logic, APIs | Authentication, Authorization, Encryption |
| **Frontend** | User interface | Protected routes, XSS prevention, Token management |
| **Database** | Data storage | Encryption at rest, Audit trails, Parameterized queries |
| **Shared** | Code reuse | Types, validators, utilities across frontends |
| **Infrastructure** | Deployment | Least privilege, Network isolation, Secrets management |
| **Docs** | Knowledge base | API specs, Security guides, Playbooks |
| **CI/CD** | Automation | Automated testing, Security scanning, Deployment gates |

---

**Document Owner**: Architecture Team  
**Last Updated**: August 21, 2026  
**Status**: Ready for Implementation  
