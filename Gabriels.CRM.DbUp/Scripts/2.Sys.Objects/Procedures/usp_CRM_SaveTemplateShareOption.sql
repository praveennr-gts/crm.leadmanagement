SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DECLARE @TemplateShare ShareTVP, @IdAppUsers IntTVP
--INSERT INTO @TemplateShare([IdRegion],[IdAccount],[IdRole])
--SELECT '','',727

--EXEC [usp_CRM_SaveTemplateShareOption] @IdAppUserContext = 10020, @IdTemplate = 608, @IsShared = 0, @IdAppUsers = @IdAppUsers, @TemplateShare = @TemplateShare

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveTemplateShareOption] @IdAppUserContext INT
	,@IdTemplate INT
	,@IsShared BIT
	,@IdAppUsers IntTVP READONLY
	,@TemplateShare ShareTVP READONLY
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

	EXEC [usp_CRM_AddEditTemplateShare] @IdAppUserContext = @IdAppUserContext
		,@IdTemplate = @IdTemplate
		,@TemplateShare = @TemplateShare

	IF EXISTS (
			SELECT 1
			FROM dbo.Templates
			WHERE IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		UPDATE dbo.Templates
		SET IsShared = @IsShared
		WHERE IdTemplate = @IdTemplate

		DELETE
		FROM [Template_Users]
		WHERE [IdTemplate] = @IdTemplate

		IF @IsShared = 0
			INSERT INTO [Template_Users] (
				[IdTemplate]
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
	ON [dbo].usp_CRM_SaveTemplateShareOption
	TO [crm]