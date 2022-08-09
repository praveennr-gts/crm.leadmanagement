SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_Sorting_SlidesOrderNo] @IdAppUser INT
		,@Type NVARCHAR(300)
AS
BEGIN
	IF OBJECT_ID('tempdb..#Sorting') IS NOT NULL
		DROP TABLE #Sorting

	CREATE TABLE #Sorting (
		Id INT IDENTITY(1, 1)
		,IdSlide INT
		,IdAppuser INT
		,[Type] NVARCHAR(300)
		)

	INSERT INTO #Sorting (
		IdSlide
		,IdAppuser
		,[Type]
		)
	SELECT IdSlide
		,@IdAppUser
		,@Type
	FROM AgentWebsiteMediaCarousel_Slides
	WHERE IdAppuser = @IdAppUser
		AND [Type] = @Type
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
			AND a.[Type] = @Type
	END
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_Sorting_SlidesOrderNo]
	TO [crm]