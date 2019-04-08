SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetFollowUpLead') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetFollowUpLead
GO

CREATE PROCEDURE usp_Configuration_GetFollowUpLead @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_FollowUpLead
			WHERE IdWebsite = @IdWebsite
			)
		SELECT *
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT *
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetFollowUpLead
	TO [crm]