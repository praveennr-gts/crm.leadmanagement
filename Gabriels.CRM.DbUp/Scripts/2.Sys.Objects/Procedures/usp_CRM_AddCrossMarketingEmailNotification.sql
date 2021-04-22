SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddCrossMarketingEmailNotification') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddCrossMarketingEmailNotification
GO

CREATE PROCEDURE [dbo].[usp_CRM_AddCrossMarketingEmailNotification] @IdAppUserContext INT
	,@SendGlobally BIT = 0
	,@IdAppUsers IntTVP READONLY
	,@NotificationData VARCHAR(MAX)
AS
BEGIN
	DECLARE @IdWebsite INT
		,@Min INT = 1
		,@Max INT
		,@TempIdAppUserContext INT
		,@IdNotificationType INT

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE Description = 'CrossMarketing Notification'

	CREATE TABLE #AppUserContexts (
		IdNo INT IDENTITY(1, 1)
		,IdAppUserContext INT
		)

	SELECT @IdWebsite = c.IdWebsite
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	IF @SendGlobally = 1
		INSERT INTO #AppUserContexts (IdAppUserContext)
		SELECT a.IdAppUserContext
		FROM vw_AppUser_AppUserContexts a WITH (NOLOCK)
		INNER JOIN Cache_Agent B WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
			AND a.IdAgent = b.IdAgent
		WHERE b.IdWebsite = @IdWebsite
			AND a.Active = 'Y'
			AND a.DefaultContext = 1
	ELSE
		INSERT INTO #AppUserContexts (IdAppUserContext)
		SELECT b.IdAppUserContext
		FROM @IdAppUsers a
		INNER JOIN vw_AppUser_AppUserContexts b ON a.Value = b.IdAppUser
			AND b.DefaultContext = 1
	
	    UNION
		
		SELECT @IdAppUserContext

	SELECT @Max = Max(IdNo)
	FROM #AppUserContexts

	WHILE @Min <= @Max
	BEGIN
		SELECT @TempIdAppUserContext = IdAppUserContext
		FROM #AppUserContexts
		WHERE IdNo = @Min

		EXEC [usp_CRM_AddEmailNotification]  @IdNotificationType = @IdNotificationType
			,@IdAppUserContext = @TempIdAppUserContext
			,@NotificationData = @NotificationData
			,@Comments = ''

		SET @Min = @Min + 1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddCrossMarketingEmailNotification
	TO [crm]