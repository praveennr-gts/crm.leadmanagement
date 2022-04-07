SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestListingDetailsPageUpdateDeal].[test Update Deal with new and existing values]
AS
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Deal'
			,@Identity = 0
			,@Defaults = 1;

	EXEC tSQLt.SpyProcedure @ProcedureName = 'dbo.usp_CRM_KuperSIR_DealClosed_Notification'

	CREATE TABLE [dbo].[Actual] (
			[IdLead] [int] NOT NULL,
			[IdListing] [varchar](50) NULL,
			[AddressDisplay] [varchar](500) NOT NULL,
			[ListingPrice] [money] NULL,
			[MLSId] [varchar](50) NULL,
			[ContractPrice] [money] NULL,
			[ClosingDate] [datetime] NULL,
			[IdDealSide] [int] NOT NULL,
			[IdAgentBuy] [varchar](800) NULL,
			[IdAgentList] [varchar](800) NULL,
			[CommissionBuy] [money] NOT NULL,
			[CommissionList] [money] NOT NULL,
			[IdDealStatus] [int] NOT NULL,
			[IdDealType] [int] NULL,
			[PaidDate] [datetime] NULL,
			[StartDate] [datetime] NULL,
			[ReferralAmount] [money] NULL,
			[ReferralRate] [decimal](4, 2) NULL
			)

	CREATE TABLE [dbo].[Expected] (
			[IdLead] [int] NOT NULL,
			[IdListing] [varchar](50) NULL,
			[AddressDisplay] [varchar](500) NOT NULL,
			[ListingPrice] [money] NULL,
			[MLSId] [varchar](50) NULL,
			[ContractPrice] [money] NULL,
			[ClosingDate] [datetime] NULL,
			[IdDealSide] [int] NOT NULL,
			[IdAgentBuy] [varchar](800) NULL,
			[IdAgentList] [varchar](800) NULL,
			[CommissionBuy] [money] NOT NULL,
			[CommissionList] [money] NOT NULL,
			[IdDealStatus] [int] NOT NULL,
			[IdDealType] [int] NULL,
			[PaidDate] [datetime] NULL,
			[StartDate] [datetime] NULL,
			[ReferralAmount] [money] NULL,
			[ReferralRate] [decimal](4, 2) NULL
			)

	DECLARE @IdDeal INT = 1
		,@IdAccountGroup INT = 170
		,@IdAccount INT = 170
		,@IdLead INT = 0
		,@IdListing VARCHAR(50) = '170-l-563-f1433103132'
		,@AddressDisplay VARCHAR(500) = '1556 Eastbrook Dr, Sarasota, FL, 34231'
		,@ListingPrice MONEY = 568422
		,@MLSId VARCHAR(50) = 'A4455192'
		,@IdDealSide INT = 3
		,@CommissionBuy MONEY = 5000
		,@CommissionList MONEY = 3000
		,@DateCreated DATETIME = GETDATE()
		,@CreatedBy INT = 1617
		,@Active CHAR = 'Y'
		,@IdDealStatus INT = 10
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

	INSERT INTO [Expected]
		 (
			[IdLead],
			[IdListing],
			[AddressDisplay],
			[ListingPrice],
			[MLSId],
			[ContractPrice],
			[ClosingDate],
			[IdDealSide],
			[IdAgentBuy],
			[IdAgentList],
			[CommissionBuy],
			[CommissionList],
			[IdDealStatus],
			[IdDealType],
			[PaidDate],
			[StartDate],
			[ReferralAmount],
			[ReferralRate]
			)
	SELECT @IdLead
		,@IdListing
		,@AddressDisplay
		,@ListingPrice
		,@MLSId
		,10000.00
		,NULL
		,2
		,'test-123'
		,NULL
		,@CommissionBuy
		,@CommissionList
		,@IdDealStatus
		,@IdDealType
		,@DateCreated
		,@DateCreated
		,'57000.00'
		,25

		DECLARE @IdsAgentBuy NVARCHARTVP

		INSERT INTO @IdsAgentBuy
		SELECT 'test-123'

		EXEC [usp_CRM_UpdateDeal] @IdDeal = @IdDeal
	,@IdLead  = @IdLead
	,@IdListing = @IdListing
	,@AddressDisplay = @AddressDisplay
	,@ListingPrice  = @ListingPrice
	,@MLSId  = @MLSId
	,@ContractPrice  = '10000.00'
	,@ClosingDate  = NULL
	,@IdDealSide  = 2
	,@IdsAgentBuy = @IdsAgentBuy
	,@CommissionBuy  = @CommissionBuy
	,@CommissionList  = @CommissionList
	,@IdDealStatus  = @IdDealStatus
	,@IdDealType  = @IdDealType
	,@PaidDate = @DateCreated
	,@StartDate = @DateCreated
	,@ReferralAmount = '57000.00'
	,@ReferralRate = 25

	INSERT INTO [actual]
		 (
			[IdLead],
			[IdListing],
			[AddressDisplay],
			[ListingPrice],
			[MLSId],
			[ContractPrice],
			[ClosingDate],
			[IdDealSide],
			[IdAgentBuy],
			[IdAgentList],
			[CommissionBuy],
			[CommissionList],
			[IdDealStatus],
			[IdDealType],
			[PaidDate],
			[StartDate],
			[ReferralAmount],
			[ReferralRate]
			)
	SELECT [IdLead],
			[IdListing],
			[AddressDisplay],
			[ListingPrice],
			[MLSId],
			[ContractPrice],
			[ClosingDate],
			[IdDealSide],
			[IdAgentBuy],
			[IdAgentList],
			[CommissionBuy],
			[CommissionList],
			[IdDealStatus],
			[IdDealType],
			[PaidDate],
			[StartDate],
			[ReferralAmount],
			[ReferralRate]
	FROM Deal
	WHERE IdDeal = @IdDeal

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO
