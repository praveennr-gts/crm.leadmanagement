SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SaveTemplateShareOption') IS NOT NULL
	DROP PROCEDURE usp_CRM_SaveTemplateShareOption
GO

CREATE PROCEDURE [dbo].[usp_CRM_SaveTemplateShareOption] @IdAppUserContext INT
	,@IdTemplate INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@EmailTemplateShare EmailTemplateShareTVP READONLY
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

	IF EXISTS (
			SELECT TOP 1 1
			FROM @EmailTemplateShare
			)
	BEGIN
		EXEC usp_CRM_AddEditEmailTemplateShare @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = @IdTemplate
			,@EmailTemplateShare = @EmailTemplateShare
	END
	ELSE
	BEGIN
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
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SaveTemplateShareOption]
	TO [crm]