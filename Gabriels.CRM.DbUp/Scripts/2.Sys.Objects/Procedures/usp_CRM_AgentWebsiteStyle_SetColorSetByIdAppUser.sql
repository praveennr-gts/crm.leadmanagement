SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser] @IdAppUser INT
	,@ColorSet NVARCHAR(300)
AS
BEGIN
	UPDATE AgentWebsite_StyleManagement
	SET ColorSet = @ColorSet
	WHERE IdAppUser = @IdAppUser

	IF @@ROWCOUNT < 1
		INSERT INTO AgentWebsite_StyleManagement (
			IdAppUser
			,ColorSet
			)
		SELECT @IdAppUser
			,@ColorSet
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteStyle_SetColorSetByIdAppUser]
	TO [crm]