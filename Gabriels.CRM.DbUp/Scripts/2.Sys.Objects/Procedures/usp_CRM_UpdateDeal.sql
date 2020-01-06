SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateDeal') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateDeal
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateDeal] @IdDeal INT
	,@IdLead INT = NULL
	,@IdListing VARCHAR(50) = NULL
	,@AddressDisplay VARCHAR(500) = NULL
	,@ListingPrice MONEY = NULL
	,@MLSId VARCHAR(50) = NULL
	,@ContractPrice MONEY = NULL
	,@ClosingDate DATETIME = NULL
	,@IdDealSide INT = NULL -- 1 For Buy, 2 For List, 3 For Both
	,@IdAgentBuy VARCHAR(50) = NULL
	,@IdAgentList VARCHAR(50) = NULL
	,@CommissionBuy FLOAT = NULL
	,@CommissionList FLOAT = NULL
	,@IdDealStatus INT = NULL
	,@IdDealType INT = NULL
	,@PaidDate DATETIME = NULL
	,@StartDate DATETIME = NULL
	,@ReferralAmount MONEY = NULL
	,@ReferralRate DECIMAL(4, 2) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	UPDATE dbo.Deal
	SET IdLead = ISNULL(@IdLead, IdLead)
		,IdListing = ISNULL(@IdListing, IdListing)
		,AddressDisplay = ISNULL(@AddressDisplay, AddressDisplay)
		,ListingPrice = ISNULL(@ListingPrice, ListingPrice)
		,MLSId = ISNULL(@MLSId, MLSId)
		,ContractPrice = ISNULL(@ContractPrice, ContractPrice)
		,ClosingDate = ISNULL(@ClosingDate, ClosingDate)
		,IdDealSide = ISNULL(@IdDealSide, IdDealSide)
		,IdAgentBuy = ISNULL(@IdAgentBuy, IdAgentBuy)
		,IdAgentList = ISNULL(@IdAgentList, IdAgentList)
		,CommissionBuy = ISNULL(@CommissionBuy, CommissionBuy)
		,CommissionList = ISNULL(@CommissionList, CommissionList)
		,IdDealStatus = ISNULL(@IdDealStatus, IdDealStatus)
		,IdDealType = ISNULL(@IdDealType, IdDealType)
		,PaidDate = ISNULL(@PaidDate, PaidDate)
		,StartDate = ISNULL(@StartDate, StartDate)
		,ReferralAmount = ISNULL(@ReferralAmount, ReferralAmount)
		,ReferralRate = ISNULL(@ReferralRate, ReferralRate)
	WHERE IdDeal = @IdDeal

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.Deal
	WHERE IdDeal = @IdDeal

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	IF @IdAccountGroup = 10
		AND @IdAccount = 874
		AND @IdDealStatus = 20
	BEGIN
		EXEC [usp_CRM_KuperSIR_DealClosed_Notification] @IdDeal = @IdDeal
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_UpdateDeal]
	TO [crm]