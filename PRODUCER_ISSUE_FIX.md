# Producer/Artisan Menu Issue - Fix Guide

## Problem
When logging in as a producer/artisan, the menu items don't work properly.

## Root Cause Analysis

The artisan users ARE being assigned the "Artisan Owner" role in the seed data, and the login API IS returning the roles array. The navigation service IS configured to show artisan menu items.

## Quick Test

1. **Login as Artisan**:
   ```
   Email: maria.santos@looma.com
   Password: Producer123!
   ```

2. **Check Browser Console**:
   - Open Developer Tools (F12)
   - Go to Console tab
   - Look for any errors
   - Check what's logged when you click menu items

3. **Check Local Storage**:
   - Open Developer Tools (F12)
   - Go to Application tab → Local Storage
   - Check the 'user' item
   - Verify it has a 'roles' array with "Artisan Owner"

## Expected Behavior

When logged in as artisan, you should see:
- Dashboard → `/artisan/dashboard`
- My Products → `/artisan/products`
- Orders → `/artisan/orders`
- Profile → `/artisan/profile`
- Analytics → `/artisan/analytics`
- Payouts → `/artisan/payouts`
- Browse → `/explore`

## Troubleshooting Steps

### Step 1: Verify Role Assignment
Check if the artisan user has the role in the database:
```sql
SELECT u.Email, r.Name as RoleName
FROM AspNetUsers u
JOIN UserRoles ur ON u.Id = ur.UserId
JOIN Roles r ON ur.RoleId = r.Id
WHERE u.Email = 'maria.santos@looma.com'
```

### Step 2: Check Login Response
The login API should return:
```json
{
  "token": "...",
  "email": "maria.santos@looma.com",
  "userId": "...",
  "firstName": "Maria",
  "lastName": "Santos",
  "isArtisan": false,
  "expiresAt": "...",
  "roles": ["Artisan Owner"]
}
```

### Step 3: Check Navigation Service
The `NavigationService.getNavigationItems()` should:
1. Call `authService.getUserRole()`
2. Get "Artisan Owner" as the role
3. Return `getArtisanNavigation()` items

### Step 4: Check Routes
All artisan routes should be configured in `app.routes.ts`:
- `/artisan/dashboard` ✅
- `/artisan/products` ✅
- `/artisan/orders` ✅
- `/artisan/profile` ✅
- `/artisan/analytics` ✅
- `/artisan/payouts` ✅

## Possible Issues

### Issue 1: Database Not Seeded with Roles
**Solution**: The database was seeded before role assignment was added. Need to:
1. Delete the database
2. Run migrations again
3. Seed data will run automatically

### Issue 2: Frontend Not Reading Roles
**Solution**: Check if `AuthService` is properly storing and retrieving roles from localStorage.

### Issue 3: Navigation Service Not Detecting Role
**Solution**: Check if `getUserRole()` method is correctly identifying "Artisan Owner" role.

## Manual Fix if Needed

If the database needs to be reseeded:

1. **Stop Backend**
2. **Delete Database**:
   ```powershell
   Remove-Item "looma-backend\looma.db" -ErrorAction SilentlyContinue
   ```
3. **Run Migrations**:
   ```powershell
   cd looma-backend
   dotnet ef database update
   ```
4. **Start Backend** (will auto-seed):
   ```powershell
   dotnet run
   ```

## What to Check in Browser

1. **After Login**:
   - Check console for any errors
   - Check Network tab for login response
   - Verify roles array is present

2. **When Clicking Menu**:
   - Check if routes are being navigated to
   - Check console for routing errors
   - Verify components are loading

3. **Check Header Component**:
   - Verify navigation items are being rendered
   - Check if click handlers are working
   - Verify routerLink directives are correct

## Next Steps

Please try logging in as an artisan and:
1. Open browser console (F12)
2. Check for any errors
3. Try clicking a menu item
4. Report what you see in the console

This will help identify the exact issue!
