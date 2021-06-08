SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetLatestLeadMessage] @IdAppUserContext INT
	,@RecordCount INT = 10
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @AccountHierarchy NVARCHAR(400)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@IdWebsite INT

	SELECT @AccountHierarchy = A.AccountHierarchy
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAccountGroup = A.IdAccountGroup
		,@IdAgent = CASE 
			WHEN A.RecordType = 2
				THEN A.IdAgent
			ELSE NULL
			END
		,@IdAppUser = A.IdAppUser
		,@IdWebsite = B.IdWebsite
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAppUserContext = @IdAppUserContext

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Website_LeadTypes
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	IF ISNULL(@IdAgent, '') = ''
	BEGIN
		SELECT TOP (@RecordCount) Name = ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
			,IdLead = b.IdLead
			,[Message] = REPLACE(a.[Message], '\n', '<br/>')
			,Title = ISNULL(c.Title, '')
			,IdRecord = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'SothebysRealty.COM-' + a.IdRecord
				WHEN a.IdRecord LIKE '527-l-%'
					THEN 'Elliman.com' ----REPLACE (a.IdRecord,'527-l-','526-l-')
				ELSE a.IdRecord
				END
			,RecordType = a.RecordType
			,DateCreated = a.DateCreated
			,PropertyLink = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'https://www.sothebysrealty.com/eng/sales/detail/' + a.IdRecord
				ELSE coalesce(a.ReferrerUrl, c.PropertyLink, '')
				END
			,IdContact = ct.IdContact
			,LeadAggregationSource = ISNULL(cwl.Name, '')
		FROM dbo.LeadRecordAssociation a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
		LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdRecord = c.IdRecord
		LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
			AND cu.SharedIdAppUser = @IdAppUser
		LEFT JOIN dbo.Configuration_Website_LeadTypes cwl WITH (NOLOCK) ON b.IdLeadType = cwl.IdLeadType
			AND cwl.IdWebsite = @IdWebsite
		WHERE (
				ct.IdAgent = ct.IdAgent
				OR cu.IdContact IS NOT NULL
				)
			AND (
				ct.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND ct.IdAccountGroup = @IdAccountGroup
			AND ct.IdContactStatus > 0
		ORDER BY a.DateCreated DESC
	END
	ELSE
	BEGIN
		SELECT A.*
		INTO #TmpContact
		FROM Contact A WITH (NOLOCK)
		LEFT JOIN dbo.Contact_Users CU WITH (NOLOCK) ON A.IdContact = CU.IdContact
			AND CU.SharedIdAppUser = @IdAppUser
		WHERE (A.IdAgent = @IdAgent)
			AND (
				A.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR A.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND A.IdAccountGroup = @IdAccountGroup
			AND A.IdContactStatus > 0

		--08/21/15: Adjust DateCreated with UTC offset for display
		SELECT TOP (@RecordCount) Name = ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
			,IdLead = b.IdLead
			,[Message] = REPLACE(a.[Message], '\n', '<br/>')
			,Title = ISNULL(c.Title, '')
			,IdRecord = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'SothebysRealty.COM-' + a.IdRecord
				WHEN a.IdRecord LIKE '527-l-%'
					THEN 'Elliman.com' ----REPLACE (a.IdRecord,'527-l-','526-l-')
				ELSE a.IdRecord
				END
			,RecordType = a.RecordType
			,DateCreated = a.DateCreated
			,PropertyLink = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'https://www.sothebysrealty.com/eng/sales/detail/' + a.IdRecord
				ELSE coalesce(a.ReferrerUrl, c.PropertyLink, '')
				END
			,IdContact = ct.IdContact
			,LeadAggregationSource = ISNULL(cwl.Name, '')
		FROM dbo.#TmpContact ct WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON ct.IdContact = b.IdContact
		INNER JOIN dbo.LeadRecordAssociation a WITH (NOLOCK) ON b.IdLead = a.IdLead
		LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdRecord = c.IdRecord
		LEFT JOIN dbo.Configuration_Website_LeadTypes cwl WITH (NOLOCK) ON b.IdLeadType = cwl.IdLeadType
			AND cwl.IdWebsite = @IdWebsite
		ORDER BY a.DateCreated DESC
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLatestLeadMessage
	TO [crm]