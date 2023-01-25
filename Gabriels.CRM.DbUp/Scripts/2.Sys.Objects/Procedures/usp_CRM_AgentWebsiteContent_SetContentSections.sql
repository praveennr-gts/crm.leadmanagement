SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SetContentSections') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SetContentSections
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SetContentSections] @IdAppUser INT
	,@Sections SectionTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.Title = B.Title
		,A.[Key] = B.[Key]
		,A.PreviewImage = B.PreviewImage
		,A.IsPlaceholder = B.IsPlaceholder
		,A.FixedSection = B.FixedSection
		,A.[Order] = B.[Order]
		,A.OriginalOrder = B.OriginalOrder
		,A.Enabled = B.Enabled
	FROM AgentWebsite_ContentSections A
	INNER JOIN @Sections B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_ContentSections (
		IdAppuser
		,Title
		,[Key]
		,PreviewImage
		,IsPlaceholder
		,FixedSection
		,[Order]
		,OriginalOrder
		,[Enabled]
		)
	SELECT @IdAppuser
		,Title
		,[Key]
		,PreviewImage
		,IsPlaceholder
		,FixedSection
		,[Order]
		,OriginalOrder
		,[Enabled]
	FROM @Sections
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SetContentSections]
	TO [crm]