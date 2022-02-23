SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestListingDetailsPageUpdateDeal].[test Update Deal kuper Notification]
AS
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Deal'
			,@Identity = 0
			,@Defaults = 1;

	CREATE TABLE [dbo].[Actual] (
			[FromAddress] [varchar](4000) NULL,
			[ReplyToAddress] [varchar](4000) NULL,
			[ToAddress] [varchar](4000) NOT NULL,
			[CCAddress] [varchar](4000) NULL,
			[BCCAddress] [varchar](4000) NULL,
			[Subject] [nvarchar](200) NULL,
			[Headers] [varchar](max) NULL,
			[Attachments] [varchar](max) NULL,
			[DateCreated] [datetime] NOT NULL,
			[IdSMTPConfig] [int] NOT NULL,
			[IdCampaignEmail] [int] NULL,
			[CampaignPublicAccessUrl] [varchar](500) NULL,
			[ValidationGuid] [varchar](500) NULL,
			[BodyText] [varchar](max) NULL,
			[PriorityType] [int] NULL,
			[RequiresReview] [bit] NULL,
			[IsPriority] [bit] NULL
			)

	CREATE TABLE [dbo].[Expected] (
			[FromAddress] [varchar](4000) NULL,
			[ReplyToAddress] [varchar](4000) NULL,
			[ToAddress] [varchar](4000) NOT NULL,
			[CCAddress] [varchar](4000) NULL,
			[BCCAddress] [varchar](4000) NULL,
			[Subject] [nvarchar](200) NULL,
			[Headers] [varchar](max) NULL,
			[Attachments] [varchar](max) NULL,
			[DateCreated] [datetime] NOT NULL,
			[IdSMTPConfig] [int] NOT NULL,
			[IdCampaignEmail] [int] NULL,
			[CampaignPublicAccessUrl] [varchar](500) NULL,
			[ValidationGuid] [varchar](500) NULL,
			[BodyText] [varchar](max) NULL,
			[PriorityType] [int] NULL,
			[RequiresReview] [bit] NULL,
			[IsPriority] [bit] NULL
			)

	DECLARE @IdDeal INT = 1
		,@IdAccountGroup INT = 10
		,@IdAccount INT = 874
		,@IdLead INT = 0
		,@IdListing VARCHAR(50) = '10-l-874-f1433103132'
		,@AddressDisplay VARCHAR(500) = '1556 Eastbrook Dr, Sarasota, FL, 34231'
		,@ListingPrice MONEY = 568422
		,@MLSId VARCHAR(50) = 'A4455192'
		,@IdDealSide INT = 3
		,@CommissionBuy MONEY = 5000
		,@CommissionList MONEY = 3000
		,@DateCreated DATETIME = GETDATE()
		,@CreatedBy INT = 1617
		,@Active CHAR = 'Y'
		,@IdDealStatus INT = 20
		,@IdDealType INT = 10

	INSERT INTO DEAL (
		IdDeal
		,IdAccountGroup
		,IdAccount
		,IdLead
		,IdListing
		,AddressDisplay
		,ListingPrice
		,MLSId
		,CommissionBuy
		,CommissionList
		,DateCreated
		,CreatedBy
		,Active
		,IdDealStatus
		,IdDealType
		,IdAgentBuy
		,IdAgentList
		)
	SELECT @IdDeal
		,@IdAccountGroup
		,@IdAccount
		,@IdLead
		,@IdListing
		,@AddressDisplay
		,@ListingPrice
		,@MLSId
		,@CommissionBuy
		,@CommissionList
		,@DateCreated
		,@CreatedBy
		,@Active
		,@IdDealStatus
		,@IdDealType
		,'874-4027311'
		,'874-4015271'

	INSERT INTO [Expected]
		 (
			[FromAddress],
			[ReplyToAddress],
			[ToAddress],
			[CCAddress],
			[BCCAddress],
			[Subject],
			[Headers],
			[Attachments],
			[DateCreated],
			[IdSMTPConfig],
			[IdCampaignEmail],
			[CampaignPublicAccessUrl],
			[ValidationGuid],
			[BodyText],
			[PriorityType],
			[RequiresReview],
			[IsPriority]
			)
	SELECT 'Xcelerate CRM <gts.xcelerate@gmail.com>'
		,''
		,'diana.gonzalez@sothebysrealty.com'
		,''
		,'xcelerate@gabriels.net,ragul@gabriels.net'
		,'Info Needed - Testimonial Request - 1556 Eastbrook Dr, Sarasota, FL, 34231'
		,''
		,''
		,@DateCreated
		,0
		,NULL
		,NULL
		,NULL
		,NULL
		,3
		,0
		,0

	EXEC [usp_CRM_KuperSIR_DealClosed_Notification]  @IdDeal = @IdDeal
		

	INSERT INTO [actual]
		 (
			[FromAddress],
			[ReplyToAddress],
			[ToAddress],
			[CCAddress],
			[BCCAddress],
			[Subject],
			[Headers],
			[Attachments],
			[DateCreated],
			[IdSMTPConfig],
			[IdCampaignEmail],
			[CampaignPublicAccessUrl],
			[ValidationGuid],
			[BodyText],
			[PriorityType],
			[RequiresReview],
			[IsPriority]
			)
	SELECT TOP 1
			[FromAddress],
			[ReplyToAddress],
			[ToAddress],
			[CCAddress],
			[BCCAddress],
			[Subject],
			[Headers],
			[Attachments],
			@DateCreated,
			[IdSMTPConfig],
			[IdCampaignEmail],
			[CampaignPublicAccessUrl],
			[ValidationGuid],
			[BodyText],
			[PriorityType],
			[RequiresReview],
			[IsPriority]
	FROM Queue_Email
	WHERE [Subject] = 'Info Needed - Testimonial Request - 1556 Eastbrook Dr, Sarasota, FL, 34231'
	ORDER BY DateCreated Desc

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO
