SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSetStyleGuide] @IdAppUser INT
	,@PrimaryColor VARCHAR(100) = NULL
	,@SecondaryColor VARCHAR(100) = NULL
	,@TertiaryColor VARCHAR(100) = NULL
	,@AccentColor VARCHAR(100) = NULL
	,@PrimaryFont VARCHAR(200) = NULL
	,@SecondaryFont VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdAppUser = @IdAppUser

	DELETE
	FROM BrokerWebsite_StyleGuide
	WHERE IdWebsite = @IdWebsite

	INSERT INTO BrokerWebsite_StyleGuide (
		IdWebsite
		,PrimaryColor
		,SecondaryColor
		,TertiaryColor
		,AccentColor
		,PrimaryFont
		,SecondaryFont
		)
	SELECT @IdWebsite
		,@PrimaryColor
		,@SecondaryColor
		,@TertiaryColor
		,@AccentColor
		,@PrimaryFont
		,@SecondaryFont
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSetStyleGuide
	TO [crm]