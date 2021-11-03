SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_AutoUpdateRoleForCanceledSubscription
AS
BEGIN
	DECLARE @UserIdAppUserContext AS TABLE (IdAppUserContext INT)
	DECLARE @IdRole INT

	INSERT INTO @UserIdAppUserContext (IdAppUserContext)
	SELECT ac.IdAppUserContext
	FROM Payments_Logs p
	INNER JOIN AppUser_Contexts ac ON p.IdAppUser = ac.IdAppUser
		AND ac.IsDefault = 1
	INNER JOIN AppUser_Context_Roles acr ON ac.IdAppUserContext = acr.IdAppUserContext
	INNER JOIN Roles r ON acr.IdRole = r.IdRole
	WHERE p.PaymentStatus = 'canceled'
		AND p.SubscriptionEndDate < GETDATE()
		AND r.IdWebsite = 680
		AND r.RoleName = 'FullVelocitySubscriptionAgent'

	SELECT @IdRole = IdRole
	FROM Roles
	WHERE IdWebsite = 680
		AND RoleName = 'FreeSubscriptionAgent'

	UPDATE ac
	SET ac.Name = 'FreeSubscriptionAgent'
	FROM AppUser_Contexts ac
	INNER JOIN @UserIdAppUserContext u ON ac.IdAppUserContext = u.IdAppUserContext

	UPDATE acr
	SET acr.IdRole = @IdRole
	FROM AppUser_Context_Roles acr
	INNER JOIN @UserIdAppUserContext u ON acr.IdAppUserContext = u.IdAppUserContext
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AutoUpdateRoleForCanceledSubscription
	TO [crm]