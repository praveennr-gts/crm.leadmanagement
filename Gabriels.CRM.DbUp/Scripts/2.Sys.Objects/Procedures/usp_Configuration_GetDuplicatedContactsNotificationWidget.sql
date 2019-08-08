SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetDuplicatedContactsNotificationWidget') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetDuplicatedContactsNotificationWidget
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetDuplicatedContactsNotificationWidget] @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_DuplicatedContactsNotificationWidget
			WHERE IdWebsite = @IdWebsite
			)
		SELECT *
		FROM Configuration_DuplicatedContactsNotificationWidget
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT *
		FROM Configuration_DuplicatedContactsNotificationWidget
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetDuplicatedContactsNotificationWidget
	TO [crm]