SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_SaveTestimonials') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_SaveTestimonials
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_SaveTestimonials] @IdAppUser INT
	,@Testimonials TestimonialTVP READONLY
AS
BEGIN
	UPDATE A
	SET A.name = B.Name
		,A.DateCreated = B.DateCreated
		,A.Comment = B.Comment
	FROM AgentWebsite_Testimonials A
	INNER JOIN @Testimonials B ON A.Id = B.Id
	WHERE A.IdAppUser = @IdAppUser

	INSERT INTO AgentWebsite_Testimonials (
		IdAppUser
		,Name
		,DateCreated
		,Comment
		)
	SELECT @IdAppUser
		,Name
		,DateCreated
		,Comment
	FROM @Testimonials
	WHERE Id IS NULL
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_SaveTestimonials]
	TO [crm]