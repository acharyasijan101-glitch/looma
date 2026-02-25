# Administrator Credentials & Hierarchical Impersonation

## Super Admin Account

**Email:** admin@looma.com  
**Password:** Admin123!

### Capabilities
- Full system access (all permissions via `*.*.*`)
- Hierarchical user impersonation
- View all users, orders, products, artisans
- Manage roles and permissions
- Access all analytics
- Level 1 in admin hierarchy (highest level)

## Hierarchical Impersonation System

The system implements hierarchical impersonation where higher-level admins can impersonate lower-level users based on the admin hierarchy.

### Hierarchy Rules

1. **Level-Based Access**: Lower level numbers = higher authority
   - Level 1 (Super Admin) > Level 2 > Level 3, etc.
   - Higher-level admins can impersonate all lower-level admins

2. **Subordinate Chain**: Admins can impersonate their direct and indirect subordinates
   - If Admin A manages Admin B, and Admin B manages User C
   - Admin A can impersonate both Admin B and User C

3. **Super Admin**: Can impersonate anyone in the system

4. **Regular Users**: Admins with `CanDelegate = true` can impersonate non-admin users

5. **Self-Impersonation**: Not allowed

### API Endpoints

**Get Impersonatable Users:**
```http
GET /api/auth/impersonatable-users
Authorization: Bearer {admin-token}
```

Returns a list of all users the current admin can impersonate based on hierarchy.

**Start Impersonation:**
```http
POST /api/auth/impersonate/{userId}
Authorization: Bearer {admin-token}
```

Response includes:
- New token with target user's identity
- `isImpersonating: true`
- `impersonatorId` (original admin ID)
- 2-hour token expiry (shorter than normal)

**Stop Impersonation:**
```http
POST /api/auth/stop-impersonation
Authorization: Bearer {impersonation-token}
```

Returns you to your original admin session with a new 7-day token.

### Admin Hierarchy Structure

```
Level 1: Super Admin (admin@looma.com)
  └─ Can impersonate: Everyone
  
Level 2: Regional Admins (future)
  └─ Can impersonate: Level 3+ and regular users in their region
  
Level 3: Department Admins (future)
  └─ Can impersonate: Their subordinates and regular users in their department
  
Regular Users: Artisans, Buyers
  └─ Cannot impersonate anyone
```

### Security Features

- **Hierarchical Validation**: System checks admin levels and subordinate relationships
- **Short Token Expiry**: Impersonation tokens expire in 2 hours (vs 7 days)
- **Audit Trail**: Impersonation is tracked via JWT claims
- **Original Identity Preserved**: Can always return to original admin session
- **Permission-Based**: Only admins with proper hierarchy can impersonate

### Example Scenarios

**Scenario 1: Super Admin**
- Can impersonate any user (maria.santos@looma.com, buyers, other admins)

**Scenario 2: Regional Admin (Level 2)**
- Can impersonate Level 3+ admins in their region
- Can impersonate regular users in their region
- Cannot impersonate Super Admin or other Level 2 admins

**Scenario 3: Department Admin (Level 3)**
- Can impersonate their direct subordinates
- Can impersonate regular users if `CanDelegate = true`
- Cannot impersonate Level 1 or Level 2 admins

## Other Seeded Accounts

### Producer/Artisan Accounts
All have password: `Producer123!`

- maria.santos@looma.com (Master Weaver, Peru)
- luca.valastro@looma.com (Master Potter, Italy)
- elena.vasquez@looma.com (Textile Artisan, Peru)
- raj.patel@looma.com (Metal Craftsman, India)
- yuki.tanaka@looma.com (Woodwork Master, Japan)

## Adding More Admins to Hierarchy

To add a new admin at Level 2 (reporting to Super Admin):

```csharp
var regionalAdmin = new AdminHierarchy
{
    UserId = "{user-id}",
    ParentAdminId = {super-admin-hierarchy-id},
    Level = 2,
    Title = "Regional Admin - North America",
    CanDelegate = true,
    MaxSubordinates = 10,
    IsActive = true
};
```

## Database Reset

To recreate the database with these accounts:

```bash
cd looma-backend
dotnet ef database drop --force
dotnet ef database update
dotnet run
```

The seed data will automatically create all accounts and hierarchy on first run.
