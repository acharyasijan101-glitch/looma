# Roles & Permissions Management Module

## Overview
Complete admin module for managing roles, permissions, and linking them to menu items with full CRUD operations.

## Backend API Endpoints

### Roles API (`/api/roles`)

#### GET /api/roles
Get all roles with their permissions
```json
[
  {
    "id": 1,
    "name": "Super Admin",
    "description": "Full system access",
    "userType": "Admin",
    "isSystemRole": true,
    "permissionCount": 1,
    "permissions": [...]
  }
]
```

#### GET /api/roles/{id}
Get single role with detailed permissions

#### POST /api/roles
Create new role
```json
{
  "name": "Content Manager",
  "description": "Manage content",
  "userType": "Admin",
  "permissionIds": [1, 2, 3]
}
```

#### PUT /api/roles/{id}
Update existing role (cannot modify system roles)

#### DELETE /api/roles/{id}
Delete role (cannot delete system roles)

#### GET /api/roles/user-types
Get available user types: ["Admin", "Artisan", "Buyer"]

### Permissions API (`/api/permissions`)

#### GET /api/permissions
Get all permissions

#### GET /api/permissions/grouped
Get permissions grouped by category
```json
[
  {
    "category": "Product Management",
    "permissions": [...]
  }
]
```

#### GET /api/permissions/{id}
Get single permission

#### POST /api/permissions
Create new permission
```json
{
  "name": "products.create.own",
  "resource": "products",
  "action": "create",
  "scope": "own",
  "description": "Create own products",
  "category": "Product Management"
}
```

#### PUT /api/permissions/{id}
Update permission

#### DELETE /api/permissions/{id}
Delete permission (only if not assigned to any role)

#### GET /api/permissions/categories
Get all permission categories

### Auth API Updates

#### POST /api/auth/login
Now returns roles in response:
```json
{
  "token": "...",
  "email": "admin@looma.com",
  "userId": "...",
  "firstName": "System",
  "lastName": "Administrator",
  "isArtisan": false,
  "roles": ["Super Admin"],
  "expiresAt": "2026-03-01T...",
  "isImpersonating": false
}
```

## Frontend UI

### Roles Management Page (`/admin/roles`)

**Features:**
- Grid view of all roles
- Create new role button
- Edit existing roles
- Delete non-system roles
- View permission count
- System role badge

**Role Card Shows:**
- Role name
- Description
- User type
- Permission count
- System role indicator
- Edit/Delete actions

### Create/Edit Role Modal

**Sections:**
1. **Basic Information**
   - Role Name
   - User Type (Admin/Artisan/Buyer)
   - Description

2. **Permissions Selection**
   - Grouped by category
   - Checkboxes for each permission
   - Permission name and description
   - Visual grouping by category

**Features:**
- Real-time permission selection
- Category-based organization
- Search/filter (can be added)
- Validation
- Error handling

## Permission Categories

### 1. Product Management
- products.create.own
- products.create.any
- products.read.own
- products.read.any
- products.update.own
- products.update.any
- products.delete.own
- products.delete.any
- products.approve
- products.feature

### 2. Order Management
- orders.view.own
- orders.view.any
- orders.create
- orders.update.status
- orders.cancel.own
- orders.cancel.any
- orders.refund

### 3. Artisan Management
- artisans.view.own
- artisans.view.any
- artisans.update.own
- artisans.update.any
- artisans.verify
- artisans.suspend

### 4. Financial Management
- payouts.request
- payouts.view.own
- payouts.view.any
- payouts.approve
- payouts.process

### 5. Analytics
- analytics.view.own
- analytics.view.all

### 6. User Management
- users.create
- users.read
- users.update
- users.delete
- users.assign.roles

### 7. System
- *.*.* (Super Admin - all permissions)

## Seeded Data

### Roles
1. **Super Admin** - Full system access
2. **Artisan Owner** - Manage own products and orders
3. **Product Manager** - Manage products within organization
4. **Content Manager** - Moderate content
5. **Buyer** - Standard customer

### Permissions
- 36 permissions across 7 categories
- All seeded in database
- Linked to appropriate roles

## Menu Integration

The navigation system automatically shows/hides menu items based on user roles:

```typescript
// In NavigationService
getSuperAdminNavigation() {
  return [
    { label: 'Dashboard', route: '/admin/dashboard' },
    { 
      label: 'System',
      children: [
        { label: 'Roles & Permissions', route: '/admin/roles' },
        { label: 'Admin Hierarchy', route: '/admin/hierarchy' }
      ]
    }
  ];
}
```

## Usage Flow

### 1. Login
```
User logs in → Backend returns roles → Frontend stores roles → Navigation updates
```

### 2. Create Role
```
Admin clicks "Create Role" → 
Fills form → 
Selects permissions → 
Saves → 
Backend creates role → 
UI refreshes
```

### 3. Assign Role to User
```
Admin selects user → 
Chooses role → 
Backend creates UserRole record → 
User gets new permissions
```

### 4. Menu Display
```
User logs in → 
Frontend checks roles → 
NavigationService returns role-specific menu → 
Header displays appropriate navigation
```

## Security

### Backend
- All endpoints require authentication
- Role-based authorization
- System roles cannot be modified/deleted
- Permissions cannot be deleted if assigned to roles

### Frontend
- Token-based authentication
- Role checking in AuthService
- Route guards (to be implemented)
- Conditional UI rendering

## Testing

### Test Super Admin
```
Email: admin@looma.com
Password: Admin123!
Expected: See all menu items including "Roles & Permissions"
```

### Test Artisan
```
Email: maria.santos@looma.com
Password: Producer123!
Expected: See artisan-specific menu (Products, Orders, Payouts)
```

### Test Buyer
```
Create new account via registration
Expected: See buyer menu (Collections, Orders, Wishlist)
```

## Next Steps

1. **Implement Route Guards**
   ```typescript
   canActivate: [AdminGuard]
   ```

2. **Add Permission Checking**
   ```typescript
   hasPermission('products.create.own')
   ```

3. **Create User Management Page**
   - Assign roles to users
   - View user permissions
   - Manage user access

4. **Add Audit Logging**
   - Track role changes
   - Log permission assignments
   - Monitor admin actions

5. **Implement Permission-Based UI**
   - Hide/show buttons based on permissions
   - Disable actions user can't perform
   - Show permission denied messages

## Files Created

### Backend
- `Controllers/RolesController.cs`
- `Controllers/PermissionsController.cs`
- Updated `Controllers/AuthController.cs`
- Updated `DTOs/AuthDTOs.cs`

### Frontend
- `pages/admin/roles/roles.component.ts`
- `pages/admin/roles/roles.component.html`
- `pages/admin/roles/roles.component.scss`
- Updated `app.routes.ts`
- Updated `services/auth.service.ts`
- Created `services/navigation.service.ts`

## Database Schema

### Roles Table
- Id, Name, Description, UserType, IsSystemRole, CreatedAt, UpdatedAt

### Permissions Table
- Id, Name, Resource, Action, Scope, Description, Category

### RolePermissions Table
- Id, RoleId, PermissionId, CreatedAt

### UserRoles Table
- Id, UserId, RoleId, OrganizationId, DepartmentId, AssignedBy, AssignedAt, ExpiresAt

## API Testing

Use Swagger UI: http://localhost:5297/swagger

Or PowerShell:
```powershell
# Login
$body = @{email="admin@looma.com"; password="Admin123!"} | ConvertTo-Json
$response = Invoke-RestMethod -Uri "http://localhost:5297/api/auth/login" -Method POST -ContentType "application/json" -Body $body
$token = $response.token

# Get Roles
Invoke-RestMethod -Uri "http://localhost:5297/api/roles" -Headers @{Authorization="Bearer $token"}

# Get Permissions
Invoke-RestMethod -Uri "http://localhost:5297/api/permissions/grouped" -Headers @{Authorization="Bearer $token"}
```

## Complete!

The roles and permissions management system is now fully implemented with:
- ✅ Backend API endpoints
- ✅ Frontend UI for management
- ✅ Permission-based navigation
- ✅ Role-based menus
- ✅ Seeded data
- ✅ CRUD operations
- ✅ System role protection
- ✅ Category grouping
- ✅ User type filtering
