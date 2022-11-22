SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDealById') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDealById
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDealById] @IdDeal INT
	,@IdAppUserContext INT = NULL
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
				THEN IdAgent
			ELSE NULL
			END
		,@AccountHierarchy = a.AccountHierarchy
		,@IdWebsite = b.ClientIdWebSite
	FROM [vw_AppUser_AppUserContexts] a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE IdAppUserContext = @IdAppUserContext

	------------------------------------------------------
	-- Account Details
	------------------------------------------------------
	IF @IdAccount IS NOT NULL
	BEGIN
		SELECT *
		INTO #Deals
		FROM (
			SELECT IdDeal = a.IdDeal
				,IdAccountGroup = a.IdAccountGroup
				,IdAccount = a.IdAccount
				,IdLead = a.IdLead
				,IdListing = a.IdListing
				,DisplayAddress = a.AddressDisplay
				,ListingPrice = a.ListingPrice
				,MLSId = a.MLSId
				,PropertyThumbnail = ISNULL(b.PropertyThumbnail, '')
				,Channel = ISNULL(b.Channel, '')
				,ContractPrice = a.ContractPrice
				,ClosingDate = a.ClosingDate
				,IdDealSide = a.IdDealSide
				,DealSide = ds.[Name]
				,IdAgentBuy = d.IdAgent
				,IdsAgentBuy = a.IdAgentBuy
				,NameAgentBuy = d.AgentNameFirst + ' ' + d.AgentNameLast
				,IdAgentList = e.IdAgent
				,IdsAgentList = a.IdAgentList
				,NameAgentList = e.AgentNameFirst + ' ' + e.AgentNameLast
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
				,ReferralRate = ISNULL(a.ReferralRate, c.Referral)
				,IdReferralAgent = a.IdReferralAgent
				,ReferralAgentName = ISNULL(con.FirstName+' '+con.LastName,'')
			FROM dbo.Deal a WITH (NOLOCK)
			OUTER APPLY dbo.fn_split(a.IdAgentBuy, ',') DB
			OUTER APPLY dbo.fn_split(a.IdAgentList, ',') DL
			LEFT JOIN dbo.Configuration_DealSides ds WITH (NOLOCK) ON ds.IdDealSide = a.IdDealSide
			LEFT JOIN dbo.RecordLookup b WITH (NOLOCK) ON a.IdListing = b.IdRecord
			LEFT JOIN dbo.Lead c WITH (NOLOCK) ON a.IdLead = c.IdLead
			LEFT JOIN Cache_Agent d WITH (NOLOCK) ON DB.[Value] = d.IdAgent
				AND d.IdAccountGroup = @IdAccountGroup
			LEFT JOIN Cache_Agent e WITH (NOLOCK) ON DL.[Value] = e.IdAgent
				AND e.IdAccountGroup = @IdAccountGroup
		    LEFT JOIN dbo.Contact con WITH (NOLOCK) ON con.IdContact = a.IdReferralAgent
			WHERE a.IdDeal = @IdDeal
				AND a.Active = 'Y'
				AND (
					a.IdAccount = @IdAccount
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND a.IdAccountGroup = @IdAccountGroup
			) A

		SELECT DISTINCT IdDeal
			,IdAccountGroup
			,IdAccount
			,IdLead
			,IdListing
			,DisplayAddress
			,ListingPrice
			,MLSId
			,PropertyThumbnail
			,Channel
			,ContractPrice
			,ClosingDate
			,IdDealSide
			,DealSide
			,IdsAgentBuy
			,(
				STUFF((
						SELECT DISTINCT ',' + T.NameAgentBuy
						FROM #Deals T
						WHERE T.IdDeal = M.IdDeal
						FOR XML PATH('')
							,TYPE
						).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
				) AS NamesAgentBuy
			,IdsAgentList
			,(
				STUFF((
						SELECT DISTINCT ',' + T.NameAgentList
						FROM #Deals T
						WHERE T.IdDeal = M.IdDeal
						FOR XML PATH('')
							,TYPE
						).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
				) AS NamesAgentList
			,CommissionBuy
			,CommissionList
			,DateCreated
			,CreatedBy
			,IdDealStatus
			,IdDealType
			,PaidDate
			,IdContact
			,StartDate
			,ReferralAmount
			,ReferralRate
			,IdReferralAgent
            ,ReferralAgentName
		FROM #Deals M
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDealById
	TO [crm]