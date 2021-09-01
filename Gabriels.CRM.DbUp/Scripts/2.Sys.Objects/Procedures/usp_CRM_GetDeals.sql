SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDeals') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDeals
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDeals] @IdAppuserContext INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@IdDealStatus INT = NULL
	,@IdDealType INT = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@ContactType ContactTypeTVP READONLY
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@ChildRole NVARCHAR(50) = NULL
		,@IdAgent VARCHAR(50) = NULL
		,@AccountHierarchy NVARCHAR(200)
		,@IdWebsite INT
		,@IdAppUser INT
		,@SubChildRole BIT = 0

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@AccountHierarchy = a.AccountHierarchy
		,@IdWebsite = b.ClientIdWebSite
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE IdAppuserContext = @IdAppuserContext

	SELECT @IdAgent = AU.IdAgent
	FROM AppUser_Contexts AU WITH (NOLOCK)
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON AU.IdAgent = CA.IdAgent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	WHERE AU.IdAppuserContext = @IdAppuserContext

	DECLARE @TeamAgents TABLE (
		IdAgent NVARCHAR(50)
		,IdAppuser INT
		)

	SELECT @ChildRole = CASE 
			WHEN R.RoleName = 'Clearing Center Manager'
				THEN 'Clearing Center Consultant'
			WHEN R.RoleName = 'City Realty Manager'
				THEN 'City Realty Consultant'
			END
	FROM AppUser_Contexts AC
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	WHERE AC.IdAccountGroup = @IdAccountGroup
		AND AC.IdAccount = @IdAccount
		AND AC.IdAppuserContext = @IdAppuserContext
		AND R.RoleName IN (
			'Clearing Center Manager'
			,'City Realty Manager'
			)	
			
	IF (@ChildRole = 'Clearing Center Consultant')
	SET @SubChildRole = 1

	IF (@ChildRole IS NOT NULL)
		INSERT INTO @TeamAgents
		SELECT AC.IdAgent
			,AC.IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts AC 
		INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R ON ACR.IdRole = R.IdRole
		WHERE AC.IdAccountGroup = @IdAccountGroup
			AND AC.IdAccount = @IdAccount
			AND R.RoleName = @ChildRole
			AND AC.DefaultContext = 1
			AND AC.Active = 'Y'

		UNION 

		SELECT AC.IdAgent
			,AC.IdAppUser
		FROM dbo.vw_AppUser_AppUserContexts AC 
		INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R ON ACR.IdRole = R.IdRole
		WHERE AC.IdAccountGroup = @IdAccountGroup
			AND AC.IdAccount = @IdAccount
			AND R.RoleName IN('City Realty Manager', 'City Realty Consultant')
			AND @SubChildRole = 1
			AND AC.DefaultContext = 1
			AND AC.Active = 'Y'

	-- max number of records allowed to be returned
	DECLARE @MaxAllowedRecords INT = 100
		,@TotalCount INT
		,@NameAgentList VARCHAR(800) = ''
		,@NameAgentBuy VARCHAR(800) = ''

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);;

	WITH CTEResults
	AS (
		SELECT a.IdDeal
			,a.IdAccountGroup
			,a.IdAccount
			,a.IdLead
			,a.IdListing
			,a.AddressDisplay
			,a.ListingPrice
			,a.MLSId
			,a.ContractPrice
			,a.ClosingDate
			,a.IdDealSide
			,a.IdAgentBuy AS IdsAgentBuy
			,c.IdAgent IdAgentBuy
			,NameAgentBuy = c.AgentNameFirst + ' ' + c.AgentNameLast
			,a.IdAgentList AS IdsAgentList
			,d.IdAgent AS IdAgentList
			,NameAgentList = d.AgentNameFirst + ' ' + d.AgentNameLast
			,DateCreated = a.DateCreated
			,a.CreatedBy
			,a.IdDealStatus
			,a.IdDealType
			,ISNULL(b.IdContact, '') AS IdContact
			,ISNULL(a.PaidDate, '') AS PaidDate
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN @OrderAscending = 1
							THEN CASE 
									WHEN @OrderBy = 'ClosingDate'
										THEN CONVERT(CHAR(20), a.ClosingDate, 120)
									WHEN @OrderBy = 'Contact'
										THEN CAST(b.IdContact AS VARCHAR)
									WHEN @OrderBy = 'ListingAddress'
										THEN a.AddressDisplay
									ELSE CAST(a.IdDeal AS VARCHAR)
									END
						END ASC
					,CASE 
						WHEN @OrderAscending = 0
							THEN CASE 
									WHEN @OrderBy = 'ClosingDate'
										THEN CONVERT(CHAR(20), a.ClosingDate, 120)
									WHEN @OrderBy = 'Contact'
										THEN CAST(b.IdContact AS VARCHAR)
									WHEN @OrderBy = 'ListingAddress'
										THEN a.AddressDisplay
									ELSE CAST(a.IdDeal AS VARCHAR)
									END
						END DESC
				) ROWNUMBER
		FROM dbo.Deal a WITH (NOLOCK)
		OUTER APPLY dbo.fn_split(a.IdAgentBuy, ',') DB
		OUTER APPLY dbo.fn_split(a.IdAgentList, ',') DL
		LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		LEFT JOIN dbo.Contact co WITH (NOLOCK) ON co.IdContact = b.IdContact
		LEFT JOIN @TeamAgents T ON (
				DB.[Value] = T.IdAgent
				OR DL.[Value] = T.IdAgent
				OR a.CreatedBy = T.IdAppUser
				)
		LEFT JOIN Cache_Agent c WITH (NOLOCK) ON DB.[Value] = c.IdAgent
			AND c.IdAccountGroup = @IdAccountGroup
		LEFT JOIN Cache_Agent d WITH (NOLOCK) ON DL.[Value] = d.IdAgent
			AND d.IdAccountGroup = @IdAccountGroup
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND (
				DB.[Value] = @IdAgent
				OR DL.[Value] = @IdAgent
				OR (
					(
						@IdAgent IS NULL
						AND @ChildRole IS NULL
						)
					OR T.IdAgent IS NOT NULL
					)
				OR a.CreatedBy = @IdAppUser
				)
			AND a.Active = 'Y'
			AND a.IdDealType = ISNULL(@IdDealType, a.IdDealType)
			AND a.IdDealStatus = ISNULL(@IdDealStatus, a.IdDealStatus)
			AND 1 = CASE 
				WHEN ISNULL(@SearchTerm, '') = ''
					THEN 1
				WHEN CONVERT(VARCHAR, a.AddressDisplay) LIKE '%' + @SearchTerm + '%'
					THEN 1
				WHEN co.FirstName + ' ' + co.LastName LIKE '%' + @SearchTerm + '%'
					THEN 1
				ELSE 0
				END
			AND a.DateCreated >= ISNULL(@StartDate, a.DateCreated)
			AND a.DateCreated <= ISNULL(@EndDate, a.DateCreated)
			AND (
				NOT EXISTS (
					SELECT 1
					FROM @ContactType
					)
				OR EXISTS (
					SELECT 1
					FROM ContactTypes WITH (NOLOCK)
					WHERE IdContact = b.IdContact
						AND IdContactType IN (
							SELECT IdContactType
							FROM @ContactType
							)
					)
				)
		)
	SELECT IdDeal
		,IdAccountGroup
		,IdAccount
		,IdLead
		,IdListing
		,AddressDisplay AS DisplayAddress
		,ListingPrice
		,MLSId
		,ContractPrice
		,ClosingDate
		,IdDealSide
		,IdsAgentBuy
		,(
			STUFF((
					SELECT DISTINCT ',' + T.NameAgentBuy
					FROM CTEResults T
					WHERE T.IdDeal = M.IdDeal
					FOR XML PATH('')
						,TYPE
					).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
			) AS NamesAgentBuy
		,IdsAgentList
		,(
			STUFF((
					SELECT DISTINCT ',' + T.NameAgentList
					FROM CTEResults T
					WHERE T.IdDeal = M.IdDeal
					FOR XML PATH('')
						,TYPE
					).value('.', 'NVARCHAR(MAX)'), 1, 1, '')
			) AS NamesAgentList
		,DateCreated
		,CreatedBy
		,IdDealStatus
		,IdDealType
		,IdContact
		,PaidDate
		,ROWNUMBER
	INTO #Deals
	FROM CTEResults M;

	WITH CTE
	AS (
		SELECT IdDeal
			,ROW_NUMBER() OVER (
				PARTITION BY IdDeal ORDER BY ROWNUMBER
				) RN
		FROM #Deals
		)
	DELETE
	FROM CTE
	WHERE RN > 1;

	WITH CTE
	AS (
		SELECT IdDeal
			,ROW_NUMBER() OVER (
				ORDER BY ROWNUMBER
				) RN
		FROM #Deals
		)
	SELECT M.IdDeal
		,IdAccountGroup
		,IdAccount
		,IdLead
		,IdListing
		,DisplayAddress
		,ListingPrice
		,MLSId
		,ContractPrice
		,ClosingDate
		,IdDealSide
		,(CASE 
			WHEN EXISTS(SELECT 1 FROM Configuration_DealSides WHERE IdWebsite = @IdWebsite) 
				THEN (SELECT TOP 1 Name from Configuration_DealSides WHERE IdDealSide = M.IdDealSide AND IdWebsite = @IdWebsite)
			ELSE(SELECT TOP 1 Name from Configuration_DealSides WHERE IdDealSide = M.IdDealSide AND IdWebsite = 0)
		END) AS DealSide
		,IdsAgentBuy
		,NamesAgentBuy
		,IdsAgentList
		,NamesAgentList
		,DateCreated
		,CreatedBy
		,IdDealStatus
		,IdDealType
		,IdContact
		,PaidDate
		,(
			SELECT COUNT(*)
			FROM #Deals
			) AS [TotalResults]
	FROM #Deals M
	INNER JOIN CTE C ON M.IdDeal = C.IdDeal
	-- set pagination bounds
	WHERE RN BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RN;
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDeals
	TO [crm]