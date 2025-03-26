SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_UpdateApprovedMLS] @IdWebsite INT
	,@IdMLS NVARCHAR(100)
	,@IsApproved BIT
AS
BEGIN
		UPDATE BrokerWebsite_MLS
		SET IsApproved = @IsApproved
			,DateUpdated = GETDATE()
		WHERE IdWebsite = @IdWebsite
			AND IdMLS = @IdMLS
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_UpdateApprovedMLS
	TO [crm]