SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_Update_DayLightSavingTimeforGGSIR]
AS
BEGIN
	DECLARE @Month INT

	SET @Month = MONTH(GETDATE())

	IF @Month = 11
	BEGIN
		UPDATE Configuration_Feature
		SET UTCOffSetMinutes = - 480
		WHERE IdAccountGroup = 10
			AND IdAccount = 83246
	END

	IF @Month = 3
	BEGIN
		UPDATE Configuration_Feature
		SET UTCOffSetMinutes = - 420
		WHERE IdAccountGroup = 10
			AND IdAccount = 83246
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_Update_DayLightSavingTimeforGGSIR]
	TO [crm]