/* =====================================================================
   02_Schema_and_SeedData.sql  (dotnet ef migrations script --idempotent ile üretilmiştir)
   Nerede çalıştırılır : SSMS → NesraTekinPortfolioDb seçili → New Query (veya sqlcmd -I)
   Ne yapar           : Tabloları, ilişkileri, indexleri ve başlangıç verilerini oluşturur.
   Güvenlidir         : İdempotenttir; daha önce uygulanmış adımları atlar, veri silmez.
   ===================================================================== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Abouts] (
        [AboutID] int NOT NULL IDENTITY,
        [AboutTitle] nvarchar(150) NOT NULL,
        [AboutDescription] nvarchar(4000) NOT NULL,
        [AboutAge] nvarchar(50) NULL,
        [AboutMail] nvarchar(150) NULL,
        [AboutPhone] nvarchar(30) NULL,
        [AboutAddress] nvarchar(250) NULL,
        [AboutImageUrl] nvarchar(500) NULL,
        CONSTRAINT [PK_Abouts] PRIMARY KEY ([AboutID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(100) NULL,
        [LastLoginAt] datetime2 NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Certificates] (
        [CertificateID] int NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Issuer] nvarchar(200) NOT NULL,
        [IssueDate] nvarchar(50) NULL,
        [CredentialUrl] nvarchar(500) NULL,
        [ImageUrl] nvarchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Certificates] PRIMARY KEY ([CertificateID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Contacts] (
        [ContactID] int NOT NULL IDENTITY,
        [ContactTitle] nvarchar(150) NOT NULL,
        [ContactDescription] nvarchar(1000) NULL,
        [ContactMail] nvarchar(150) NULL,
        [ContactPhone] nvarchar(30) NULL,
        [ContactLocation] nvarchar(250) NULL,
        CONSTRAINT [PK_Contacts] PRIMARY KEY ([ContactID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Educations] (
        [EducationID] int NOT NULL IDENTITY,
        [School] nvarchar(200) NOT NULL,
        [Degree] nvarchar(200) NOT NULL,
        [Period] nvarchar(100) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Educations] PRIMARY KEY ([EducationID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Experiences] (
        [ExperienceID] int NOT NULL IDENTITY,
        [ExperienceTitle] nvarchar(150) NOT NULL,
        [ExperienceCompany] nvarchar(150) NOT NULL,
        [ExperienceDate] nvarchar(100) NOT NULL,
        [ExperienceDescription] nvarchar(2000) NULL,
        [ExperienceImageUrl] nvarchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Experiences] PRIMARY KEY ([ExperienceID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Features] (
        [FeatureID] int NOT NULL IDENTITY,
        [FeatureHeader] nvarchar(150) NOT NULL,
        [FeatureName] nvarchar(100) NOT NULL,
        [FeatureTitle] nvarchar(300) NULL,
        [FeatureImageUrl] nvarchar(500) NULL,
        CONSTRAINT [PK_Features] PRIMARY KEY ([FeatureID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Messages] (
        [MessageID] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Mail] nvarchar(150) NOT NULL,
        [Subject] nvarchar(150) NULL,
        [Content] nvarchar(4000) NOT NULL,
        [Date] datetime2 NOT NULL DEFAULT (SYSUTCDATETIME()),
        [IsRead] bit NOT NULL,
        CONSTRAINT [PK_Messages] PRIMARY KEY ([MessageID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Portfolios] (
        [PortfolioID] int NOT NULL IDENTITY,
        [PortfolioName] nvarchar(150) NOT NULL,
        [PortfolioPlatform] nvarchar(250) NULL,
        [PortfolioDescription] nvarchar(4000) NULL,
        [PortfolioImageUrl] nvarchar(500) NULL,
        [PortfolioProjectUrl] nvarchar(500) NULL,
        [PortfolioSourceUrl] nvarchar(500) NULL,
        [PortfolioStatus] bit NOT NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Portfolios] PRIMARY KEY ([PortfolioID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Services] (
        [ServiceID] int NOT NULL IDENTITY,
        [ServiceTitle] nvarchar(150) NOT NULL,
        [ServiceDescription] nvarchar(500) NULL,
        [ServiceImageUrl] nvarchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Services] PRIMARY KEY ([ServiceID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [SiteSettings] (
        [SiteSettingID] int NOT NULL IDENTITY,
        [SiteTitle] nvarchar(70) NOT NULL,
        [MetaDescription] nvarchar(170) NULL,
        [MetaKeywords] nvarchar(250) NULL,
        [SiteUrl] nvarchar(200) NULL,
        [OgImageUrl] nvarchar(500) NULL,
        [JobTitle] nvarchar(150) NULL,
        [FooterText] nvarchar(250) NULL,
        [ServicesIntro] nvarchar(500) NULL,
        [SkillsIntro] nvarchar(500) NULL,
        [GoogleSiteVerification] nvarchar(100) NULL,
        [CvFileUrl] nvarchar(500) NULL,
        [CvDownloadName] nvarchar(100) NULL,
        [CvUpdatedAt] datetime2 NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_SiteSettings] PRIMARY KEY ([SiteSettingID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Skills] (
        [SkillID] int NOT NULL IDENTITY,
        [SkillTitle] nvarchar(100) NOT NULL,
        [SkillValue] int NOT NULL,
        [SkillCategory] nvarchar(100) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Skills] PRIMARY KEY ([SkillID]),
        CONSTRAINT [CK_Skills_SkillValue] CHECK ([SkillValue] BETWEEN 0 AND 100)
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [SocialMedias] (
        [SocialMediaID] int NOT NULL IDENTITY,
        [SocialMediaName] nvarchar(50) NOT NULL,
        [SocialMediaUrl] nvarchar(500) NOT NULL,
        [SocialMediaIcon] nvarchar(60) NOT NULL,
        [SocialMediaStatus] bit NOT NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_SocialMedias] PRIMARY KEY ([SocialMediaID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [Testimonials] (
        [TestimonialID] int NOT NULL IDENTITY,
        [TestimonialClientName] nvarchar(100) NOT NULL,
        [TestimonialTitle] nvarchar(150) NULL,
        [TestimonialCompany] nvarchar(150) NULL,
        [TestimonialComment] nvarchar(1500) NOT NULL,
        [TestimonialImageUrl] nvarchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_Testimonials] PRIMARY KEY ([TestimonialID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE TABLE [PortfolioImages] (
        [PortfolioImageID] int NOT NULL IDENTITY,
        [PortfolioID] int NOT NULL,
        [ImageUrl] nvarchar(500) NOT NULL,
        [Caption] nvarchar(250) NULL,
        [DisplayOrder] int NOT NULL,
        CONSTRAINT [PK_PortfolioImages] PRIMARY KEY ([PortfolioImageID]),
        CONSTRAINT [FK_PortfolioImages_Portfolios_PortfolioID] FOREIGN KEY ([PortfolioID]) REFERENCES [Portfolios] ([PortfolioID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'AboutID', N'AboutAddress', N'AboutAge', N'AboutDescription', N'AboutImageUrl', N'AboutMail', N'AboutPhone', N'AboutTitle') AND [object_id] = OBJECT_ID(N'[Abouts]'))
        SET IDENTITY_INSERT [Abouts] ON;
    EXEC(N'INSERT INTO [Abouts] ([AboutID], [AboutAddress], [AboutAge], [AboutDescription], [AboutImageUrl], [AboutMail], [AboutPhone], [AboutTitle])
    VALUES (1, NULL, NULL, N''I am Nesra Tekin, a web and mobile application developer. You can update this text, your contact details and your profile photo from the admin panel.'', N''/Template/images/nesra.jpeg'', NULL, NULL, N''About Me'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'AboutID', N'AboutAddress', N'AboutAge', N'AboutDescription', N'AboutImageUrl', N'AboutMail', N'AboutPhone', N'AboutTitle') AND [object_id] = OBJECT_ID(N'[Abouts]'))
        SET IDENTITY_INSERT [Abouts] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ContactID', N'ContactDescription', N'ContactLocation', N'ContactMail', N'ContactPhone', N'ContactTitle') AND [object_id] = OBJECT_ID(N'[Contacts]'))
        SET IDENTITY_INSERT [Contacts] ON;
    EXEC(N'INSERT INTO [Contacts] ([ContactID], [ContactDescription], [ContactLocation], [ContactMail], [ContactPhone], [ContactTitle])
    VALUES (1, N''Feel free to reach out using the form or the contact details below.'', NULL, NULL, NULL, N''Let''''s work together'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'ContactID', N'ContactDescription', N'ContactLocation', N'ContactMail', N'ContactPhone', N'ContactTitle') AND [object_id] = OBJECT_ID(N'[Contacts]'))
        SET IDENTITY_INSERT [Contacts] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FeatureID', N'FeatureHeader', N'FeatureImageUrl', N'FeatureName', N'FeatureTitle') AND [object_id] = OBJECT_ID(N'[Features]'))
        SET IDENTITY_INSERT [Features] ON;
    EXEC(N'INSERT INTO [Features] ([FeatureID], [FeatureHeader], [FeatureImageUrl], [FeatureName], [FeatureTitle])
    VALUES (1, N''I''''m Nesra Tekin'', N''/Template/images/illustrations/1695222229564-removebg-preview.png'', N''Nesra Tekin'', N''Web Developer & Mobile Application Developer'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'FeatureID', N'FeatureHeader', N'FeatureImageUrl', N'FeatureName', N'FeatureTitle') AND [object_id] = OBJECT_ID(N'[Features]'))
        SET IDENTITY_INSERT [Features] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SiteSettingID', N'CvDownloadName', N'CvFileUrl', N'CvUpdatedAt', N'FooterText', N'GoogleSiteVerification', N'JobTitle', N'MetaDescription', N'MetaKeywords', N'OgImageUrl', N'ServicesIntro', N'SiteTitle', N'SiteUrl', N'SkillsIntro', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[SiteSettings]'))
        SET IDENTITY_INSERT [SiteSettings] ON;
    EXEC(N'INSERT INTO [SiteSettings] ([SiteSettingID], [CvDownloadName], [CvFileUrl], [CvUpdatedAt], [FooterText], [GoogleSiteVerification], [JobTitle], [MetaDescription], [MetaKeywords], [OgImageUrl], [ServicesIntro], [SiteTitle], [SiteUrl], [SkillsIntro], [UpdatedAt])
    VALUES (1, N''Nesra_Tekin_CV.pdf'', NULL, NULL, N''Web Developer & Mobile Application Developer'', NULL, N''Web & Mobile Application Developer'', N''Portfolio of Nesra Tekin, web and mobile application developer: projects, skills, experience and contact information.'', N''Nesra Tekin, web developer, mobile application developer, ASP.NET Core, portfolio'', N''/Template/images/nesra.jpeg'', N''I build reliable, maintainable web and mobile applications, from database design to user interface.'', N''Nesra Tekin | Web & Mobile Application Developer'', NULL, N''I am a quick learner and specialize in the skills required for web application development and product design.'', ''2026-12-12T00:00:00.0000000Z'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SiteSettingID', N'CvDownloadName', N'CvFileUrl', N'CvUpdatedAt', N'FooterText', N'GoogleSiteVerification', N'JobTitle', N'MetaDescription', N'MetaKeywords', N'OgImageUrl', N'ServicesIntro', N'SiteTitle', N'SiteUrl', N'SkillsIntro', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[SiteSettings]'))
        SET IDENTITY_INSERT [SiteSettings] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SocialMediaID', N'DisplayOrder', N'SocialMediaIcon', N'SocialMediaName', N'SocialMediaStatus', N'SocialMediaUrl') AND [object_id] = OBJECT_ID(N'[SocialMedias]'))
        SET IDENTITY_INSERT [SocialMedias] ON;
    EXEC(N'INSERT INTO [SocialMedias] ([SocialMediaID], [DisplayOrder], [SocialMediaIcon], [SocialMediaName], [SocialMediaStatus], [SocialMediaUrl])
    VALUES (1, 1, N''fab fa-github'', N''GitHub'', CAST(1 AS bit), N''https://github.com/nesratekin''),
    (2, 2, N''fab fa-linkedin'', N''LinkedIn'', CAST(1 AS bit), N''https://tr.linkedin.com/in/nesra-tekin-60a404259''),
    (3, 3, N''fab fa-instagram'', N''Instagram'', CAST(1 AS bit), N''https://www.instagram.com/nesra.tekin'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'SocialMediaID', N'DisplayOrder', N'SocialMediaIcon', N'SocialMediaName', N'SocialMediaStatus', N'SocialMediaUrl') AND [object_id] = OBJECT_ID(N'[SocialMedias]'))
        SET IDENTITY_INSERT [SocialMedias] OFF;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Certificates_DisplayOrder] ON [Certificates] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Educations_DisplayOrder] ON [Educations] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Experiences_DisplayOrder] ON [Experiences] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Messages_Date] ON [Messages] ([Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Messages_IsRead_Date] ON [Messages] ([IsRead], [Date]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PortfolioImages_PortfolioID_DisplayOrder] ON [PortfolioImages] ([PortfolioID], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Portfolios_PortfolioStatus_DisplayOrder] ON [Portfolios] ([PortfolioStatus], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Services_DisplayOrder] ON [Services] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Skills_SkillCategory_DisplayOrder] ON [Skills] ([SkillCategory], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SocialMedias_SocialMediaStatus_DisplayOrder] ON [SocialMedias] ([SocialMediaStatus], [DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Testimonials_DisplayOrder] ON [Testimonials] ([DisplayOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132549_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212132549_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212135910_SiteTitleNesraTekin'
)
BEGIN
    EXEC(N'UPDATE [SiteSettings] SET [SiteTitle] = N''Nesra Tekin''
    WHERE [SiteSettingID] = 1;
    SELECT @@ROWCOUNT');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212135910_SiteTitleNesraTekin'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212135910_SiteTitleNesraTekin', N'10.0.16');
END;

COMMIT;
GO

