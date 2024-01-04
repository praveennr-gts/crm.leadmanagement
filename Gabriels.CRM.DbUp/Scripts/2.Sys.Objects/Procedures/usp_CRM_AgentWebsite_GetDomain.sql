SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_GetDomain] @IdAppUser INT
AS
BEGIN
	SELECT DomainName
		,SSLCertificate
		,IsYourDomain
		,ROW_NUMBER() OVER (
			PARTITION BY IdAppUser ORDER BY IdRequest DESC
			) AS RowNo
	INTO #DomainDetails
	FROM AgentWebsite_Domain_Request
	WHERE IdAppUser = @IdAppUser
		AND ISNULL(DomainName, '') <> ''

	SELECT DomainName
		,SSLCertificate
		,IsYourDomain 
	FROM #DomainDetails
	WHERE RowNo = 1
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_AgentWebsite_GetDomain]
	TO [crm]