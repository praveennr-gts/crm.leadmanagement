SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC dbo.[usp_CRM_GetSpamEmails] @IdAppUserContext INT
	,@AccountHierarchy NVARCHAR(100)
	,@PagiNation INT = 1
	,@NofRecordsPerPage INT = 50
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@RecordType INT
		,@Idwebsite INT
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
		,@AccountHierarchy = A.AccountHierarchy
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

	IF @RecordType = 2
	BEGIN
		SET @IsAgent = 1
	END

	BEGIN
		WITH CTE_AdminSpamEmails
		AS (
			SELECT DISTINCT e.Email
				,c.IdContact
			FROM Contact C WITH (NOLOCK)
			INNER JOIN ContactEmails E WITH (NOLOCK) ON E.IdContact = C.IdContact
				AND E.[Primary] = 1
			INNER JOIN SpamEmails S WITH (NOLOCK) ON S.Email = E.Email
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
				
			)
		SELECT DISTINCT c.Email
			,IdContact
			,ROW_NUMBER() OVER (
				ORDER BY EMAIL
				) RID
		INTO #AdminSpamEmails
		FROM CTE_AdminSpamEmails c

		SELECT Email
		FROM #AdminSpamEmails
		WHERE RID BETWEEN (@PagiNation - 1) * @NofRecordsPerPage + 1
				AND @PagiNation * @NofRecordsPerPage
		ORDER BY RID

		SELECT TotalRecords = count(*)
		FROM #AdminSpamEmails

		DROP TABLE #AdminSpamEmails
	END
END
GO


GRANT EXEC
	ON [dbo].[usp_CRM_GetSpamEmails]
	TO [crm]