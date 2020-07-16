
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLatestLeadMessage') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLatestLeadMessage
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLatestLeadMessage] @IdAppUserContext INT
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

	SELECT @AccountHierarchy = A.AccountHierarchy
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAccountGroup = A.IdAccountGroup
		,@IdAgent = CASE 
			WHEN A.RecordType = 2
				THEN A.IdRecord
			ELSE NULL
			END
		,@IdAppUser = A.IdAppUser
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	WHERE AC.IdAppUserContext = @IdAppUserContext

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
			ELSE coalesce(a.ReferrerUrl,c.PropertyLink, '')
			END
		,IdContact = ct.IdContact
	FROM dbo.LeadRecordAssociation a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
	LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdRecord = c.IdRecord
	LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact AND cu.SharedIdAppUser = @IdAppUser
	WHERE (ct.IdAgent = ISNULL(@IdAgent, ct.IdAgent) OR cu.IdContact IS NOT NULL)
		AND (
			ct.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND ct.IdAccountGroup = @IdAccountGroup
		AND ct.IdContactStatus > 0
		AND 1 = CASE 
			WHEN ct.IdAccountGroup = 10
				AND ct.IdAccount = 874
				AND ISNULL(@IdAgent, '') = ''
				AND ISNULL(b.LeadFlag, '') <> 'Company Lead'
				THEN 0
			ELSE 1
			END
		AND 1 = CASE 
			WHEN @IdAccountGroup = 530
				AND ISNULL(@IdAgent, '') = ''
				AND CONVERT(DATE, a.DateCreated) <= CONVERT(DATE, GETDATE() - 7)
				THEN 0
			ELSE 1
			END
	ORDER BY a.DateCreated DESC
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLatestLeadMessage
	TO [crm]