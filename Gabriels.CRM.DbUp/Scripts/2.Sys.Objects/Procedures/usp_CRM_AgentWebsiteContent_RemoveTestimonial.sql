SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteContent_RemoveTestimonial') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteContent_RemoveTestimonial
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteContent_RemoveTestimonial] @IdAppUser INT
	,@TestimonialId INT
AS
BEGIN
	DELETE
	FROM AgentWebsite_Testimonials
	WHERE IdAppUser = @IdAppUser
		AND Id = @TestimonialId
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteContent_RemoveTestimonial]
	TO [crm]