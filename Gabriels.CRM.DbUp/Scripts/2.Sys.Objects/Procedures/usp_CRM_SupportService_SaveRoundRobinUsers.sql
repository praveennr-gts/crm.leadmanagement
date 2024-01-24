SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_SaveRoundRobinUsers] @SupportServiceRoundRobinUsers SupportServiceRoundRobinTVP readonly
AS
BEGIN
	DECLARE @RoundRobinUsers VARCHAR(MAX)

	TRUNCATE TABLE SupportService_RoundRobinUsers

	INSERT INTO SupportService_RoundRobinUsers (
		IdAppuser
		,UserName
		,IsAvailable
		,AwayFrom
		,AwayTo
		)
	SELECT IdAppuser
		,UserName
		,IsAvailable
		,AwayFrom
		,AwayTo
	FROM @SupportServiceRoundRobinUsers 

	SELECT @RoundRobinUsers = COALESCE(@RoundRobinUsers + ',', '') + CAST(IdAppuser AS VARCHAR)
	FROM SupportService_RoundRobinUsers
	WHERE IsAvailable = 1
	ORDER BY OrderNo ASC

	UPDATE Configuration_SupportService_TicketRouting
	SET RoutingUserList = @RoundRobinUsers
		,DateModified = GETDATE()
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_SaveRoundRobinUsers
	TO [crm]