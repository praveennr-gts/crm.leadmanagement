SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteMediaCarousel_SaveSlides] @IdAppUser INT
	,@Slides SlideTVP READONLY
AS
BEGIN

DECLARE @WebsiteURL VARCHAR(500)

Select @WebsiteURL='https://'+a.WebsiteURL
FROM Cache_ParentAccounts a
INNER JOIN AppUser_Contexts b
ON a.IdAccountGroup=b.IdAccountGroup AND a.IdAccount=b.IdAccount
WHERE b.IdAppUser=@IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM @Slides
			WHERE ISNULL(IdSlide, '') <> ''
			)
	BEGIN
		UPDATE [AgentWebsiteMediaCarousel_Slides]
		SET [IdListing] = b.[IdListing]
			,[Title] = b.[Title]
			,[clickThroughLink] = b.[clickThroughLink]
			,[ImageURL] = b.[ImageURL]
			,[videoUrl] = b.[videoUrl]
			,[Active] = b.[Active]
			,[Type] = b.[Type]
			,[OrderNo] = b.[OrderNo]
			,[Location] = b.[Location]
		FROM [AgentWebsiteMediaCarousel_Slides] a WITH (NOLOCK)
		INNER JOIN @Slides b ON a.IdSlide = b.IdSlide
		WHERE IdAppuser = @IdAppUser
			AND ISNULL(b.IdSlide, '') <> ''

			INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
	ELSE
	BEGIN
		INSERT INTO [AgentWebsiteMediaCarousel_Slides] (
			[IdListing]
			,[Title]
			,[Type]
			,[ImageURL]
			,[clickThroughLink]
			,[videoUrl]
			,[IdAppuser]
			,[Active]
			,[OrderNo]
			,[Location]
			)
		SELECT ISNULL([IdListing], '')
			,ISNULL([Title], '')
			,ISNULL([Type], '')
			,ISNULL([ImageURL], '')
			,CASE WHEN [Type]='listing' AND ISNULL([clickThroughLink],'')='' THEN @WebsiteURL+'/id/'+[IdListing]
			ELSE ISNULL([clickThroughLink],'') END
			---,ISNULL([clickThroughLink],'')
			,ISNULL([videoUrl], '')
			,ISNULL(@IdAppUser, '')
			,ISNULL([Active], '')
			,ISNULL([OrderNo], '')
			,ISNULL([Location], '')
		FROM @Slides
		WHERE ISNULL(IdSlide, '') = ''

		INSERT INTO Log_AgentWebsiteChanges(IdAppUser,ChangeDate,IsChangesPublished)
	SELECT @IdAppUser,GETDATE(),0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
	TO [crm]