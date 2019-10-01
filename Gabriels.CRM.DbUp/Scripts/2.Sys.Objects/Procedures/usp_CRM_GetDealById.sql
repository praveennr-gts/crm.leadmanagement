SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDealById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDealById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDealById] @IdDeal INT
	,@AuthenticationToken VARCHAR(500) = NULL
AS
BEGIN
	--08/27/15: Adjust dates with UTC offset for display
	------------------------------------------------------
	-- Temporary Variables
	------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAccountHierarchy NVARCHAR(200)

	------------------------------------------------------
	-- Account Details
	------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	------------------------------------------------------
	-- Account Details
	------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT IdDeal = a.IdDeal
			,IdAccountGroup = a.IdAccountGroup
			,IdAccount = a.IdAccount
			,IdLead = a.IdLead
			,IdListing = a.IdListing
			,AddressDisplay = a.AddressDisplay
			,ListingPrice = a.ListingPrice
			,MLSId = a.MLSId
			,PropertyThumbnail = ISNULL(b.PropertyThumbnail, '')
			,Channel = ISNULL(b.Channel, '')
			,ContractPrice = a.ContractPrice
			,ClosingDate = a.ClosingDate
			,IdDealSide = a.IdDealSide
			,IdAgentBuy = a.IdAgentBuy
			,IdAgentList = a.IdAgentList
			,CommissionBuy = a.CommissionBuy
			,CommissionList = a.CommissionList
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,IdDealStatus = a.IdDealStatus
			,IdDealType = a.IdDealType
			,PaidDate = a.PaidDate
			,IdContact = ISNULL(c.IdContact, 0)
			,StartDate = a.StartDate
		FROM dbo.Deal a
		LEFT JOIN dbo.RecordLookup b ON a.IdListing = b.IdRecord
		LEFT JOIN dbo.Lead c ON a.IdLead = c.IdLead
		WHERE a.IdDeal = @IdDeal
			AND a.Active = 'Y'
			AND (
				a.IdAccount = @IdAccount
				OR
				a.IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
				)
			AND a.IdAccountGroup = @IdAccountGroup
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDealById
	TO [crm]