SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GGSIR_GetAgentSenderAddressReport') IS NOT NULL
	DROP PROCEDURE usp_Report_GGSIR_GetAgentSenderAddressReport
GO

CREATE PROCEDURE [dbo].[usp_Report_GGSIR_GetAgentSenderAddressReport] @IdAccountgroup INT
	,@IdAccount INT
	,@IdUser INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountgroup

	SELECT AgentName = ISNULL(AgentNameFirst, '') + ' ' + ISNULL(AgentNameLast, '')
		,AgentEmail = ISNULL(B.ContactEmail, ISNULL(A.AgentEmail, ''))
		,IdAccount = A.IdAccount
		,IdAccountGroup = A.IdAccountGroup
		,IdWebsite = A.IdWebsite
	INTO #TEMP
	FROM CRM.dbo.Cache_Agent A
	INNER JOIN CRM.dbo.vw_AppUser_AppUserContexts B ON A.IdAgent = B.IdAgent
		AND a.IdAccount = b.IdAccount
		AND A.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdWebsite = @IdWebsite
		AND dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup, b.IdAccount) = @IdAccount
		AND b.IdAccountGroup = @IdAccountgroup

	SELECT AgentName
		,AgentEmail
		,AgentOffice = C.AccountName
	INTO #TEMP1
	FROM #TEMP D
	LEFT JOIN crm.dbo.Cache_ParentAccounts C ON D.IdAccount = C.IdAccount
		AND D.IdAccountGroup = C.IdAccountGroup

	SELECT AgentName
		,AgentEmail = CASE 
			WHEN AgentEmail NOT LIKE '%@ggsir.com'
				THEN '<font color=red>' + AgentEmail + '</font>'
			ELSE AgentEmail
			END
	--AgentOffice
	FROM #TEMP1
	ORDER BY AgentName
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GGSIR_GetAgentSenderAddressReport]
	TO [crm]