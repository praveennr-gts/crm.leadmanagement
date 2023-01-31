SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SavePropertyWebsiteEdits]
	@IdPropertyWebsite INT, 
	@PropertyDetails NVARCHAR(MAX) = NULL,
	@HomeScreenVideo BIT = NULL
AS
BEGIN
	
	IF EXISTS(SELECT TOP 1 1 FROM PropertyWebsiteEdits WHERE IdPropertyWebsite = @IdPropertyWebsite)
	BEGIN
		UPDATE PropertyWebsiteEdits
		SET [PropertyDetails] = ISNULL(@PropertyDetails,''),
			[HomeScreenVideo] = ISNULL(HomeScreenVideo, '')
		WHERE [IdPropertyWebsite] = @IdPropertyWebsite

		SELECT 'Success' AS Result
	END
	ELSE
	BEGIN
		INSERT INTO PropertyWebsiteEdits([IdPropertyWebsite], [PropertyDetails], [HomeScreenVideo])
		SELECT @IdPropertyWebsite, @PropertyDetails, @HomeScreenVideo

		SELECT 'Success' AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SavePropertyWebsiteEdits]
	TO [crm]