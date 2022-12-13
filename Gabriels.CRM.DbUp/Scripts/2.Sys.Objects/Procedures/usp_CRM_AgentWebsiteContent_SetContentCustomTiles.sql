SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SetContentCustomTiles') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SetContentCustomTiles
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SetContentCustomTiles] @IdAppUser INT
	,@Tiles TileTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.IMAGE = B.IMAGE
		,A.Url = B.Url
		,A.OrderNo = B.OrderNo
	FROM AgentWebsite_ContentCustomTiles A
	INNER JOIN @Tiles B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_ContentCustomTiles (
		IdAppuser
		,Title
		,IMAGE
		,Url
		,OrderNo
		)
	SELECT @IdAppuser
		,Title
		,IMAGE
		,Url
		,OrderNo
	FROM @Tiles
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SetContentCustomTiles]
	TO [crm]