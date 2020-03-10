SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CreateDeal') IS NOT NULL
	DROP PROCEDURE usp_CRM_CreateDeal
GO

CREATE PROCEDURE [dbo].[usp_CRM_CreateDeal] @IdAppUser INT = NULL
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
	,@IdAgentBuy VARCHAR(50) = NULL
	,@IdAgentList VARCHAR(50) = NULL
	,@CreatedBy VARCHAR(50)
	,@IdDealStatus INT = 10
	,@IdDealType INT = 10
	,@PaidDate DATETIME = NULL
	,@StartDate DATETIME = NULL
	,@ReferralAmount MONEY = NULL
	,@ReferralRate DECIMAL(4, 2) = NULL
AS
BEGIN
	DECLARE @IdDeal INT
		,@AccountHierarchy NVARCHAR(200)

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
		,@IdAgentBuy
		,@IdAgentList
		,0
		,0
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
		)
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateDeal]
	TO [crm]