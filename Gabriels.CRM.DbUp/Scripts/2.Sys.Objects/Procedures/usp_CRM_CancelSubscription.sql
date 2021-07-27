SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC usp_CRM_CancelSubscription @SubscriptionId = 'subscriptionidtest', @PaymentStatus = 'cancelled',
--@SubscriptionEndDate = '2021-07-28 08:23:34.087'

CREATE
	OR

ALTER PROCEDURE usp_CRM_CancelSubscription @SubscriptionId VARCHAR(100)
,@PaymentStatus VARCHAR(100) = NULL
,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN

	DECLARE @IdRole INT
		,@IdAppUser INT
		,@RoleName VARCHAR(200)		
	
	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId
		
	SELECT @IdAppUser = IdAppUser
		FROM Payments_Logs a
		WHERE SubscriptionId = @SubscriptionId
		
	SELECT @RoleName = r.RoleName
		FROM Roles r
		INNER JOIN AppUser_Context_Roles acr ON r.IdRole = acr.IdRole
		INNER JOIN AppUser_Contexts ac ON acr.IdAppUserContext = ac.IdAppUserContext
		WHERE IdAppUser = @IdAppUser
			AND IsDefault = 1

		IF @RoleName = 'FullVelocitySubscriptionAgent'
		BEGIN
			SELECT @IdRole = IdRole
			FROM Roles
			WHERE IdWebsite = 618
				AND RoleName = 'FreeSubscriptionAgent'

			UPDATE AppUser_Contexts
			SET Name = 'FreeSubscriptionAgent'
			WHERE IdAppUser = @IdAppUser
				AND IsDefault = 1

			UPDATE a
			SET a.IdRole = @IdRole
			FROM AppUser_Context_Roles a
			INNER JOIN AppUser_Contexts b ON a.IdAppUserContext = b.IdAppUserContext
			WHERE b.IdAppUser = @IdAppUser
				AND b.IsDefault = 1
		END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelSubscription
	TO [crm]