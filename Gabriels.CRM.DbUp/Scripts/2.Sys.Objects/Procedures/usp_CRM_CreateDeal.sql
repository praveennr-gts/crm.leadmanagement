SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateDeal] @IdAppUser INT = NULL
	,@IdAccountGroup INT
	,@IdAccount INT
	,@IdLead INT
	,@IdListing VARCHAR(50) = NULL
	,@AddressDisplay VARCHAR(500)
	,@ListingPrice MONEY = NULL
	,@MLSId VARCHAR(50) = NULL
	,@ContractPrice MONEY
	,@ClosingDate DATETIME = NULL
	,@IdDealSide INT -- 1 For Buy, 2 For List, 3 For Both
	,@IdsAgentBuy NVARCHARTVP READONLY
	,@IdsAgentList NVARCHARTVP READONLY
	,@CommissionBuy FLOAT = NULL
	,@CommissionList FLOAT = NULL
	,@CreatedBy VARCHAR(50)
	,@IdDealStatus INT = 10
	,@IdDealType INT = 10
	,@PaidDate DATETIME = NULL
	,@StartDate DATETIME = NULL
	,@ReferralAmount MONEY = NULL
	,@ReferralRate DECIMAL(5, 2) = NULL
	,@ReferralAgent VARCHAR(60) = NULL
AS
BEGIN
	DECLARE @IdDeal INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdAgentList VARCHAR(800) = ''
		,@IdAgentBuy VARCHAR(800) = ''

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF (
			ISNULL(@ReferralRate, 0) = 0
			AND ISNULL(@IdLead, 0) != 0
			)
		SELECT @ReferralRate = Referral
		FROM Lead WITH (NOLOCK)
		WHERE IdLead = @IdLead

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdsAgentBuy
			)
	BEGIN
		SELECT @IdAgentBuy = @IdAgentBuy + ',' + [Value]
		FROM @IdsAgentBuy

		SELECT @IdAgentBuy = STUFF(@IdAgentBuy, 1, 1, '')
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdsAgentList
			)
	BEGIN
		SELECT @IdAgentList = @IdAgentList + ',' + [Value]
		FROM @IdsAgentList

		SELECT @IdAgentList = STUFF(@IdAgentList, 1, 1, '')
	END

	INSERT INTO dbo.Deal (
		IdAccountGroup
		,IdAccount
		,IdLead
		,IdListing
		,AddressDisplay
		,ListingPrice
		,MLSId
		,ContractPrice
		,ClosingDate
		,IdDealSide
		,IdAgentBuy
		,IdAgentList
		,CommissionBuy
		,CommissionList
		,DateCreated
		,CreatedBy
		,Active
		,IdDealStatus
		,IdDealType
		,PaidDate
		,StartDate
		,AccountHierarchy
		,ReferralAmount
		,ReferralRate
		,ReferralAgent
		)
	VALUES (
		@IdAccountGroup
		,@IdAccount
		,@IdLead
		,@IdListing
		,@AddressDisplay
		,@ListingPrice
		,@MLSId
		,@ContractPrice
		,@ClosingDate
		,@IdDealSide
		,ISNULL(@IdAgentBuy, '')
		,ISNULL(@IdAgentList, '')
		,ISNULL(@CommissionBuy, 0)
		,ISNULL(@CommissionList, 0)
		,GETDATE()
		,@IdAppUser
		,'Y'
		,@IdDealStatus
		,@IdDealType
		,@PaidDate
		,@StartDate
		,@AccountHierarchy
		,@ReferralAmount
		,@ReferralRate
		,@ReferralAgent
		)
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateDeal]
	TO [crm]