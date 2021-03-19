SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE dbo.[usp_CRM_GetSpamEmailsWithContactCount]
    @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100)
	,@RecordsFrom INT = 1
	,@RecordsTo INT = 20
	,@OrderBy NVARCHAR(50) = NULL
	,@OrderAscending BIT = 1
	,@SearchTerm NVARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@RecordType INT
		,@IsManager BIT = 0
		,@IsAgent BIT = 0

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			WHEN RecordType = 3
				THEN ''
			END
		,@RecordType = A.RecordType
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF (
			(dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1)
			OR (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1)
			)
	BEGIN
		SET @IsManager = 1
	END

	IF @RecordType=2
	BEGIN
	SET @IsAgent=1
	END

	
	BEGIN
		WITH CTE_AdminSpamEmailCount
		AS (
			SELECT EMAIL
				,COUNT(IdContact) ContactCount
			FROM (
				SELECT DISTINCT e.Email
					,c.IdContact
				FROM Contact C WITH (NOLOCK)
				INNER JOIN ContactEmails E WITH (NOLOCK) ON E.IdContact = C.IdContact
					AND E.[Primary] = 1
				LEFT JOIN SpamEmails S WITH (NOLOCK) ON S.Email = E.Email
				INNER JOIN AppUser_Contexts A WITH (NOLOCK) ON A.IdAccountGroup = C.IdAccountGroup
				WHERE (
						c.Active = 1
						AND ISNULL(E.Email, '') <> ''
						AND E.EMAIL <> ''
						AND A.ISACTIVE = 1
						)
					AND (
						(
							A.IdAppUserContext = @IdAppUserContext
							AND S.IsSpam = 1
							)
						OR (
							S.IdAppUserContext = @IdAppUserContext
							AND S.IsSpam = 1
							)
						)
					AND (
						C.AccountHierarchy LIKE @AccountHierarchy + '%'
						AND (
							@IdAgent = C.IdAgent
							OR ISNULL(@IdAgent, '') = ''
							)
						)
					AND (
						ISNULL(@IdAgent, '') = ''
						OR ISNULL(@IdAgent, '') <> ''
						OR C.IdAgent = @IdAgent
						OR c.IdAccountGroup = @IdAccountGroup
						)
					AND 1 = CASE 
						WHEN @IsManager = 0
							AND @IsAgent = 0
							THEN 1
						WHEN @IsManager = 1
							AND @IsAgent = 0
							THEN 1
						WHEN @IsAgent = 1
							AND ISNULL(@IdAgent, '') <> ''
							AND A.IdAppUserContext = @IdAppUserContext
							THEN 1
						END
					
				) AB
			WHERE 1 = CASE 
					WHEN ISNULL(@SearchTerm, '') = ''
						THEN 1
					WHEN Email LIKE '%' + @SearchTerm + '%'
						THEN 1
					ELSE 0
					END
			GROUP BY Email
			)
		SELECT *
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN @OrderAscending = 1
							THEN CASE 
									WHEN @OrderBy = 'ContactCount'
										THEN CAST(ContactCount AS VARCHAR)
									WHEN @OrderBy = 'Email'
										THEN Email
									END
						END ASC
					,CASE 
						WHEN @OrderAscending = 0
							THEN CASE 
									WHEN @OrderBy = 'ContactCount'
										THEN CAST(ContactCount AS VARCHAR)
									WHEN @OrderBy = 'Email'
										THEN Email
									END
						END DESC
				) RN
		INTO #AdminSpamEmailContactCount
		FROM CTE_AdminSpamEmailCount

		SELECT Email
			,ContactCount
		FROM #AdminSpamEmailContactCount
		WHERE RN BETWEEN @RecordsFrom
				AND @RecordsTo
		ORDER BY RN

		SELECT TotalRecords = count(*)
		FROM #AdminSpamEmailContactCount

		DROP TABLE #AdminSpamEmailContactCount
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetSpamEmailsWithContactCount]
	TO [crm]