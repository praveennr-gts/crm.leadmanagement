SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_MassEmailContactStats] @IdCampaign INT
	,@IdAppUserContext INT
	,@ClickThroughUrl VARCHAR(200) = NULL
	,@ValidationStatus INT = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = NULL
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
	,@IsDownload BIT = 0
AS
BEGIN
	DECLARE @MaxAllowedRecords INT = 100
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent NVARCHAR(50)
		,@IdWebsite INT
		,@AuthenticationToken VARCHAR(500) = ''
		,@AccountHierarchy NVARCHAR(255)
		,@ChildRole VARCHAR(100) = NULL
		,@HasAccess BIT = 0
		,@IsSecondaryOwners BIT = 0
		,@IsAgent BIT = 0
		,@Recordtype INT
	DECLARE @ChildRoles TABLE (IdAgent NVARCHAR(50))

	SELECT @IdAccount = A.IdAccount
		,@IdAccountGroup = A.IdAccountGroup
		,@AuthenticationToken = A.AuthenticationToken
		,@IdAgent = CA.IdAgent
		,@AccountHierarchy = A.AccountHierarchy
		,@Recordtype = A.RecordType
	FROM dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK)
	LEFT JOIN Cache_Agent CA WITH (NOLOCK) ON CA.IdAgent = A.IdAgent
		AND CA.IdAccountGroup = A.IdAccountGroup
	WHERE A.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts CP WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_ContactSecondaryOwners
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT @ChildRole = CASE 
				WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1
					THEN 'Clearing Center Consultant'
				ELSE CASE 
						WHEN dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1
							THEN 'City Realty Consultant'
						END
				END

		IF (@ChildRole IS NOT NULL)
		BEGIN
			SET @IsSecondaryOwners = 1

			INSERT INTO @ChildRoles
			SELECT AC.IdAgent
			FROM dbo.vw_AppUser_AppUserContexts AC WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
			WHERE AC.Active = 'Y'
				AND AC.IdAccountGroup = @IdAccountGroup
				AND R.IdWebsite = @IdWebsite
				AND R.RoleName = @ChildRole
		END
	END

	SET @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Campaign a WITH (NOLOCK)
			LEFT JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
			LEFT JOIN dbo.Queue_DripEmail qd WITH (NOLOCK) ON a.IdCampaign = qd.IdCampaign
			LEFT JOIN @ChildRoles CR ON CR.IdAgent = a.CreatedBy
			WHERE a.IdCampaign = @IdCampaign
				AND (
					(a.CreatedBy = ISNULL(@IdAgent, a.CreatedBy))
					OR qd.AuthenticationToken = @AuthenticationToken
					OR CR.IdAgent IS NOT NULL
					)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					b.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
			)
	BEGIN
		SET @HasAccess = 1
	END

	SET @RecordsTo = ISNULL(@RecordsTo, @RecordsFrom + @MaxAllowedRecords - 1);

	SELECT DISTINCT IdContact
	INTO #ClickThroughContacts
	FROM dbo.CampaignEmailImpressions a WITH (NOLOCK)
	INNER JOIN CampaignEmail b WITH (NOLOCK) ON a.IdCampaignEmail = b.IdCampaignEmail
	WHERE a.IdCampaign = @IdCampaign
		AND a.ValidationStatus = 10

	IF(@Recordtype = 2 AND @IsSecondaryOwners = 0)
	BEGIN
		SET @IsAgent = 1
	END

	SELECT b.IdContact
		,ISNULL(c.Firstname, '') + ' ' + ISNULL(c.LastName, '') AS Name
		,ce.Email
		,cp.Phone
		,CASE 
			WHEN ci.ValidationStatus = 1
				AND ctc.IdContact IS NOT NULL
				THEN 10
			ELSE ISNULL(ci.ValidationStatus, b.ValidationStatus)
			END AS ValidationStatus
		,b.IdCampaignEmail
		,b.IdCampaign
		,ISNULL(ci.ClickThroughURL, '') AS ClickThroughURL
		,Dense_Rank() OVER (
			ORDER BY CASE 
					WHEN @OrderAscending = 1
						THEN b.IdCampaignEmail
					END ASC
				,CASE 
					WHEN @OrderAscending = 0
						THEN b.IdCampaignEmail
					END DESC
			) AS RowNumber
		,IdAppUserContext
		,C.IdAgent
	INTO #Results
	FROM dbo.CampaignEmail b
	INNER JOIN dbo.Campaign a
	ON b.IdCampaign = a.IdCampaign
	LEFT JOIN CampaignEmailImpressions ci ON b.IdCampaignEmail = ci.IdCampaignEmail
	LEFT JOIN dbo.Contact c ON b.IdContact = c.IdContact
	LEFT JOIN ContactEmails ce ON c.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp ON c.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	LEFT JOIN #ClickThroughContacts ctc ON b.IdContact = ctc.IdContact
	WHERE @HasAccess = 1
		AND b.IdCampaign = @IdCampaign
		AND 1 = CASE 
			WHEN (ISNULL(cast(@ValidationStatus AS VARCHAR), '') = '' AND ISNULL(b.DateSent, '') <> '')
				THEN 1
			WHEN (
					@ValidationStatus IN (
						0
						,- 1
						,- 100
						)
					AND b.ValidationStatus = @ValidationStatus
					AND ISNULL(b.DateSent, '') <> ''
					)
				THEN 1
			WHEN (
					@ValidationStatus = 2
					AND b.IdCampaignEmail IN (
						SELECT IdCampaignEmail
						FROM dbo.CampaignEmail WITH (NOLOCK)
						WHERE b.IdCampaign = @IdCampaign
							AND ISNULL(b.DateSent, '') = ''
						)
					)
				THEN 1
			WHEN (
					ISNULL(cast(@ValidationStatus AS VARCHAR), '') <> ''
					AND @ValidationStatus <> 0
					AND ci.ValidationStatus = @ValidationStatus
					AND ISNULL(b.DateSent, '') <> ''
					)
				THEN 1
			ELSE 0
			END
		AND 1 = CASE 
			WHEN ISNULL(@ClickThroughUrl, '') = ''
				THEN 1
			WHEN ISNULL(@ClickThroughUrl, '') <> ''
				AND ci.ClickThroughURL = @ClickThroughUrl
				THEN 1
			ELSE 0
			END
	
	IF(@IsDownload = 1)
	BEGIN
		IF(@IsAgent = 1)
		BEGIN
		SELECT DISTINCT IdContact
		,Name
		,Email
		,Phone
		,ValidationStatus
		,IdCampaignEmail
		,IdCampaign
		,ClickThroughUrl AS 'ClickThroughUrl_$'
		,RowNumber
		FROM #Results WITH (NOLOCK)
		WHERE IdAgent = @IdAgent AND RowNumber BETWEEN @RecordsFrom
				AND @RecordsTo
		ORDER BY RowNumber;
		END
		ELSE
		BEGIN
			SELECT DISTINCT IdContact
			,Name
			,Email
			,Phone
			,ValidationStatus
			,IdCampaignEmail
			,IdCampaign
			,ClickThroughUrl AS 'ClickThroughUrl_$'
			,RowNumber
		FROM #Results WITH (NOLOCK)
		WHERE RowNumber BETWEEN @RecordsFrom
				AND @RecordsTo
		ORDER BY RowNumber;
		END
	END
	
	IF(@IsDownload = 0)
	BEGIN
	SELECT DISTINCT IdContact
		,Name
		,Email
		,Phone
		,ValidationStatus
		,IdCampaignEmail
		,IdCampaign
		,ClickThroughUrl AS 'ClickThroughUrl_$'
		,RowNumber
	FROM #Results WITH (NOLOCK)
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;
	END
  
	SELECT ISNULL(MAX(RowNumber), 0) AS TotalResults
	FROM #Results
END
GO

GRANT EXEC
	ON [usp_CRM_MassEmailContactStats]
	TO CRM