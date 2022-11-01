SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AgentWebsiteNavigation_GetTestimonials') IS NOT NULL
	DROP PROCEDURE usp_CRM_AgentWebsiteNavigation_GetTestimonials
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsiteNavigation_GetTestimonials] @IdAppUser INT
	,@TestimonialId INT = NULL
AS
BEGIN
	SELECT *
	FROM AgentWebsite_Testimonials
	WHERE IdAppUser = @IdAppUser
		AND Id = ISNULL(@TestimonialId, Id)
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_AgentWebsiteNavigation_GetTestimonials]
	TO [crm]