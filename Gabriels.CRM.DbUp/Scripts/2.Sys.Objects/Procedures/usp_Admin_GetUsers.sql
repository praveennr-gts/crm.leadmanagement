SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetUsers') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetUsers
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetUsers] @IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdWebsite INT

	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdAppUser
		,Email
		,FirstName
		,LastName
		,IdRecord
		,RecordType
		,ReplyToEmail
		,Active
		,LeadRoutingEnabled
		,(
			SELECT TOP 1 Name
			FROM AppUser_Contexts auc
			WHERE auc.IdAppUser = au.IdAppUser
				AND ISNULL(IsDefault, 0) = 1
			) AS ContextName
	FROM dbo.AppUser au WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			(
				[dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount
				OR @IdAccount = 0
				)
			AND Active = 'Y'
			OR (
				@IdAccount = 83246
				AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) IN (
					517
					,3001
					,689
					)
				)
			)
	---To return Not Registered users
	
	UNION
	
	SELECT 0
		,LOWER(b.AgentEmail)
		,b.AgentNameFirst
		,b.AgentNameLast
		,b.IdAgent
		,2
		,''
		,'N'
		,'N'
		,''
	FROM dbo.appuser a WITH (NOLOCK)
	RIGHT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON a.IdRecord = b.Idagent
		AND a.IdAccountGroup = @IdAccountGroup
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (
			[dbo].[udf_CRM_GetPrimaryAccount](b.IdAccountGroup, b.IdAccount) = @IdAccount
			OR @IdAccount = 0
			OR @IdAccount = 83246
			)
		AND b.IdWebsite = @IdWebsite
		AND a.IdRecord IS NULL
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_GetUsers
	TO [crm]