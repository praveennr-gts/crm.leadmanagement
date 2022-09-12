SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_Sorting_SlidesOrderNo] 
	@IdAppUser INT
AS
BEGIN
	IF OBJECT_ID('tempdb..#Sorting') IS NOT NULL
		DROP TABLE #Sorting

	CREATE TABLE #Sorting (
		Id INT IDENTITY(1, 1)
		,IdSlide INT
		,IdAppuser INT
		)

	INSERT INTO #Sorting (
		IdSlide
		,IdAppuser
		)
	SELECT IdSlide
		,@IdAppUser
	FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
	ORDER BY OrderNo

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Sorting
			)
	BEGIN
		UPDATE AgentWebsiteMediaCarousel_Slides
		SET OrderNo = b.Id
		FROM AgentWebsiteMediaCarousel_Slides a
		INNER JOIN #Sorting b ON a.IdSlide = b.IdSlide
		WHERE a.IdAppuser = @IdAppUser
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_Sorting_SlidesOrderNo]
	TO [crm]