-- Fix Producer Roles Script
-- This script assigns the "Artisan Owner" role to all producer accounts

-- First, let's see what we have
SELECT 'Current Roles:' as Info;
SELECT Id, Name FROM Roles;

SELECT 'Current Users:' as Info;
SELECT Id, Email, FirstName, LastName FROM AspNetUsers;

SELECT 'Current UserRoles:' as Info;
SELECT ur.UserId, u.Email, r.Name as RoleName
FROM UserRoles ur
JOIN AspNetUsers u ON ur.UserId = u.Id
JOIN Roles r ON ur.RoleId = r.Id;

-- Get the Artisan Owner role ID
DECLARE @artisanRoleId NVARCHAR(450);
SELECT @artisanRoleId = Id FROM Roles WHERE Name = 'Artisan Owner';

-- Check if role exists
IF @artisanRoleId IS NULL
BEGIN
    PRINT 'ERROR: Artisan Owner role not found!';
    RETURN;
END

PRINT 'Artisan Owner Role ID: ' + @artisanRoleId;

-- Assign Artisan Owner role to all producer emails
INSERT INTO UserRoles (UserId, RoleId, AssignedAt)
SELECT u.Id, @artisanRoleId, GETUTCDATE()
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
    WHERE ur.UserId = u.Id AND ur.RoleId = @artisanRoleId
);

PRINT 'Roles assigned successfully!';

-- Verify the assignments
SELECT 'Updated UserRoles:' as Info;
SELECT ur.UserId, u.Email, r.Name as RoleName
FROM UserRoles ur
JOIN AspNetUsers u ON ur.UserId = u.Id
JOIN Roles r ON ur.RoleId = r.Id
WHERE u.Email IN (
    'maria.santos@looma.com',
    'luca.valastro@looma.com',
    'elena.vasquez@looma.com',
    'raj.patel@looma.com',
    'yuki.tanaka@looma.com'
);
