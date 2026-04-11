SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DELETE FROM [dbo].[PasswordResetCodes];
DELETE FROM [dbo].[WorkspaceProposalDocuments];
DELETE FROM [dbo].[WalletTopUpSessions];
DELETE FROM [dbo].[ConversationMessages];
DELETE FROM [dbo].[WorkspaceProposals];
DELETE FROM [dbo].[Conversations];

DELETE FROM [dbo].[VerificationTickets];
DELETE FROM [dbo].[WorkspaceNotifications];
DELETE FROM [dbo].[WorkspaceReviews];
DELETE FROM [dbo].[WalletTransactions];
DELETE FROM [dbo].[SavedTalentProfiles];
DELETE FROM [dbo].[UserSecurityPreferences];

DELETE FROM [dbo].[JobPostMedias];
DELETE FROM [dbo].[PricingPackageFeatures];
DELETE FROM [dbo].[PricingPackages];
DELETE FROM [dbo].[TalentProfiles];
DELETE FROM [dbo].[RefreshTokens];
DELETE FROM [dbo].[JobPosts];

DELETE FROM [dbo].[AspNetUserClaims];
DELETE FROM [dbo].[AspNetUserLogins];
DELETE FROM [dbo].[AspNetUserTokens];
DELETE FROM [dbo].[AspNetUserRoles];
DELETE FROM [dbo].[AspNetUsers];

DELETE FROM [dbo].[AuditLogs];

DELETE FROM [dbo].[AppMedias]
WHERE [Id] NOT IN (
    SELECT DISTINCT [IconMediaId]
    FROM [dbo].[Categories]
    WHERE [IconMediaId] IS NOT NULL
);

COMMIT TRANSACTION;
