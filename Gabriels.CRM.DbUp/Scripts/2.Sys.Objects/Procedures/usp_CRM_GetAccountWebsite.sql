SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetAccountWebsite] @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdWebsite INT
	DECLARE @VelocityWebsiteUrl NVARCHAR(50) = 'velocity.crm.gabriels.net'

	SELECT @IdWebsite = Idwebsite
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--SET @VelocityWebsiteUrl = (SELECT TOP 1 ISNULL(WebsiteUrl, 'velocity.crm.gabriels.net') FROM  Configuration_Website_Domains WHERE IdWebsite = @IdWebsite ORDER BY IdWebsiteDomain)
	
	SELECT @VelocityWebsiteUrl = WebsiteUrl
	FROM Configuration_AccountGroupCRMUrlAssociation
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	IF @IdAccountGroup = 434
	BEGIN
		SELECT 'www.gabriels.net' AS WebsiteUrl
			,434 AS IdWebsite
			,434 AS ClientIdWebsite
			,'Gabriels CRM' AS Websitename
			,@VelocityWebsiteUrl AS VelocityWebsiteUrl
	END
	ELSE IF @IdWebsite IN (
			288
			,398
			)
	BEGIN
		SELECT WebsiteUrl
			,A.IdWebsite
			,A.ClientIdWebsite
			,'Golden Gate Sothebys International Realty' AS WebsiteName
			,@VelocityWebsiteUrl AS VelocityWebsiteUrl
			,cw.AccountHierarchy AS CorpWebsiteAccountHierarchy
		FROM dbo.Cache_ParentAccounts A
		LEFT JOIN Cache_Websites_AccountHierarchy cw WITH (NOLOCK) ON a.IdWebSite = cw.IdWebsite
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END
	ELSE
	BEGIN
		SELECT CASE WHEN (BD.IdWebsite IS NOT NULL) THEN BD.DomainName ELSE A.WebsiteUrl END AS WebsiteUrl
			,A.IdWebsite
			,A.ClientIdWebsite
			,A.WebsiteName
			,@VelocityWebsiteUrl AS VelocityWebsiteUrl
			,cw.AccountHierarchy AS CorpWebsiteAccountHierarchy
		FROM dbo.Cache_ParentAccounts A
		LEFT JOIN Cache_Websites_AccountHierarchy cw WITH (NOLOCK) ON a.IdWebSite = cw.IdWebsite
		LEFT JOIN BrokerWebsite_Domain BD WITH (NOLOCK) ON a.IdWebsite = BD.IdWebsite
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAccountWebsite
	TO [crm]