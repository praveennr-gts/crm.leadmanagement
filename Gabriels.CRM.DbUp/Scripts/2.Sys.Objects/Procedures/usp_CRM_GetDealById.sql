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
		,@AccountHierarchy NVARCHAR(200)
		,@IdWebsite INT

	------------------------------------------------------
	-- Account Details
	------------------------------------------------------
	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](a.IdAccountGroup, a.IdAccount)
		,@IdAccountGroup = a.IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = a.AccountHierarchy
		,@IdWebsite = b.ClientIdWebSite
	FROM AppUser a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK)
	ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
	WHERE AuthenticationToken = @AuthenticationToken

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
			,DealSide = ds.[Name]
			,IdAgentBuy = a.IdAgentBuy
			,NameAgentBuy = d.AgentNameFirst+' '+d.AgentNameLast
			,IdAgentList = a.IdAgentList
			,NameAgentList = e.AgentNameFirst+' '+e.AgentNameLast
			,CommissionBuy = a.CommissionBuy
			,CommissionList = a.CommissionList
			,DateCreated = a.DateCreated
			,CreatedBy = a.CreatedBy
			,IdDealStatus = a.IdDealStatus
			,IdDealType = a.IdDealType
			,PaidDate = a.PaidDate
			,IdContact = ISNULL(c.IdContact, 0)
			,StartDate = a.StartDate
			,ReferralAmount = a.ReferralAmount
			,ReferralRate = ISNULL(a.ReferralRate,c.Referral)
		FROM dbo.Deal a WITH (NOLOCK)
		LEFT JOIN dbo.Configuration_DealSides ds WITH (NOLOCK) ON ds.IdDealSide = a.IdDealSide
		LEFT JOIN dbo.RecordLookup b WITH (NOLOCK) ON a.IdListing = b.IdRecord
		LEFT JOIN dbo.Lead c WITH (NOLOCK) ON a.IdLead = c.IdLead
		LEFT JOIN Cache_Agent d WITH (NOLOCK)
		ON a.IdAgentBuy=d.IdAgent AND d.IdWebsite=@IdWebsite
		LEFT JOIN Cache_Agent e WITH (NOLOCK)
		ON a.IdAgentList=e.IdAgent AND e.IdWebsite=@IdWebsite
		WHERE a.IdDeal = @IdDeal
			AND a.Active = 'Y'
			AND (
				a.IdAccount = @IdAccount
				OR
				a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND a.IdAccountGroup = @IdAccountGroup
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDealById
	TO [crm]