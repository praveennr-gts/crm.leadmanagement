SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContactTagsForDrip') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContactTagsForDrip
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContactTagsForDrip] @IdAppUser INT
	,@IncludePredefined BIT = 1
	,@IncludeCompany BIT = 1
	,@IncludeCreatedByInfo BIT = 0
	,@IncludeCompanySendOnly BIT = 1
	,@IdAgents NVarCharTVP READONLY
	,@OnBehalfOfMultipleAgents BIT = 0
	WITH RECOMPILE
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountgroup INT
		,@IdAgentAppUser INT = NULL
		,@IdAgent VARCHAR(50) = NULL
		,@AccountHierarchy VARCHAR(200)
		,@IdWebsite INT



	SELECT @IdAccount = dbo.[udf_CRM_GetPrimaryAccount](IdAccountgroup, IdAccount)
		,@IdAccountgroup = IdAccountgroup
		,@AccountHierarchy = AccountHierarchy
	FROM appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
	
	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts 
	WHERE IdAccountGroup = @IdAccountgroup
	AND IdAccount = @IdAccount

	SELECT @IdAgent = Value
	FROM @IdAgents

	SELECT @IdAgentAppUser = IdAppUser,
	@AccountHierarchy = AccountHierarchy
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdRecord = @IdAgent

	SELECT @IncludeCompanySendOnly = dbo.udf_IsUserAuthorized(@IdAppUser, 'send-email-company-send-only-tag')

	SELECT DISTINCT co.IdTag
		,co.NAME AS NAME
		,co.IsPredefined
		,co.IsCompany
		,0 AS 'NumberOfContacts'
		,au.FirstName + ' ' + au.LastName AS 'UserName'
		,co.IsRestricted
		,co.[Key] AS 'Key'
		,co.IsCompanySendOnly
	FROM Configuration_Tags Co WITH (NOLOCK)
	LEFT JOIN AppUser au WITH (NOLOCK) ON @IncludeCreatedByInfo = 1
		AND Co.IdAppUser = au.IdAppUser
	LEFT JOIN Cache_ParentAccounts CP
		ON Co.IdAccountGroup = CP.IdAccountGroup AND Co.IdAccount = CP.IdAccount
	WHERE CP.IdWebsite = @IdWebsite
		AND co.IdAccountGroup = @IdAccountGroup
		AND (
			co.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR co.IdAccount = 0
			OR co.AccountHierarchy LIKE @AccountHierarchy+'%'
			OR @AccountHierarchy LIKE co.AccountHierarchy+'%'
			)

		AND (
			(
				@OnBehalfOfMultipleAgents = 0
				AND (
					co.IdAppUser = ISNULL(@IdAgentAppUser, @IdAppUser)
					OR (
						@IncludePredefined = 1
						AND co.IsPredefined = 1
						)
					OR (
						@IncludeCompany = 1
						AND co.IsCompany = 1
						)
					OR (
						@IncludeCompanySendOnly = 1
						AND co.IsCompanySendOnly = 1
						)
					)
				)
			OR (
				@OnBehalfOfMultipleAgents = 1
				AND co.IsPredefined = 1
				)
			)
	ORDER BY NAME
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetContactTagsForDrip
	TO [crm]