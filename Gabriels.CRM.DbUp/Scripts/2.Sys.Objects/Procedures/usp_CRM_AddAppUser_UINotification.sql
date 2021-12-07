SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_AddAppUser_UINotification @IdAppUserContext INT
	,@IdUINotificationType IntTVP READONLY
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT

	SELECT @IdAppUser = IdAppUser
		,@IdWebsite = b.IdWebsite
	FROM AppUser_Contexts a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccountGroup
	WHERE IdAppUserContext = @IdAppUserContext

	INSERT INTO AppUser_UINotification (
		IdAppUser
		,IdUINotificationType
		,IdUINotificationStatus
		,DateAdded
		)
	SELECT @IdAppUser
		,Value
		,CASE 
			WHEN b.AllowRead = 1
				THEN 0
			ELSE 4
			END
		,GETDATE()
	FROM @IdUINotificationType a
	INNER JOIN Configuration_UINotification b ON a.Value = b.IdUINotificationType
		AND b.IdWebsite = @IdWebsite
	WHERE a.Value NOT IN (
			SELECT IdUINotificationType
			FROM AppUser_UINotification
			WHERE IdAppUser = @IdAppUser
				AND IdUINotificationStatus NOT IN (
					3
					,5
					)
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddAppUser_UINotification
	TO [crm]