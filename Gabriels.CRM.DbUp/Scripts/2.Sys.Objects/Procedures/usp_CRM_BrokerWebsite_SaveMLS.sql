SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_SaveMLS] @IdWebsite INT
	,@IdMLS INT
	,@IsActive BIT = 1
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsite_MLS WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdMLS = @IdMLS
			)
	BEGIN
		INSERT INTO BrokerWebsite_MLS (
			IdWebsite
			,IdMLS
			,IsActive
			,DateCreated
			,DateUpdated
			)
		SELECT @IdWebsite
			,@IdMLS
			,@IsActive
			,GETDATE()
			,GETDATE()
	END
	ELSE
	BEGIN
		UPDATE BrokerWebsite_MLS
		SET IsActive = @IsActive
			,DateUpdated = GETDATE()
		WHERE IdWebsite = @IdWebsite
			AND IdMLS = @IdMLS
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveMLS
	TO [crm]