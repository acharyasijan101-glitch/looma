# Quick Fix for Producer/Artisan Login

## The Issue
When you login as a producer (e.g., maria.santos@looma.com), the menu items don't work.

## Most Likely Cause
The database was seeded BEFORE we added the role assignment code. So the artisan users exist but don't have the "Artisan Owner" role assigned.

## Quick Solution

### Option 1: Delete Database and Reseed (Recommended)

1. **Stop the backend server** (Ctrl+C in the terminal running `dotnet run`)

2. **Delete the database file**:
   ```powershell
   Remove-Item "looma-backend\looma.db" -ErrorAction SilentlyContinue
   ```
   
   Or manually delete: `looma-backend\looma.db`

3. **Start the backend** (it will recreate and reseed automatically):
   ```powershell
   cd looma-backend
   dotnet run
   ```

4. **Test login**:
   - Go to http://localhost:4200/login
   - Login as: `maria.santos@looma.com` / `Producer123!`
   - You should now see the artisan menu

### Option 2: Manual SQL Fix (If you want to keep existing data)

Run this SQL against the database to assign roles:

```sql
-- Get the Artisan Owner role ID
DECLARE @roleId NVARCHAR(450);
SELECT @roleId = Id FROM Roles WHERE Name = 'Artisan Owner';

-- Assign role to all artisan users
INSERT INTO UserRoles (UserId, RoleId, AssignedAt)
SELECT u.Id, @roleId, GETUTCDATE()
FROM AspNetUsers u
WHERE u.Email IN (
    'maria.santos@looma.com',
    'luca.valastro@looma.com',
    'elena.vasquez@looma.com',
    'raj.patel@looma.com',
    'yuki.tanaka@looma.com'
)
AND NOT EXISTS (
    SELECT 1 FROM UserRoles ur 
    WHERE ur.UserId = u.Id AND ur.RoleId = @roleId
);
```

## What Should Happen After Fix

### 1. Login Response Should Include Roles
```json
{
  "token": "...",
  "email": "maria.santos@looma.com",
  "roles": ["Artisan Owner"]  ← This should be present
}
```

### 2. Navigation Menu Should Show
- Dashboard
- My Products
- Orders
- Profile
- Analytics
- Payouts
- Browse

### 3. All Menu Items Should Work
- Dashboard → http://localhost:4200/artisan/dashboard
- My Products → http://localhost:4200/artisan/products
- Orders → http://localhost:4200/artisan/orders
- Profile → http://localhost:4200/artisan/profile
- Analytics → http://localhost:4200/artisan/analytics
- Payouts → http://localhost:4200/artisan/payouts

## Verification Steps

1. **Check Backend Logs**:
   When backend starts, you should see:
   ```
   Seeding database...
   Created Super Admin account: admin@looma.com
   Created producer account: maria.santos@looma.com
   ...
   Assigned Artisan Owner role to 5 producers
   ```

2. **Test Login**:
   - Login as artisan
   - Open browser console (F12)
   - Check localStorage → user object should have roles array

3. **Test Navigation**:
   - Click each menu item
   - Each should navigate to its page
   - No 404 errors

## If Still Not Working

Please provide:
1. What you see in the browser console (F12 → Console tab)
2. What menu items appear when logged in as artisan
3. What happens when you click a menu item
4. Any error messages

This will help identify the exact issue!

---

## Current Status

✅ Backend code is correct (roles are assigned in seed data)
✅ Frontend code is correct (navigation service handles artisan role)
✅ All artisan pages are created
✅ All routes are configured

❓ Database might not have role assignments (needs verification)

**Recommended Action**: Delete database and reseed (Option 1 above)
