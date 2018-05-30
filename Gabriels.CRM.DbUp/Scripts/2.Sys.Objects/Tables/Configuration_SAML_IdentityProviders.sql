SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Configuration_SAML_IdentityProviders](
	[IdIdentityProvider] [int] IDENTITY(1,1) NOT NULL,
	[IssuerId] [varchar](256) NOT NULL,
	[IdWebsite] [int] NOT NULL,
	[ServiceProviderEntityId] [varchar](1024) NOT NULL,
	[Certificate] [varchar](max) NULL,
	[NameIdFormat] [varchar](255) NULL,
	[SSOHttpRedirectBinding] [varchar](1024) NULL,
	[AllowUnsignedSamlResponse] [bit] NOT NULL,
 CONSTRAINT [PK_Configuration_SAML_IdentityProviders] PRIMARY KEY CLUSTERED 
(
	[IdIdentityProvider] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

GO

ALTER TABLE [dbo].[Configuration_SAML_IdentityProviders] ADD CONSTRAINT [DF_Configuration_SAML_IdentityProviders_AllowUnsignedSamlResponse]  DEFAULT ((0)) FOR [AllowUnsignedSamlResponse]
GO

