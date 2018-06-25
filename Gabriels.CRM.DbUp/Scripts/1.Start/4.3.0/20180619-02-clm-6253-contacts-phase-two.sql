IF EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Contact_ContactTypes'
                 AND COLUMN_NAME = 'IsLeadType')
Begin

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF__Contact_C__IsLea__7445D716]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[Contact_ContactTypes] DROP CONSTRAINT [DF__Contact_C__IsLea__7445D716]
END

IF  EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[DF__Contact_C__IsLea__3AEC92D2]') AND type = 'D')
BEGIN
ALTER TABLE [dbo].[Contact_ContactTypes] DROP CONSTRAINT [DF__Contact_C__IsLea__3AEC92D2]
END

UPDATE [Contact_ContactTypes] SET LeadType = null where LeadType = '0'

EXEC sp_rename 'Contact_ContactTypes.IsLeadType', 'LeadType', 'COLUMN';

alter table Contact_ContactTypes alter column LeadType  [nvarchar](40) NULL

End
Go



Update Contact_ContactTypes set Name='Residential Buyer',LeadType='Residential' Where name='Buyer/Lead'
Go

IF NOT Exists(Select 1 from Contact_ContactTypes where name='Commercial Buyer')
Insert into Contact_ContactTypes values('Commercial Buyer','Commercial')
Go
IF NOT Exists(Select 1 from Contact_ContactTypes where name='Residential Buyer')
Insert into Contact_ContactTypes values('Residential Buyer','Residential')
Go

UPDATE [Contact_ContactTypes] SET LeadType = null where LeadType = '0'

Update Configuration_Website_ContactTypes set Name='Residential Buyer' Where name='Buyer/Lead'
Go

IF NOT Exists(Select 1 from Configuration_Website_ContactTypes where name='Commercial Buyer' and idwebsite=0)
Insert into Configuration_Website_ContactTypes(IdWebsite,IdContactType,Name,Enabled)
Select 0,(Select idcontacttype from Contact_ContactTypes where name='Commercial Buyer'),'Commercial Buyer',1
Go

select * from Contact_ContactTypes


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Configuration_PropertyType' AND type = 'U')
CREATE TABLE [dbo].[Configuration_PropertyType](
	[IdPropertyType] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPropertyType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
Go


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Configuration_LifeStyle' AND type = 'U')
CREATE TABLE [dbo].[Configuration_LifeStyle](
	[IdLifeStyle] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdLifeStyle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Configuration_Channel' AND type = 'U')
CREATE TABLE [dbo].[Configuration_Channel](
	[IdChannel] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdChannel] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Configuration_ClientCustomerType' AND type = 'U')
Begin
CREATE TABLE [dbo].[Configuration_ClientCustomerType](
	[IdClientCustomerType] [int] NOT NULL,
	[IdWebsite] [int] NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdClientCustomerType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[Configuration_ClientCustomerType] ADD  DEFAULT ((0)) FOR [IdWebsite]
End

Go


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Configuration_PropertyDescriptionType' AND type = 'U')
CREATE TABLE [dbo].[Configuration_PropertyDescriptionType](
	[IdPropertyDescriptionType] [int] NOT NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPropertyDescriptionType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactLocation' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactLocation](
	[IdContactLocation] [int] IDENTITY(1,1) NOT NULL,
	[IdContact] [int] NULL,
	[Name] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContactLocation] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]


ALTER TABLE [dbo].[ContactLocation]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])
END
GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactArea' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactArea](
	[IdContactArea] [int] IDENTITY(1,1) NOT NULL,
	[IdContact] [int] NULL,
	[Name] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContactArea] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactArea]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])

END
GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactPropertyType' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactPropertyType](
	[IdContact] [int] NOT NULL,
	[IdPropertyType] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC,
	[IdPropertyType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactPropertyType]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])


ALTER TABLE [dbo].[ContactPropertyType]  WITH CHECK ADD FOREIGN KEY([IdPropertyType])
REFERENCES [dbo].[Configuration_PropertyType] ([IdPropertyType])

End
GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactLifeStyle' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactLifeStyle](
	[IdContact] [int] NOT NULL,
	[IdLifeStyle] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC,
	[IdLifeStyle] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactLifeStyle]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])


ALTER TABLE [dbo].[ContactLifeStyle]  WITH CHECK ADD FOREIGN KEY([IdLifeStyle])
REFERENCES [dbo].[Configuration_LifeStyle] ([IdLifeStyle])

End


GO

IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactChannel' AND type = 'U')
Begin
CREATE TABLE [dbo].[ContactChannel](
	[IdContact] [int] NOT NULL,
	[IdChannel] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC,
	[IdChannel] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactChannel]  WITH CHECK ADD FOREIGN KEY([IdChannel])
REFERENCES [dbo].[Configuration_Channel] ([IdChannel])


ALTER TABLE [dbo].[ContactChannel]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])
END

GO

IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactClientCustomerType' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactClientCustomerType](
	[IdContact] [int] NOT NULL,
	[IdClientCustomerType] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC,
	[IdClientCustomerType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactClientCustomerType]  WITH CHECK ADD FOREIGN KEY([IdClientCustomerType])
REFERENCES [dbo].[Configuration_ClientCustomerType] ([IdClientCustomerType])


ALTER TABLE [dbo].[ContactClientCustomerType]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])
END

GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactPropertyDescriptionType' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactPropertyDescriptionType](
	[IdContact] [int] NOT NULL,
	[IdPropertyDescriptionType] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC,
	[IdPropertyDescriptionType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactPropertyDescriptionType]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])

ALTER TABLE [dbo].[ContactPropertyDescriptionType]  WITH CHECK ADD FOREIGN KEY([IdPropertyDescriptionType])
REFERENCES [dbo].[Configuration_PropertyDescriptionType] ([IdPropertyDescriptionType])
END

GO


IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactAddressTVP')
CREATE TYPE [dbo].[ContactAddressTVP] AS TABLE(
	[IdContactAddress] [int] NULL,
	[Address1] [varchar](150) NULL,
	[Address2] [varchar](150) NULL,
	[City] [varchar](50) NULL,
	[State] [varchar](50) NULL,
	[Zip] [varchar](20) NULL,
	[Country] [varchar](30) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactAreaTVP')
CREATE TYPE [dbo].[ContactAreaTVP] AS TABLE(
	[IdContactArea] [int] NULL,
	[Name] [varchar](50) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactChannelTVP')
CREATE TYPE [dbo].[ContactChannelTVP] AS TABLE(
	[IdChannel] [int] NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactClientCustomerTypeTVP')
CREATE TYPE [dbo].[ContactClientCustomerTypeTVP] AS TABLE(
	[IdClientCustomerType] [int] NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactEmailTVP')
CREATE TYPE [dbo].[ContactEmailTVP] AS TABLE(
	[IdContactEmail] [int] NULL,
	[Email] [varchar](100) NOT NULL,
	[Verified] [bit] NULL,
	[Primary] [bit] NULL,
	[Action] [varchar](20) NULL,
	PRIMARY KEY CLUSTERED 
(
	[Email] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO


IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactFamilyMemberTVP')
CREATE TYPE [dbo].[ContactFamilyMemberTVP] AS TABLE(
	[IdContactFamilyMember] [int] NULL,
	[Name] [varchar](32) NULL,
	[IdContactRelationshipType] [int] NULL,
	[Birthday] [date] NULL,
	[Notes] [varchar](max) NULL,
	[Action] [varchar](20) NULL
)
GO


IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactLifeStyleTVP')
CREATE TYPE [dbo].[ContactLifeStyleTVP] AS TABLE(
	[IdLifeStyle] [int] NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactListingTVP')
CREATE TYPE [dbo].[ContactListingTVP] AS TABLE(
	[IdListing] [varchar](30) NULL,
	[ListingAddress] [varchar](200) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactLocationTVP')
CREATE TYPE [dbo].[ContactLocationTVP] AS TABLE(
	[IdContactLocation] [int] NULL,
	[Name] [varchar](50) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactNoteTVP')
CREATE TYPE [dbo].[ContactNoteTVP] AS TABLE(
	[IdContactNote] [int] NULL,
	[Note] [nvarchar](max) NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactPhoneTVP')
CREATE TYPE [dbo].[ContactPhoneTVP] AS TABLE(
	[IdContactPhone] [int] NULL,
	[IdPhoneType] [int] NULL,
	[Phone] [varchar](40) NOT NULL,
	[Verified] [bit] NULL,
	[Primary] [bit] NULL,
	[Action] [varchar](20) NULL,
	PRIMARY KEY CLUSTERED 
(
	[Phone] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO


IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactPropertyDescriptionTypeTVP')
CREATE TYPE [dbo].[ContactPropertyDescriptionTypeTVP] AS TABLE(
	[IdPropertyDescriptionType] [int] NULL,
	[Action] [varchar](20) NULL
)
GO

IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactPropertyTypeTVP')
CREATE TYPE [dbo].[ContactPropertyTypeTVP] AS TABLE(
	[IdPropertyType] [int] NULL,
	[Action] [varchar](20) NULL
)
GO


IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = 'ContactTypeTVP')
CREATE TYPE [dbo].[ContactTypeTVP] AS TABLE(
	[IdContactType] [int] NULL,
	[Name] [varchar](200) NULL,
	[Action] [varchar](20) NULL
)
GO


IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'ContactPreference' AND type = 'U')
Begin

CREATE TABLE [dbo].[ContactPreference](
	[IdContact] [int] NOT NULL,
	[Bedrooms] [int] NULL,
	[Bathrooms] [int] NULL,
	[MinPriceResidential] [decimal](18, 0) NULL,
	[MaxPriceResidential] [decimal](18, 0) NULL,
	[MinSqFtResidential] [decimal](18, 0) NULL,
	[MaxSqFtResidential] [decimal](18, 0) NULL,
	[LotAcreage] [nvarchar](25) NULL,
	[IsDoormanRequired] [bit] NULL,
	[PetsAllowed] [bit] NULL,
	[IsPrimaryResidence] [bit] NULL,
	[IsIncomeProperty] [bit] NULL,
	[IdLeadStatus] [int] NULL,
	[IsCurrentlyRenting] [bit] NULL,
	[MinCeilingHeight] [decimal](18, 0) NULL,
	[MaxCeilingHeight] [decimal](18, 0) NULL,
	[HasLoadingDock] [bit] NULL,
	[MinPercentageOfOffice] [decimal](18, 0) NULL,
	[MaxPercentageOfOffice] [decimal](18, 0) NULL,
	[MinCapRate] [decimal](18, 0) NULL,
	[MaxCapRate] [decimal](18, 0) NULL,
	[MinPriceCommercial] [decimal](18, 0) NULL,
	[MaxPriceCommercial] [decimal](18, 0) NULL,
	[MinSqFtCommercial] [decimal](18, 0) NULL,
	[MaxSqFtCommercial] [decimal](18, 0) NULL,
	[IdLevelOfInterest] [int] NULL,
 CONSTRAINT [PK__ContactP__2AC556F64E7533E9] PRIMARY KEY CLUSTERED 
(
	[IdContact] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]



ALTER TABLE [dbo].[ContactPreference]  WITH NOCHECK ADD  CONSTRAINT [FK__ContactPr__IdCon__505D7C5B] FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])


ALTER TABLE [dbo].[ContactPreference] CHECK CONSTRAINT [FK__ContactPr__IdCon__505D7C5B]

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE  CONSTRAINT_TYPE = 'PRIMARY KEY'
    AND TABLE_NAME = 'LeadStatus' 
    AND TABLE_SCHEMA ='dbo' )

ALTER TABLE dbo.LeadStatus ADD CONSTRAINT
	PK_LeadStatus PRIMARY KEY CLUSTERED 
	(
	IdLeadStatus
	) WITH( STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]

ALTER TABLE [dbo].[ContactPreference]  WITH NOCHECK ADD  CONSTRAINT [FK__ContactPr__IdLea__5151A094] FOREIGN KEY([IdLeadStatus])
REFERENCES [dbo].[LeadStatus] ([IdLeadStatus])


ALTER TABLE [dbo].[ContactPreference] CHECK CONSTRAINT [FK__ContactPr__IdLea__5151A094]
END

GO


IF EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Contact'
                 AND COLUMN_NAME = 'Notes')
Begin
EXEC sp_rename 'Contact.Notes', 'AdditionalInfo', 'COLUMN';


End
Go

IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactFamilyMembers'
                 AND COLUMN_NAME = 'IdContact')
Begin

Alter table ContactFamilyMembers add Idcontact INT Foreign Key references Contact(IdContact)

END

Go

IF  NOT EXISTS (SELECT * FROM sys.tables
WHERE name = N'Contact_Note' AND type = 'U')
Begin

CREATE TABLE [dbo].[Contact_Note](
	[IdContactNote] [int] IDENTITY(1,1) NOT NULL,
	[IdContact] [int] NULL,
	[Note] [nvarchar](max) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[IdUser] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdContactNote] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]



ALTER TABLE [dbo].[Contact_Note] ADD  DEFAULT (getdate()) FOR [DateCreated]


ALTER TABLE [dbo].[Contact_Note]  WITH CHECK ADD FOREIGN KEY([IdContact])
REFERENCES [dbo].[Contact] ([IdContact])

END

GO

IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactFamilyMembers'
                 AND COLUMN_NAME = 'IdContactConverted')
Begin
alter table ContactFamilyMembers add IdContactConverted  int NULL

End
GO

IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Lead'
                 AND COLUMN_NAME = 'Referral')
Begin
alter table Lead add Referral  decimal(4, 2) NULL

End
GO