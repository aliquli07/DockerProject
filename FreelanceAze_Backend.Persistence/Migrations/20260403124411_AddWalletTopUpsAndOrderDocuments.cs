using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelanceAze_Backend.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWalletTopUpsAndOrderDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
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
                
                IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'Currency') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WorkspaceProposals] ADD [Currency] nvarchar(8) NOT NULL CONSTRAINT [DF_WorkspaceProposals_Currency] DEFAULT N'USD';
                END;
                
                IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'OrderNumber') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WorkspaceProposals] ADD [OrderNumber] nvarchar(40) NOT NULL CONSTRAINT [DF_WorkspaceProposals_OrderNumber] DEFAULT N'';
                END;
                
                IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsAccepted') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WorkspaceProposals] ADD [TermsAccepted] bit NOT NULL CONSTRAINT [DF_WorkspaceProposals_TermsAccepted] DEFAULT 0;
                END;
                
                IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsAcceptedAt') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WorkspaceProposals] ADD [TermsAcceptedAt] datetime2 NULL;
                END;
                
                IF COL_LENGTH(N'[dbo].[WorkspaceProposals]', N'TermsVersion') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WorkspaceProposals] ADD [TermsVersion] nvarchar(32) NOT NULL CONSTRAINT [DF_WorkspaceProposals_TermsVersion] DEFAULT N'';
                END;
                """);

            migrationBuilder.Sql(
                """
                UPDATE [dbo].[WorkspaceProposals]
                SET [Currency] = N'USD'
                WHERE NULLIF(LTRIM(RTRIM([Currency])), N'') IS NULL;

                UPDATE [dbo].[WorkspaceProposals]
                SET [TermsVersion] = N'v1'
                WHERE NULLIF(LTRIM(RTRIM([TermsVersion])), N'') IS NULL;

                UPDATE [dbo].[WorkspaceProposals]
                SET [OrderNumber] = CONCAT(
                    N'ORD-',
                    CONVERT(char(8), GETUTCDATE(), 112),
                    N'-',
                    RIGHT(REPLACE(CONVERT(nvarchar(36), [Id]), N'-', N''), 12)
                )
                WHERE NULLIF(LTRIM(RTRIM([OrderNumber])), N'') IS NULL;
                """);

            migrationBuilder.Sql(
                """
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
                
                IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Currency') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WalletTransactions] ADD [Currency] nvarchar(8) NOT NULL CONSTRAINT [DF_WalletTransactions_Currency] DEFAULT N'';
                END;
                
                IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'MetadataJson') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WalletTransactions] ADD [MetadataJson] nvarchar(max) NULL;
                END;
                
                IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Provider') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WalletTransactions] ADD [Provider] nvarchar(64) NULL;
                END;
                
                IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'ProviderReference') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WalletTransactions] ADD [ProviderReference] nvarchar(120) NULL;
                END;
                
                IF COL_LENGTH(N'[dbo].[WalletTransactions]', N'Reference') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[WalletTransactions] ADD [Reference] nvarchar(80) NULL;
                END;
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[dbo].[PasswordResetCodes]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[PasswordResetCodes](
                        [Id] uniqueidentifier NOT NULL,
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
                        CONSTRAINT [PK_PasswordResetCodes] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_PasswordResetCodes_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
                    );
                END;
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[dbo].[WalletTopUpSessions]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[WalletTopUpSessions](
                        [Id] uniqueidentifier NOT NULL,
                        [UserId] nvarchar(450) NOT NULL,
                        [WalletTransactionId] uniqueidentifier NOT NULL,
                        [Amount] decimal(18,2) NOT NULL,
                        [Currency] nvarchar(8) NOT NULL CONSTRAINT [DF_WalletTopUpSessions_Currency] DEFAULT N'USD',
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
                        CONSTRAINT [PK_WalletTopUpSessions] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_WalletTopUpSessions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[AspNetUsers]([Id]) ON DELETE CASCADE,
                        CONSTRAINT [FK_WalletTopUpSessions_WalletTransactions_WalletTransactionId] FOREIGN KEY ([WalletTransactionId]) REFERENCES [dbo].[WalletTransactions]([Id])
                    );
                END;
                """);

            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[dbo].[WorkspaceProposalDocuments]', N'U') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[WorkspaceProposalDocuments](
                        [Id] uniqueidentifier NOT NULL,
                        [WorkspaceProposalId] uniqueidentifier NOT NULL,
                        [AppMediaId] uniqueidentifier NULL,
                        [TemplateVersion] nvarchar(32) NOT NULL,
                        [Status] nvarchar(32) NOT NULL,
                        [FileName] nvarchar(260) NOT NULL,
                        [PayloadJson] nvarchar(max) NULL,
                        [ErrorMessage] nvarchar(600) NULL,
                        [GeneratedAt] datetime2 NULL,
                        [GeneratedByUserId] nvarchar(450) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        [UpdatedAt] datetime2 NULL,
                        [IsDeleted] bit NOT NULL,
                        CONSTRAINT [PK_WorkspaceProposalDocuments] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_WorkspaceProposalDocuments_AppMedias_AppMediaId] FOREIGN KEY ([AppMediaId]) REFERENCES [dbo].[AppMedias]([Id]) ON DELETE SET NULL,
                        CONSTRAINT [FK_WorkspaceProposalDocuments_WorkspaceProposals_WorkspaceProposalId] FOREIGN KEY ([WorkspaceProposalId]) REFERENCES [dbo].[WorkspaceProposals]([Id]) ON DELETE CASCADE
                    );
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WorkspaceProposals_OrderNumber' AND object_id = OBJECT_ID(N'[dbo].[WorkspaceProposals]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_WorkspaceProposals_OrderNumber] ON [dbo].[WorkspaceProposals]([OrderNumber]);
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTransactions_ProviderReference' AND object_id = OBJECT_ID(N'[dbo].[WalletTransactions]'))
                BEGIN
                    CREATE INDEX [IX_WalletTransactions_ProviderReference] ON [dbo].[WalletTransactions]([ProviderReference]);
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTransactions_Reference' AND object_id = OBJECT_ID(N'[dbo].[WalletTransactions]'))
                BEGIN
                    CREATE INDEX [IX_WalletTransactions_Reference] ON [dbo].[WalletTransactions]([Reference]);
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PasswordResetCodes_Email_Code_IsUsed_ExpiresAt')
                BEGIN
                    CREATE INDEX [IX_PasswordResetCodes_Email_Code_IsUsed_ExpiresAt]
                    ON [dbo].[PasswordResetCodes]([Email], [Code], [IsUsed], [ExpiresAt]);
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_PasswordResetCodes_UserId_IsUsed_ExpiresAt')
                BEGIN
                    CREATE INDEX [IX_PasswordResetCodes_UserId_IsUsed_ExpiresAt]
                    ON [dbo].[PasswordResetCodes]([UserId], [IsUsed], [ExpiresAt]);
                END;
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTopUpSessions_ProviderReference' AND object_id = OBJECT_ID(N'[dbo].[WalletTopUpSessions]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_WalletTopUpSessions_ProviderReference]
                    ON [dbo].[WalletTopUpSessions]([ProviderReference])
                    WHERE [ProviderReference] IS NOT NULL;
                END;
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTopUpSessions_TransactionReference' AND object_id = OBJECT_ID(N'[dbo].[WalletTopUpSessions]'))
                BEGIN
                    CREATE UNIQUE INDEX [IX_WalletTopUpSessions_TransactionReference]
                    ON [dbo].[WalletTopUpSessions]([TransactionReference]);
                END;
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTopUpSessions_UserId_Status_CreatedAt' AND object_id = OBJECT_ID(N'[dbo].[WalletTopUpSessions]'))
                BEGIN
                    CREATE INDEX [IX_WalletTopUpSessions_UserId_Status_CreatedAt]
                    ON [dbo].[WalletTopUpSessions]([UserId], [Status], [CreatedAt]);
                END;
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WalletTopUpSessions_WalletTransactionId' AND object_id = OBJECT_ID(N'[dbo].[WalletTopUpSessions]'))
                BEGIN
                    CREATE INDEX [IX_WalletTopUpSessions_WalletTransactionId]
                    ON [dbo].[WalletTopUpSessions]([WalletTransactionId]);
                END;
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WorkspaceProposalDocuments_AppMediaId' AND object_id = OBJECT_ID(N'[dbo].[WorkspaceProposalDocuments]'))
                BEGIN
                    CREATE INDEX [IX_WorkspaceProposalDocuments_AppMediaId]
                    ON [dbo].[WorkspaceProposalDocuments]([AppMediaId]);
                END;
                
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_WorkspaceProposalDocuments_WorkspaceProposalId_Status_CreatedAt' AND object_id = OBJECT_ID(N'[dbo].[WorkspaceProposalDocuments]'))
                BEGIN
                    CREATE INDEX [IX_WorkspaceProposalDocuments_WorkspaceProposalId_Status_CreatedAt]
                    ON [dbo].[WorkspaceProposalDocuments]([WorkspaceProposalId], [Status], [CreatedAt]);
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF OBJECT_ID(N'[dbo].[PasswordResetCodes]', N'U') IS NOT NULL
                BEGIN
                    DROP TABLE [dbo].[PasswordResetCodes];
                END;
                """);

            migrationBuilder.DropTable(
                name: "WalletTopUpSessions");

            migrationBuilder.DropTable(
                name: "WorkspaceProposalDocuments");

            migrationBuilder.DropIndex(
                name: "IX_WorkspaceProposals_OrderNumber",
                table: "WorkspaceProposals");

            migrationBuilder.DropIndex(
                name: "IX_WalletTransactions_ProviderReference",
                table: "WalletTransactions");

            migrationBuilder.DropIndex(
                name: "IX_WalletTransactions_Reference",
                table: "WalletTransactions");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "WorkspaceProposals");

            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "WorkspaceProposals");

            migrationBuilder.DropColumn(
                name: "TermsAccepted",
                table: "WorkspaceProposals");

            migrationBuilder.DropColumn(
                name: "TermsAcceptedAt",
                table: "WorkspaceProposals");

            migrationBuilder.DropColumn(
                name: "TermsVersion",
                table: "WorkspaceProposals");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "WalletTransactions");

            migrationBuilder.DropColumn(
                name: "MetadataJson",
                table: "WalletTransactions");

            migrationBuilder.DropColumn(
                name: "Provider",
                table: "WalletTransactions");

            migrationBuilder.DropColumn(
                name: "ProviderReference",
                table: "WalletTransactions");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "WalletTransactions");
        }
    }
}
