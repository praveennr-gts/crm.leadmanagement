SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetCalendarEventsWidget') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetCalendarEventsWidget
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetCalendarEventsWidget] @IdWebsite INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_CalendarEventsWidget WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IdWebsite = 0
	END

	SELECT *
	FROM Configuration_CalendarEventsWidget WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetCalendarEventsWidget
	TO [crm]