SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserByEmail]
	@Email VARCHAR(500),
	@IdWebsite INT
AS
BEGIN

	DECLARE @IdAccountGroup INT, @IsBrokerWebsiteUser INT = 0, @Email_IdAccountGroup INT

	SET @IdAccountGroup = (SELECT TOP 1 IdAccountGroup FROM Cache_ParentAccounts WHERE ClientIdWebSite = @IdWebsite)
	SET @Email_IdAccountGroup = (SELECT IdAccountgroup FROM vw_AppUser_AppUserContexts WHERE Email = @Email)

	IF(@Email_IdAccountGroup >= 5000)
	BEGIN
		SET @IsBrokerWebsiteUser = 1
	END

	SELECT *
		, AuthenticationToken AS Token
		, DATEPART(YYYY, GETDATE()) AS [Year]
		, b.IdAccountGroup
		, b.IdAccount
		, b.IdAgent
		, b.RecordType
		, b.AccountHierarchy
	FROM AppUser a INNER JOIN AppUser_Contexts b
		ON a.IdAppUser = b.IdAppUser AND b.IsDefault = 1
		INNER JOIN Cache_ParentAccounts cp
		ON b.IdAccountGroup = cp.IdAccountGroup AND b.IdAccount = cp.IdAccount
	WHERE Email = @Email AND Active = 'Y' AND b.IsDefault = 1 
	AND (cp.IdWebsite = @IdWebsite OR ISNULL(@IdWebsite,0) = 0 OR @IsBrokerWebsiteUser = 1)

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserByEmail
	TO [crm]