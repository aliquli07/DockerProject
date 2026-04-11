using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace FreelanceAze_Backend.Persistence.Bootstrap;

public static class MarketplacePortalSchemaBootstrapper
{
    public static async Task EnsureCreatedAsync(AppDbContext dbContext)
    {
        const string sql = """
IF OBJECT_ID(N'[dbo].[SavedTalentProfiles]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SavedTalentProfiles](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_SavedTalentProfiles_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [TalentProfileId] uniqueidentifier NOT NULL,
        CONSTRAINT [FK_SavedTalentProfiles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SavedTalentProfiles_TalentProfiles_TalentProfileId] FOREIGN KEY ([TalentProfileId]) REFERENCES [dbo].[TalentProfiles]([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_SavedTalentProfiles_UserId_TalentProfileId')
BEGIN
    CREATE UNIQUE INDEX [IX_SavedTalentProfiles_UserId_TalentProfileId] ON [dbo].[SavedTalentProfiles]([UserId], [TalentProfileId]);
END;

IF OBJECT_ID(N'[dbo].[WorkspaceNotifications]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WorkspaceNotifications](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_WorkspaceNotifications_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [Type] nvarchar(32) NOT NULL,
        [Title] nvarchar(160) NOT NULL,
        [Message] nvarchar(600) NOT NULL,
        [IsRead] bit NOT NULL CONSTRAINT [DF_WorkspaceNotifications_IsRead] DEFAULT 0,
        [ActionUrl] nvarchar(256) NULL,
        CONSTRAINT [FK_WorkspaceNotifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceNotifications_UserId_IsRead_CreatedAt')
BEGIN
    CREATE INDEX [IX_WorkspaceNotifications_UserId_IsRead_CreatedAt] ON [dbo].[WorkspaceNotifications]([UserId], [IsRead], [CreatedAt]);
END;

IF OBJECT_ID(N'[dbo].[WorkspaceProposals]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WorkspaceProposals](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_WorkspaceProposals_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [TalentProfileId] uniqueidentifier NULL,
        [JobPostId] uniqueidentifier NULL,
        [ConversationId] uniqueidentifier NOT NULL,
        [Title] nvarchar(160) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        CONSTRAINT [FK_WorkspaceProposals_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_WorkspaceProposals_TalentProfiles_TalentProfileId] FOREIGN KEY ([TalentProfileId]) REFERENCES [dbo].[TalentProfiles]([Id]),
        CONSTRAINT [FK_WorkspaceProposals_JobPosts_JobPostId] FOREIGN KEY ([JobPostId]) REFERENCES [dbo].[JobPosts]([Id]),
        CONSTRAINT [FK_WorkspaceProposals_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [dbo].[Conversations]([Id])
    );
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'JobPostId') IS NULL
BEGIN
    EXEC(N'ALTER TABLE [dbo].[WorkspaceProposals] ADD [JobPostId] uniqueidentifier NULL;');
END;

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'[dbo].[WorkspaceProposals]')
      AND name = N'TalentProfileId'
      AND is_nullable = 0)
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals] ALTER COLUMN [TalentProfileId] uniqueidentifier NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_WorkspaceProposals_JobPosts_JobPostId')
BEGIN
    EXEC(N'
        ALTER TABLE [dbo].[WorkspaceProposals]
        ADD CONSTRAINT [FK_WorkspaceProposals_JobPosts_JobPostId]
        FOREIGN KEY ([JobPostId]) REFERENCES [dbo].[JobPosts]([Id]);
    ');
END;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposals_UserId_TalentProfileId' AND has_filter = 0)
BEGIN
    DROP INDEX [IX_WorkspaceProposals_UserId_TalentProfileId] ON [dbo].[WorkspaceProposals];
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposals_UserId_TalentProfileId')
BEGIN
    CREATE UNIQUE INDEX [IX_WorkspaceProposals_UserId_TalentProfileId]
    ON [dbo].[WorkspaceProposals]([UserId], [TalentProfileId])
    WHERE [TalentProfileId] IS NOT NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposals_UserId_JobPostId')
BEGIN
    EXEC(N'
        CREATE UNIQUE INDEX [IX_WorkspaceProposals_UserId_JobPostId]
        ON [dbo].[WorkspaceProposals]([UserId], [JobPostId])
        WHERE [JobPostId] IS NOT NULL;
    ');
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposals_UserId_Status_CreatedAt')
BEGIN
    CREATE INDEX [IX_WorkspaceProposals_UserId_Status_CreatedAt] ON [dbo].[WorkspaceProposals]([UserId], [Status], [CreatedAt]);
END;

IF OBJECT_ID(N'[dbo].[WalletTransactions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WalletTransactions](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_WalletTransactions_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [Type] nvarchar(32) NOT NULL,
        [Title] nvarchar(160) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [Method] nvarchar(120) NULL,
        CONSTRAINT [FK_WalletTransactions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTransactions_UserId_Type_Status_CreatedAt')
BEGIN
    CREATE INDEX [IX_WalletTransactions_UserId_Type_Status_CreatedAt] ON [dbo].[WalletTransactions]([UserId], [Type], [Status], [CreatedAt]);
END;

IF OBJECT_ID(N'[dbo].[WorkspaceReviews]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WorkspaceReviews](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_WorkspaceReviews_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [Author] nvarchar(160) NOT NULL,
        [Project] nvarchar(160) NOT NULL,
        [Role] nvarchar(32) NOT NULL,
        [Rating] int NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [Comment] nvarchar(1200) NOT NULL,
        CONSTRAINT [FK_WorkspaceReviews_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceReviews_UserId_Status_CreatedAt')
BEGIN
    CREATE INDEX [IX_WorkspaceReviews_UserId_Status_CreatedAt] ON [dbo].[WorkspaceReviews]([UserId], [Status], [CreatedAt]);
END;

IF OBJECT_ID(N'[dbo].[UserSecurityPreferences]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserSecurityPreferences](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL CONSTRAINT [DF_UserSecurityPreferences_IsDeleted] DEFAULT 0,
        [UserId] nvarchar(450) NOT NULL,
        [TwoFactorEnabled] bit NOT NULL CONSTRAINT [DF_UserSecurityPreferences_TwoFactorEnabled] DEFAULT 0,
        [LoginAlerts] bit NOT NULL CONSTRAINT [DF_UserSecurityPreferences_LoginAlerts] DEFAULT 1,
        [SessionLock] bit NOT NULL CONSTRAINT [DF_UserSecurityPreferences_SessionLock] DEFAULT 0,
        CONSTRAINT [FK_UserSecurityPreferences_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserSecurityPreferences_UserId')
BEGIN
    CREATE UNIQUE INDEX [IX_UserSecurityPreferences_UserId] ON [dbo].[UserSecurityPreferences]([UserId]);
END;

IF COL_LENGTH(N'[dbo].[AspNetUsers]', N'SubscriptionPlan') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [SubscriptionPlan] int NOT NULL CONSTRAINT [DF_AspNetUsers_SubscriptionPlan] DEFAULT 0;
END;

IF COL_LENGTH(N'[dbo].[AspNetUsers]', N'SubscriptionActivatedAt') IS NULL
BEGIN
    ALTER TABLE [dbo].[AspNetUsers]
    ADD [SubscriptionActivatedAt] datetime2 NULL;
END;

IF COL_LENGTH(N'[dbo].[JobPosts]', N'ExpiresAt') IS NULL
BEGIN
    ALTER TABLE [dbo].[JobPosts]
    ADD [ExpiresAt] datetime2 NULL;
END;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_JobPosts_UserId_Status_Visibility')
AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_JobPosts_UserId_Status_Visibility_ExpiresAt')
BEGIN
    DROP INDEX [IX_JobPosts_UserId_Status_Visibility] ON [dbo].[JobPosts];
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_JobPosts_UserId_Status_Visibility_ExpiresAt')
BEGIN
    CREATE INDEX [IX_JobPosts_UserId_Status_Visibility_ExpiresAt] ON [dbo].[JobPosts]([UserId], [Status], [Visibility], [ExpiresAt]);
END;

IF COL_LENGTH(N'[dbo].[TalentProfiles]', N'BannerUrl') IS NULL
BEGIN
    ALTER TABLE [dbo].[TalentProfiles]
    ADD [BannerUrl] nvarchar(500) NULL;
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'Currency') IS NULL
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals]
    ADD [Currency] nvarchar(8) NOT NULL CONSTRAINT [DF_WorkspaceProposals_Currency] DEFAULT N'USD';
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'OrderNumber') IS NULL
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals]
    ADD [OrderNumber] nvarchar(40) NOT NULL CONSTRAINT [DF_WorkspaceProposals_OrderNumber] DEFAULT N'';
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsAccepted') IS NULL
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals]
    ADD [TermsAccepted] bit NOT NULL CONSTRAINT [DF_WorkspaceProposals_TermsAccepted] DEFAULT 0;
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsAcceptedAt') IS NULL
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals]
    ADD [TermsAcceptedAt] datetime2 NULL;
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsVersion') IS NULL
BEGIN
    ALTER TABLE [dbo].[WorkspaceProposals]
    ADD [TermsVersion] nvarchar(32) NOT NULL CONSTRAINT [DF_WorkspaceProposals_TermsVersion] DEFAULT N'v1';
END;

IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Currency') IS NULL
BEGIN
    ALTER TABLE [dbo].[WalletTransactions]
    ADD [Currency] nvarchar(8) NOT NULL CONSTRAINT [DF_WalletTransactions_Currency] DEFAULT N'USD';
END;

IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Reference') IS NULL
BEGIN
    ALTER TABLE [dbo].[WalletTransactions]
    ADD [Reference] nvarchar(80) NULL;
END;

IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Provider') IS NULL
BEGIN
    ALTER TABLE [dbo].[WalletTransactions]
    ADD [Provider] nvarchar(64) NULL;
END;

IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'ProviderReference') IS NULL
BEGIN
    ALTER TABLE [dbo].[WalletTransactions]
    ADD [ProviderReference] nvarchar(120) NULL;
END;

IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'MetadataJson') IS NULL
BEGIN
    ALTER TABLE [dbo].[WalletTransactions]
    ADD [MetadataJson] nvarchar(max) NULL;
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTransactions_Reference')
BEGIN
    CREATE INDEX [IX_WalletTransactions_Reference] ON [dbo].[WalletTransactions]([Reference]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTransactions_ProviderReference')
BEGIN
    CREATE INDEX [IX_WalletTransactions_ProviderReference] ON [dbo].[WalletTransactions]([ProviderReference]);
END;

IF OBJECT_ID(N'[dbo].[PasswordResetCodes]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PasswordResetCodes](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [UserId] nvarchar(450) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [Code] nvarchar(4) NOT NULL,
        [ResetToken] nvarchar(1024) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [IsUsed] bit NOT NULL,
        [UsedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [FK_PasswordResetCodes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PasswordResetCodes_Email_Code_IsUsed_ExpiresAt')
BEGIN
    CREATE INDEX [IX_PasswordResetCodes_Email_Code_IsUsed_ExpiresAt]
    ON [dbo].[PasswordResetCodes]([Email], [Code], [IsUsed], [ExpiresAt]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PasswordResetCodes_UserId_IsUsed_ExpiresAt')
BEGIN
    CREATE INDEX [IX_PasswordResetCodes_UserId_IsUsed_ExpiresAt]
    ON [dbo].[PasswordResetCodes]([UserId], [IsUsed], [ExpiresAt]);
END;

IF OBJECT_ID(N'[dbo].[WalletTopUpSessions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WalletTopUpSessions](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [UserId] nvarchar(450) NOT NULL,
        [WalletTransactionId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Currency] nvarchar(8) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [PaymentMethod] nvarchar(32) NOT NULL,
        [Provider] nvarchar(64) NOT NULL,
        [TransactionReference] nvarchar(80) NOT NULL,
        [ProviderReference] nvarchar(120) NULL,
        [ProviderTransactionId] nvarchar(120) NULL,
        [ProviderMetadataJson] nvarchar(max) NULL,
        [FailureReason] nvarchar(400) NULL,
        [ConfirmedAt] datetime2 NULL,
        [FailedAt] datetime2 NULL,
        [CanceledAt] datetime2 NULL,
        [CreditedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [FK_WalletTopUpSessions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_WalletTopUpSessions_WalletTransactions_WalletTransactionId] FOREIGN KEY ([WalletTransactionId]) REFERENCES [dbo].[WalletTransactions]([Id])
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTopUpSessions_UserId_Status_CreatedAt')
BEGIN
    CREATE INDEX [IX_WalletTopUpSessions_UserId_Status_CreatedAt]
    ON [dbo].[WalletTopUpSessions]([UserId], [Status], [CreatedAt]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTopUpSessions_WalletTransactionId')
BEGIN
    CREATE INDEX [IX_WalletTopUpSessions_WalletTransactionId]
    ON [dbo].[WalletTopUpSessions]([WalletTransactionId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTopUpSessions_TransactionReference')
BEGIN
    CREATE UNIQUE INDEX [IX_WalletTopUpSessions_TransactionReference]
    ON [dbo].[WalletTopUpSessions]([TransactionReference]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WalletTopUpSessions_ProviderReference')
BEGIN
    CREATE UNIQUE INDEX [IX_WalletTopUpSessions_ProviderReference]
    ON [dbo].[WalletTopUpSessions]([ProviderReference])
    WHERE [ProviderReference] IS NOT NULL;
END;

IF OBJECT_ID(N'[dbo].[WorkspaceProposalDocuments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[WorkspaceProposalDocuments](
        [Id] uniqueidentifier NOT NULL PRIMARY KEY,
        [WorkspaceProposalId] uniqueidentifier NOT NULL,
        [AppMediaId] uniqueidentifier NULL,
        [TemplateVersion] nvarchar(64) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [FileName] nvarchar(260) NOT NULL,
        [PayloadJson] nvarchar(max) NULL,
        [ErrorMessage] nvarchar(2000) NULL,
        [GeneratedAt] datetime2 NULL,
        [GeneratedByUserId] nvarchar(450) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [FK_WorkspaceProposalDocuments_AppMedias_AppMediaId] FOREIGN KEY ([AppMediaId]) REFERENCES [dbo].[AppMedias]([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_WorkspaceProposalDocuments_WorkspaceProposals_WorkspaceProposalId] FOREIGN KEY ([WorkspaceProposalId]) REFERENCES [dbo].[WorkspaceProposals]([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposalDocuments_AppMediaId')
BEGIN
    CREATE INDEX [IX_WorkspaceProposalDocuments_AppMediaId]
    ON [dbo].[WorkspaceProposalDocuments]([AppMediaId]);
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposalDocuments_WorkspaceProposalId_Status_CreatedAt')
BEGIN
    CREATE INDEX [IX_WorkspaceProposalDocuments_WorkspaceProposalId_Status_CreatedAt]
    ON [dbo].[WorkspaceProposalDocuments]([WorkspaceProposalId], [Status], [CreatedAt]);
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'Currency') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE [dbo].[WorkspaceProposals]
        SET [Currency] = N''USD''
        WHERE NULLIF(LTRIM(RTRIM([Currency])), N'''') IS NULL;
    ');
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsVersion') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE [dbo].[WorkspaceProposals]
        SET [TermsVersion] = N''v1''
        WHERE NULLIF(LTRIM(RTRIM([TermsVersion])), N'''') IS NULL;
    ');
END;

IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'OrderNumber') IS NOT NULL
BEGIN
    EXEC(N'
        UPDATE [dbo].[WorkspaceProposals]
        SET [OrderNumber] = CONCAT(
            N''ORD-'',
            CONVERT(char(8), GETUTCDATE(), 112),
            N''-'',
            RIGHT(REPLACE(CONVERT(nvarchar(36), [Id]), N''-'', N''''), 12)
        )
        WHERE NULLIF(LTRIM(RTRIM([OrderNumber])), N'''') IS NULL;
    ');
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_WorkspaceProposals_OrderNumber')
BEGIN
    CREATE UNIQUE INDEX [IX_WorkspaceProposals_OrderNumber]
    ON [dbo].[WorkspaceProposals]([OrderNumber]);
END;
""";

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }
}
