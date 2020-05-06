SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_Accounts') IS NOT NULL
	DROP VIEW [vw_Admin_Accounts]
GO

CREATE VIEW [dbo].[vw_Admin_Accounts]
AS
SELECT a.IdAccount
	,IdParentAccount
	,a.IdAccountGroup
	,IdAccountType
	,IdAccountDataType
	,AccountName
	,CASE 
		WHEN ISNULL(b.BrokerPhoto, '') = ''
			THEN a.AccountLogo
		ELSE b.BrokerPhoto
		END AS AccountLogo
	,eGalleryLogo
	,MembersiteLogo
	,AccountHomePageUrl
	,DateToStart
	,DateToExpire
	,STATUS
	,IdPackage
	,LimitListings
	,LimitCommunities
	,LimitAgents
	,LimitBrokers
	,FListings_limit
	,FCommunities_limit
	,FAgents_limit
	,FBrokers_limit
	,CampaignType_Listings
	,CampaignType_Agents
	,FlagMarkAllAccountListingsFeatured
	,OptOutOfFrontdoorMediaPartnership
	,AccountMarketStatusPreference
	,InContract
	,ExcludeFromGLS
	,CreatedBy
	,CreatedDate
	,LastUpdatedBy
	,LastUpdated
	,IsExternal
FROM [ext].[vw_Accounts] a
LEFT JOIN [ext].[vw_Brokers_ManuallyEntered] b ON a.IdAccount = b.IdAccount
	AND a.IdAccountGroup = b.IdAccountGroup
GO