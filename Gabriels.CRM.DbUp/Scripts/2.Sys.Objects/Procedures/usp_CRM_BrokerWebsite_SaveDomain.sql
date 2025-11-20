SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveDomain] @IdAppUser INT
	,@DomainName VARCHAR(200)
	,@SSLCertificateFileName VARCHAR(500) = NULL
	,@SSLCertificateFilePath VARCHAR(500) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_Domain
			WHERE IdWebsite = @IdWebsite
			)
		UPDATE BrokerWebsite_Domain
		SET DomainName = @DomainName
			,SSLCertificateFileName = ISNULL(@SSLCertificateFileName, SSLCertificateFileName)
			,SSLCertificateFilePath = ISNULL(@SSLCertificateFilePath, SSLCertificateFilePath)
		WHERE IdWebsite = @IdWebsite
	ELSE
		INSERT INTO BrokerWebsite_Domain (
			IdWebsite
			,DomainName
			,SSLCertificateFileName
			,SSLCertificateFilePath
			,IsSslEnabled
			)
		SELECT @IdWebsite
			,@DomainName
			,@SSLCertificateFileName
			,@SSLCertificateFilePath
			,0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveDomain
	TO [crm]