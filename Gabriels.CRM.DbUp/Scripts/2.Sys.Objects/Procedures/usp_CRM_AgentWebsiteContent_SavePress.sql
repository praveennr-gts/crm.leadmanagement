SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SavePress') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SavePress
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SavePress] @IdAppUser INT
	,@Press PressTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.IMAGE = B.IMAGE
		,A.Description = B.Description
		,A.Source = B.Source
		,A.Url = B.Url
		,A.DateCreated = B.DateCreated
	FROM AgentWebsite_Press A
	INNER JOIN @Press B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_Press (
		IdAppuser
		,Title
		,IMAGE
		,Description
		,Source
		,Url
		,DateCreated
		)
	SELECT @IdAppuser
		,Title
		,IMAGE
		,Description
		,Source
		,Url
		,DateCreated
	FROM @Press
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SavePress]
	TO [crm]