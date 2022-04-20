SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveTemplateShareOption] @IdAppUserContext INT
	,@IdTemplate INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@EmailTemplateShare ShareTVP READONLY
	,@IsUserAll BIT = 0
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL
		,@IdWebsite INT

	SELECT @IdAgent = CASE 
			WHEN RecordType > 2
				THEN NULL
			ELSE IdAgent
			END
	FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppUserContext

	EXEC usp_CRM_AddEditEmailTemplateShare @IdAppUserContext = @IdAppUserContext
		,@IdTemplate = @IdTemplate
		,@EmailTemplateShare = @EmailTemplateShare

	IF EXISTS (
			SELECT 1
			FROM dbo.EmailTemplate
			WHERE CreatedBy = ISNULL(@IdAgent, CreatedBy)
			)
	BEGIN
		UPDATE dbo.EmailTemplate
		SET IsShared = @IsShared
			,IsUserAll = @IsUserAll
		WHERE IdEmailTemplate = @IdTemplate

		DELETE
		FROM EmailTemplate_Users
		WHERE IdEmailTemplate = @IdTemplate

		IF @IsShared = 0
		BEGIN
			IF @IsUserAll = 1
			BEGIN
				SELECT @IdWebsite = ClientIdWebSite
				FROM Cache_ParentAccounts a WITH (NOLOCK)
				INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
					AND a.IdAccount = b.IdAccount
				WHERE b.IdAppUserContext = @IdAppUserContext

				INSERT INTO EmailTemplate_Users (
					IdEmailTemplate
					,IdAppUser
					)
				SELECT DISTINCT @IdTemplate
					,IdAppUser
				FROM dbo.Cache_Agent a WITH (NOLOCK)
				LEFT JOIN dbo.[vw_AppUser_AppUserContexts] b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
					AND a.IdAccount = b.IdAccount
					AND a.IdAccountGroup = b.IdAccountGroup
					AND b.Active = 'Y'
					AND b.RecordType = 2
					AND b.DefaultContext = 1
				LEFT JOIN Configuration_CorpRegionWebsiteMapping CR ON CR.CorpIdWebsite = @Idwebsite
				WHERE (
						a.Idwebsite = @Idwebsite
						OR a.Idwebsite = CR.RegionIdWebsite
						)
					AND (
						b.ContextName NOT IN (
							'City Realty Consultant'
							,'Clearing Center Consultant'
							)
						OR b.IdAppUserContext IS NULL
						)
					AND b.IdAppUser IS NOT NULL
			END
			ELSE
			BEGIN
				INSERT INTO EmailTemplate_Users (
					IdEmailTemplate
					,IdAppUser
					)
				SELECT @IdTemplate
					,Value
				FROM @IdAppUsers
				WHERE Value IS NOT NULL
			END
		END

		SELECT 1 AS Result
	END
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SaveTemplateShareOption]
	TO [crm]