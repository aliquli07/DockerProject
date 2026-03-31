-- USE [YOUR_DATABASE_NAME];
-- GO

/*
  Role management helper for the current marketplace setup.

  Rules:
  - Every new registration starts as Client from backend code.
  - Admin access should only be granted manually with SQL.
  - Legacy "Member" role is treated like "Client" in application code.
*/

SELECT
    u.Id,
    u.UserName,
    u.Email,
    STRING_AGG(r.Name, ', ') AS Roles
FROM AspNetUsers u
LEFT JOIN AspNetUserRoles ur ON ur.UserId = u.Id
LEFT JOIN AspNetRoles r ON r.Id = ur.RoleId
GROUP BY u.Id, u.UserName, u.Email
ORDER BY u.Email;
GO

/*
  1. Ensure the Client role exists.
*/
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = N'Client')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), N'Client', N'CLIENT', NEWID());
END
GO

/*
  2. Give every account without a standard role a Client role.
*/
DECLARE @ClientRoleId NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetRoles
    WHERE Name = N'Client'
);

INSERT INTO AspNetUserRoles (UserId, RoleId)
SELECT u.Id, @ClientRoleId
FROM AspNetUsers u
WHERE NOT EXISTS (
    SELECT 1
    FROM AspNetUserRoles ur
    JOIN AspNetRoles r ON r.Id = ur.RoleId
    WHERE ur.UserId = u.Id
      AND r.Name IN (N'Admin', N'Client', N'Member')
);
GO

/*
  3. Remove Admin access from a user and keep Client access.
     Replace BURAYA_EMAIL with the target email.
*/
DECLARE @TargetEmail NVARCHAR(256) = N'BURAYA_EMAIL';
DECLARE @TargetUserId NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetUsers
    WHERE Email = @TargetEmail
);
DECLARE @AdminRoleId NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetRoles
    WHERE Name = N'Admin'
);
DECLARE @ClientRoleIdForUser NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetRoles
    WHERE Name = N'Client'
);

IF @TargetUserId IS NOT NULL
BEGIN
    DELETE FROM AspNetUserRoles
    WHERE UserId = @TargetUserId
      AND RoleId = @AdminRoleId;

    IF NOT EXISTS (
        SELECT 1
        FROM AspNetUserRoles
        WHERE UserId = @TargetUserId
          AND RoleId = @ClientRoleIdForUser
    )
    BEGIN
        INSERT INTO AspNetUserRoles (UserId, RoleId)
        VALUES (@TargetUserId, @ClientRoleIdForUser);
    END
END
GO

/*
  4. Grant Admin access to a user by SQL.
     Replace BURAYA_EMAIL with the target email.
*/
DECLARE @AdminEmail NVARCHAR(256) = N'BURAYA_EMAIL';
DECLARE @AdminUserId NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetUsers
    WHERE Email = @AdminEmail
);
DECLARE @AdminRoleIdToGrant NVARCHAR(450) = (
    SELECT TOP 1 Id
    FROM AspNetRoles
    WHERE Name = N'Admin'
);

IF @AdminUserId IS NOT NULL
   AND @AdminRoleIdToGrant IS NOT NULL
   AND NOT EXISTS (
       SELECT 1
       FROM AspNetUserRoles
       WHERE UserId = @AdminUserId
         AND RoleId = @AdminRoleIdToGrant
   )
BEGIN
    INSERT INTO AspNetUserRoles (UserId, RoleId)
    VALUES (@AdminUserId, @AdminRoleIdToGrant);
END
GO
