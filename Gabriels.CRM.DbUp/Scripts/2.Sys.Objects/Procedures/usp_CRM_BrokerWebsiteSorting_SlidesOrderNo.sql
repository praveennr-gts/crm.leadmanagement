SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteSorting_SlidesOrderNo] 
	@IdWebsite INT
AS
BEGIN
	IF OBJECT_ID('tempdb..#Sorting') IS NOT NULL
		DROP TABLE #Sorting

	CREATE TABLE #Sorting (
		Id INT IDENTITY(1, 1)
		,IdSlide BIGINT
		,IdWebsite INT
		)

	INSERT INTO #Sorting (
		IdSlide
		,IdWebsite
		)
	SELECT IdSlide
		,@IdWebsite
	FROM BrokerWebsiteMediaCarousel_Slides
	WHERE IdWebsite = @IdWebsite
	ORDER BY OrderNo

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Sorting
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Slides
		SET OrderNo = b.Id
		FROM BrokerWebsiteMediaCarousel_Slides a
		INNER JOIN #Sorting b ON a.IdSlide = b.IdSlide
		WHERE a.IdWebsite = @IdWebsite
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteSorting_SlidesOrderNo
	TO [crm]