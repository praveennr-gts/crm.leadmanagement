marketIF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CrossMarketing_Listings'
		)
	CREATE TABLE CrossMarketing_Listings (
		IdCrossMarketingListing INT IDENTITY(1, 1) PRIMARY KEY
		,IdWebsite INT
		,IdAppUser INT
		,IdListing VARCHAR(30)
		,IsSharedGlobally BIT
		,LastEBlastDate DATETIME
		,FOREIGN KEY (IdAppUser) REFERENCES AppUser(IdAppUser)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CrossMarketing_Listings_Users'
		)
	CREATE TABLE CrossMarketing_Listings_Users (
		IdCrossMarketingListing INT
		,IdAppUser INT
		,PRIMARY KEY (
			IdCrossMarketingListing
			,IdAppUser
			)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates'
		)
	CREATE TABLE Templates (
		IdTemplate INT IDENTITY(1, 1) PRIMARY KEY
		,IdWebsite INT
		,NAME NVARCHAR(200)
		,TemplatePath NVARCHAR(500)
		,Content NVARCHAR(MAX)
		,PreviewImageUrl NVARCHAR(500)
		,ShouldGeneratePreviewImage BIT
		,DateCreated DATETIME
		,DateUpdated DATETIME
		,CreatedBy INT FOREIGN KEY REFERENCES AppUser(IdAppUser)
		,UpdatedBy INT FOREIGN KEY REFERENCES AppUser(IdAppUser)
		,ForPrint BIT
		,ForEmail BIT
		,IsPredefined BIT
		)

	GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'TemplatesTags'
		)
	CREATE TABLE TemplatesTags (
		IdTemplateTag INT PRIMARY KEY
		,NAME NVARCHAR(200)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Templates_TemplateTags'
		)
	CREATE TABLE Templates_TemplateTags (
		IdTemplate INT FOREIGN KEY REFERENCES Templates(IdTemplate)
		,IdTemplateTag INT FOREIGN KEY REFERENCES TemplatesTags(IdTemplateTag)
		,PRIMARY KEY (
			IdTemplate
			,IdTemplateTag
			)
		)
GO
IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CrossMarketing_Website_Templates'
		)
	CREATE TABLE CrossMarketing_Website_Templates (
		[IdWebsite] [int] NOT NULL,
		[IdTemplate] [int] NOT NULL FOREIGN KEY REFERENCES Templates(IdTemplate),
	 CONSTRAINT [PK_CrossMarketing_Website_Templates] PRIMARY KEY CLUSTERED 
	(
		[IdWebsite] ASC,
		[IdTemplate] ASC 
	)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	) ON [PRIMARY]
	GO
