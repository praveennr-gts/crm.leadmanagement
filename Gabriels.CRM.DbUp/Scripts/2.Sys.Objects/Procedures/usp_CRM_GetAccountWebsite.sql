SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAccountWebsite') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAccountWebsite
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAccountWebsite]
	@IdAccountGroup INT,
	@IdAccount INT
AS
BEGIN

	DECLARE @IdWebsite INT
	
	SELECT @IdWebsite = Idwebsite FROM
	dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount
	

	IF @IdAccountGroup = 434
		BEGIN
			SELECT 'www.gabriels.net' AS WebsiteUrl, 434 AS IdWebsite, 434 AS ClientIdWebsite, 'Gabriels CRM' AS Websitename
		END
	
	ELSE IF @IdWebsite in(288,398)
		BEGIN 
			SELECT WebsiteUrl, A.IdWebsite, A.ClientIdWebsite, 'Golden Gate Sothebys International Realty' AS WebsiteName
				FROM dbo.Cache_ParentAccounts A
				WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount
		END	
		
	ELSE
		BEGIN
			SELECT WebsiteUrl, A.IdWebsite, A.ClientIdWebsite, A.WebsiteName
			FROM dbo.Cache_ParentAccounts A
			WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount
		END

END
GO

GRANT EXEC 
	ON [dbo].[usp_CRM_GetAccountWebsite]
	TO [crm]
