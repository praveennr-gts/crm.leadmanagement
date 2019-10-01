SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDeals') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDeals
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDeals] @IdAppuser INT
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@DealStatus INT = NULL
	,@Channel INT = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@ContactType ContactTypeTVP READONLY
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@ChildRole NVARCHAR(50) = NULL
		,@IdAgent VARCHAR(50) = NULL
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppuser = @IdAppuser

	SELECT @IdAgent = AU.IdRecord
	FROM Appuser AU WITH (NOLOCK)
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON AU.IdRecord = CA.IdAgent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	WHERE AU.IdAppuser = @IdAppuser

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
		AND AC.IdAppUser = @IdAppUser
		AND R.RoleName IN (
			'Clearing Center Manager'
			,'City Realty Manager'
			)

	IF (@ChildRole IS NOT NULL)
		INSERT INTO @TeamAgents
		SELECT A.IdRecord
			,A.IdAppUser
		FROM Appuser A
		INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
		INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
		INNER JOIN Roles R ON ACR.IdRole = R.IdRole
		WHERE AC.IdAccountGroup = @IdAccountGroup
			AND AC.IdAccount = @IdAccount
			AND R.RoleName = @ChildRole

	-- max number of records allowed to be returned
	DECLARE @MaxAllowedRecords INT = 100
		,@TotalCount INT

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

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
			,a.IdAgentBuy
			,a.IdAgentList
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
										THEN a.ClosingDate
									WHEN @OrderBy = 'Contact'
										THEN b.IdContact
									WHEN @OrderBy = 'ListingAddress'
										THEN a.AddressDisplay
									ELSE a.IdDeal
									END
						END ASC
					,CASE 
						WHEN @OrderAscending = 0
							THEN CASE 
									WHEN @OrderBy = 'ClosingDate'
										THEN a.ClosingDate
									WHEN @OrderBy = 'Contact'
										THEN b.IdContact
									WHEN @OrderBy = 'ListingAddress'
										THEN a.AddressDisplay
									ELSE a.IdDeal
									END
						END DESC
				) AS RowNumber
		FROM dbo.Deal a WITH (NOLOCK)
		LEFT JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		LEFT JOIN @TeamAgents T ON (
				a.IdAgentBuy = T.IdAgent
				OR a.IdAgentList = T.IdAgent
				OR a.CreatedBy = T.IdAgent
				)
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				a.IdAccount = @IdAccount
				OR a.IdAccountHierarchy LIKE @IdAccountHierarchy + '%'
				)
			AND (
				a.IdAgentBuy = @IdAgent
				OR a.IdAgentList = @IdAgent
				OR (
					(
						@IdAgent IS NULL
						AND @ChildRole IS NULL
						)
					OR T.IdAgent IS NOT NULL
					)
				OR a.CreatedBy = @IdAgent
				)
			AND a.Active = 'Y'
			AND a.IdDealType = CASE 
				WHEN @Channel = 1
					THEN 10
				WHEN @Channel = 2
					THEN 20
				ELSE a.IdDealType
				END
			AND a.IdDealStatus = ISNULL(@DealStatus, a.IdDealStatus)
			AND 1 = CASE 
				WHEN ISNULL(@SearchTerm, '') = ''
					THEN 1
				WHEN Convert(VARCHAR, a.AddressDisplay) LIKE '%' + @SearchTerm + '%'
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
		,AddressDisplay  as DisplayAddress
		,ListingPrice
		,MLSId
		,ContractPrice
		,ClosingDate
		,IdDealSide
		,IdAgentBuy
		,IdAgentList
		,DateCreated
		,CreatedBy
		,IdDealStatus
		,IdDealType
		,IdContact
		,PaidDate
		,(
			SELECT COUNT(*)
			FROM CTEResults
			) AS [TotalResults]
	FROM CTEResults WITH (NOLOCK)
	-- set pagination bounds
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDeals
	TO [crm]