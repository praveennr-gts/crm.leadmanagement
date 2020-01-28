SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_SetFavoriteEmailTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_SetFavoriteEmailTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_SetFavoriteEmailTemplate] (
	@IdAppUser INT
	,@IdEmailTemplate INT
	,@IsFavorite BIT
	)
AS
BEGIN
	IF (@IsFavorite = 0)
		DELETE
		FROM FavoriteEmailTemplates
		WHERE IdEmailTemplate = @IdEmailTemplate
	ELSE IF NOT EXISTS (
			SELECT TOP 1 1
			FROM FavoriteEmailTemplates WITH (NOLOCK)
			WHERE IdEmailTemplate = @IdEmailTemplate
			) AND @IsFavorite = 1
		INSERT INTO FavoriteEmailTemplates (
			IdAppUser
			,IdEmailTemplate
			)
		SELECT @IdAppUser IdAppUser
			,@IdEmailTemplate IdEmailTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SetFavoriteEmailTemplate
	TO [crm]