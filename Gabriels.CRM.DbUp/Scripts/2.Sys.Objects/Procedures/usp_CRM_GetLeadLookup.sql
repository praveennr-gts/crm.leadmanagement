SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetLeadLookup') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetLeadLookup
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetLeadLookup]
	@IdAppUserContext INT,
	@SearchTerm VARCHAR(100)
AS 
BEGIN

	DECLARE @IdAccount INT,
		@IdAccountGroup INT,
		@IdAgent VARCHAR(30)

	SELECT 
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount),
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = CASE 
						WHEN RecordType > 2 
							THEN NULL 
						ELSE IdAgent 
					END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT
		IdLead				= a.IdLead, 
		IdContact			= ct.IdContact,
		Name				= ISNULL(ct.Firstname,'')+' '+ISNULL(ct.LastName,''), 
		Email				= ce.Email,
		IdContactStatus		= ct.IdContactStatus,
		IdLeadType			= a.IdLeadType,
		IdEmailPreference	= ct.SubscribedToEmails,
		IdAgent				= ISNULL(ct.IdAgent,''),
		LastActive			= a.DateLastActive,
		DateCreated			= ct.DateCreated
	FROM Contact ct  WITH(NOLOCK)
		LEFT JOIN dbo.lead a  WITH(NOLOCK)
			ON a.IdContact = ct.IdContact
		LEFT JOIN ContactEmails ce
			ON ct.IdContact = ce.IdContact 
			AND ce.[Primary] = 1					
	WHERE 
		ct.IdAgent=ISNULL(@IdAgent,ct.IdAgent)
		AND (ct.IdAccount = @IdAccount OR @IdAccount = 0)
		AND ct.IdAccountGroup = @IdAccountGroup
		AND ct.IdContactStatus > 0
		AND ct.Active = 1
		AND 1 = CASE 
					WHEN ISNULL(@SearchTerm,'') = '' 
						THEN 1
					WHEN (ISNULL(ct.Firstname,'')+' '+ISNULL(ct.LastName,'') LIKE '%'+@SearchTerm+'%') 
						THEN 1
					ELSE 0 END
	ORDER BY ct.FirstName+' '+ct.LastName ASC

END
		
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLeadLookup
	TO [crm]