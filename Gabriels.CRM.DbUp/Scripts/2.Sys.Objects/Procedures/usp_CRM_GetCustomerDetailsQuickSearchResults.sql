--SET ANSI_NULLS ON
--GO

--SET QUOTED_IDENTIFIER ON
--GO

--IF OBJECT_ID('usp_CRM_GetCustomerDetailsQuickSearchResults') IS NOT NULL
--	DROP PROCEDURE usp_CRM_GetCustomerDetailsQuickSearchResults
--GO

--CREATE PROCEDURE [dbo].[usp_CRM_GetCustomerDetailsQuickSearchResults] ---3,'irina',50
--	@IdAppUser INT
--	,@SearchTerm VARCHAR(30)
--	,@ResultCount INT = 5
--AS
--BEGIN
--	DECLARE @IdAccountGroup INT
--		,@IdAccount INT
--		,@IdAgent VARCHAR(30)

--	SELECT @IdAccountGroup = IdAccountGroup
--		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
--		,@IdAgent = CASE 
--			WHEN Recordtype = 2
--				THEN IdRecord
--			ELSE NULL
--			END
--	FROM AppUser WITH (NOLOCK)
--	WHERE IdAppUser = @IdAppUser

--	SELECT TOP (@ResultCount) a.NAME AS Title
--		,b.Email AS Subtitle
--		,k.IdLead AS Id
--	FROM Contact a WITH (NOLOCK)
--	INNER JOIN Lead k WITH (NOLOCK) ON a.idcontact = k.IdContact
--	LEFT JOIN ContactEmails b WITH (NOLOCK) ON a.Idcontact = b.IdContact
--		AND b.[Primary] = 1
--	WHERE a.IdAccountGroup = @IdAccountGroup
--		AND (
--			a.IdAccount = @IdAccount
--			OR @IdAccount = 0
--			)
--		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
--		AND (
--			a.NAME LIKE '%' + @SearchTerm + '%'
--			OR b.Email LIKE '%' + @SearchTerm + '%'
--			)
--		AND Active = 1
--		AND EXISTS(SELECT 1  FROM ContactTypes CT WITH (NOLOCK) INNER JOIN Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
--					WHERE CT.IdContact = A.IdContact AND CTT.Name = 'Customer' )
--END
--GO

--GRANT EXEC
--	ON [dbo].usp_CRM_GetCustomerDetailsQuickSearchResults
--	TO [crm]