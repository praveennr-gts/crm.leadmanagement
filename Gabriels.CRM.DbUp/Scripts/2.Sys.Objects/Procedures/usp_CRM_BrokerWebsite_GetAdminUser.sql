SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_GetAdminUser] @IdAccountgroup INT
	,@IdAccount INT
AS
BEGIN
	SELECT DISTINCT LTRIM(RTRIM(FirstName + ' ' + LastName)) AS Name
		,Email
		,CASE 
			WHEN (Active = 'Y')
				THEN 1
			ELSE 0
			END AS Active
		,b.ProfileImageUrl
		,a.IdAppUser
	FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
	LEFT JOIN AppUser_ProfileInfo b WITH (NOLOCK)
	ON a.IdAppuser = b.IdAppUser
	WHERE IdAccountGroup = @IdAccountgroup
		AND IdAccount = @IdAccount
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_GetAdminUser
	TO [crm]