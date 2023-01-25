SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SaveCustomContent') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SaveCustomContent
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SaveCustomContent] @IdAppUser INT
	,@CustomContent CustomContentTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.Text = B.Text
		,A.Enabled = B.Enabled
		,A.PreviewText = B.PreviewText
		,A.Index = B.Index
		,A.[_Index] = B.[_Index] 
	FROM AgentWebsite_CustomContent A
	INNER JOIN @CustomContent B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_CustomContent (
		IdAppuser
		,Title
		,Text
		,Enabled
		,PreviewText
		,[Index]
		,[_Index]
		,Id
		)
	SELECT @IdAppuser
		,Title
		,Text
		,Enabled
		,PreviewText
		,[Index]
		,[_Index]
		,Id
	FROM @CustomContent
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SaveCustomContent]
	TO [crm]