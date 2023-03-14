SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SavePropertyWebsiteEdits]
	@IdPropertyWebsite INT, 
	@PropertyDetails NVARCHAR(MAX) = NULL,
	@HomeScreenVideo BIT = NULL,
	@PropertyDetailsOverride BIT  = NULL
AS
BEGIN
	
	IF EXISTS(SELECT TOP 1 1 FROM PropertyWebsiteEdits WHERE IdPropertyWebsite = @IdPropertyWebsite)
	BEGIN
		UPDATE PropertyWebsiteEdits
		SET [PropertyDetails] = ISNULL(@PropertyDetails,''),
			[HomeScreenVideo] = ISNULL(@HomeScreenVideo, ''),
			[PropertyDetails_Override] = ISNULL(@PropertyDetailsOverride, ''),
			[DateModified] = GETDATE()
		WHERE [IdPropertyWebsite] = @IdPropertyWebsite

		SELECT 'Success' AS Result
	END
	ELSE
	BEGIN
		INSERT INTO PropertyWebsiteEdits([IdPropertyWebsite], [PropertyDetails], [HomeScreenVideo], DateCreated, DateModified, [PropertyDetails_Override])
		SELECT @IdPropertyWebsite, @PropertyDetails, @HomeScreenVideo, GETDATE(), GETDATE(), @PropertyDetailsOverride

		SELECT 'Success' AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_SavePropertyWebsiteEdits]
	TO [crm]