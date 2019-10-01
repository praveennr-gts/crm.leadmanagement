SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetQuickSearchResult') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetQuickSearchResult
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetQuickSearchResult] @Term VARCHAR(100)
	,@AuthenticationToken VARCHAR(500)
AS
BEGIN
	DECLARE @IdUser VARCHAR(500)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdUser = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAccountHierarchy = IdAccountHierarchy
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT TOP 10
		c.IdContact AS ResultId,
		'Contact' AS ResultType,
		FirstName+' '+LastName AS DisplayName,
		CASE WHEN ISNULL(FirstName+' '+LastName, '') <> '' THEN FirstName+' '+LastName ELSE '[no name]' END +
		CASE WHEN ISNULL(cp.Phone, '') <> '' THEN ('<br/>' + cp.Phone) ELSE '' END +
		CASE WHEN ISNULL(ce.Email, '') <> '' THEN ('<br/>' + ce.Email) ELSE '' END
		AS DisplayHTML,
		'/ContactDetail/' + CONVERT(VARCHAR,c.IdContact) AS Link,
		'_blank' AS LinkTarget
	FROM dbo.Contact c 
	LEFT JOIN ContactEmails ce
					ON c.IdContact=ce.IdContact and ce.[Primary] =1
				LEFT JOIN ContactPhones cp
					ON c.IdContact=cp.IdContact and cp.[Primary]=1
	WHERE (FirstName+' '+LastName LIKE '%' + @Term + '%' OR cp.Phone LIKE '%' + @Term + '%' OR ce.Email LIKE '%' + @Term + '%')
	AND IdAgent = ISNULL(@IdUser, IdAgent)
	AND (IdAccount = @IdAccount OR @IdAccount = 0 OR c.IdAccountHierarchy LIKE @IdAccountHierarchy + '%')
	AND IdAccountGroup = @IdAccountGroup
END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetQuickSearchResult
	TO [crm]