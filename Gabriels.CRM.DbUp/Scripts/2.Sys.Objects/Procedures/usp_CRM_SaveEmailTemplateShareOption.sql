SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DECLARE @EmailTemplateShare ShareTVP, @IdAppUsers IntTVP
--INSERT INTO @EmailTemplateShare([IdRegion],[IdAccount],[IdRole])
--SELECT '','',727

--EXEC [usp_CRM_SaveEmailTemplateShareOption] @IdAppUserContext = 10020, @IdTemplate = 608, @IsShared = 0, @IdAppUsers = @IdAppUsers, @EmailTemplateShare = @EmailTemplateShare

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveEmailTemplateShareOption] @IdAppUserContext INT
	,@IdTemplate INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@EmailTemplateShare ShareTVP READONLY
AS
BEGIN
	DECLARE @IdAgent VARCHAR(50) = NULL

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
		WHERE IdEmailTemplate = @IdTemplate

		DELETE
		FROM EmailTemplate_Users
		WHERE IdEmailTemplate = @IdTemplate

		IF @IsShared = 0
			INSERT INTO EmailTemplate_Users (
				IdEmailTemplate
				,IdAppUser
				)
			SELECT @IdTemplate
				,Value
			FROM @IdAppUsers
			WHERE Value IS NOT NULL

		SELECT 1 AS Result
	END
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SaveEmailTemplateShareOption]
	TO [crm]