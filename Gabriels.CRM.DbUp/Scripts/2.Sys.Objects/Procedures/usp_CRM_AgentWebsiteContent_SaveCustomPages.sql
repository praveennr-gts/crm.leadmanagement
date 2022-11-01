IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SaveCustomPages') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SaveCustomPages
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SaveCustomPages] @IdAppUser INT
	,@CustomPages CustomPageTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.TEXT = B.TEXT
		,A.Enabled = B.Enabled
	FROM AgentWebsite_CustomPage A
	INNER JOIN @CustomPages B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_CustomPage (
		IdAppuser
		,Title
		,TEXT
		,Enabled
		)
	SELECT @IdAppuser
		,Title
		,TEXT
		,Enabled
	FROM @CustomPages
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SaveCustomPages]
	TO [crm]