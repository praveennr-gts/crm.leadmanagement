SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_CRM_GetMLSWithoutSelectedOffices] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN AppUser_Contexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IsDefault = 1
		AND b.IdAppUser = @IdAppUser

	SELECT a.IdMLS
		,a.MLSName
	FROM BrokerWebsite_MLS a WITH (NOLOCK)
	LEFT JOIN BrokerWebsite_MLSOffices b WITH (NOLOCK) ON a.IdMLS = b.IdMLS
	WHERE a.IdWebsite = @IdWebsite
		AND b.IdMLS IS NULL
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetMLSWithoutSelectedOffices
	TO [crm]