SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateDeal] @IdDeal INT
	,@IdLead INT = NULL
	,@IdListing VARCHAR(50) = NULL
	,@AddressDisplay VARCHAR(500) = NULL
	,@ListingPrice MONEY = NULL
	,@MLSId VARCHAR(50) = NULL
	,@ContractPrice MONEY = NULL
	,@ClosingDate DATETIME = NULL
	,@IdDealSide INT = NULL -- 1 For Buy, 2 For List, 3 For Both  
	,@IdsAgentBuy NVARCHARTVP READONLY
	,@IdsAgentList NVARCHARTVP READONLY
	,@CommissionBuy FLOAT = NULL
	,@CommissionList FLOAT = NULL
	,@IdDealStatus INT = NULL
	,@IdDealType INT = NULL
	,@PaidDate DATETIME = NULL
	,@StartDate DATETIME = NULL
	,@ReferralAmount MONEY = NULL
	,@ReferralRate DECIMAL(5, 2) = NULL
	,@ReferralAgent VARCHAR(60) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgentList VARCHAR(800) = ''
		,@IdAgentBuy VARCHAR(800) = ''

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

	UPDATE dbo.Deal
	SET IdLead = ISNULL(@IdLead, IdLead)
		,IdListing = ISNULL(@IdListing, IdListing)
		,AddressDisplay = ISNULL(@AddressDisplay, AddressDisplay)
		,ListingPrice = ISNULL(@ListingPrice, ListingPrice)
		,MLSId = ISNULL(@MLSId, MLSId)
		,ContractPrice = ISNULL(@ContractPrice, ContractPrice)
		,ClosingDate = @ClosingDate
		,IdDealSide = ISNULL(@IdDealSide, IdDealSide)
		,IdAgentBuy = ISNULL(CASE 
				WHEN @IdAgentBuy = ''
					THEN ''
				ELSE @IdAgentBuy
				END, IdAgentBuy)
		,IdAgentList = ISNULL(CASE 
				WHEN @IdAgentList = ''
					THEN ''
				ELSE @IdAgentList
				END, IdAgentList)
		,CommissionBuy = ISNULL(@CommissionBuy, CommissionBuy)
		,CommissionList = ISNULL(@CommissionList, CommissionList)
		,IdDealStatus = ISNULL(@IdDealStatus, IdDealStatus)
		,IdDealType = ISNULL(@IdDealType, IdDealType)
		,PaidDate = ISNULL(@PaidDate, PaidDate)
		,StartDate = @StartDate
		,ReferralAmount = ISNULL(@ReferralAmount, ReferralAmount)
		,ReferralRate = ISNULL(@ReferralRate, ReferralRate)
		,ReferralAgent = ISNULL(@ReferralAgent,ReferralAgent)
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