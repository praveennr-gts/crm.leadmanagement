SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_Update_PropertyWebsite_CanceledSubscriptions] @SubscriptionId NVARCHAR(300)
	,@ProcessStatus INT
AS
BEGIN
	DECLARE @EndDate DATETIME = GETDATE()
		,@IdNotificationType INT = 82
		,@IdAppUserContext INT
		,@IdAppuser INT
		,@IdRequest INT
		,@CombinedInfo NVARCHAR(300)
		,@IdAccountgroup INT
		,@IdAccount INT
		,@IdWebsite INT
		,@PropertyWebsitePreLink NVARCHAR(MAX)
		,@PropertyWebsitePostLink NVARCHAR(MAX)
		,@LoginToken NVARCHAR(500)
		,@CreateWebsiteLink NVARCHAR(MAX)

	BEGIN TRY
		BEGIN TRANSACTION --Begin Transaction Here

		UPDATE PropertyWebsite_CancelSubscription
		SET ProcessStatus = @ProcessStatus
		WHERE SubscriptionId = @SubscriptionId

		SET @IdAppuser = (
				SELECT TOP 1 IdAppuser
				FROM Payments_Logs WITH (NOLOCK)
				WHERE SubscriptionId = @SubscriptionId
				)
		SET @IdAppUserContext = (
				SELECT IdAppUserContext
				FROM vw_AppUser_AppUserContexts
				WHERE IdAppuser = @IdAppuser
					AND DefaultContext = 1
				)

		SELECT @IdAccountgroup = IdAccountgroup
			,@IdAccount = IdAccount
		FROM vw_AppUser_AppUserContexts
		WHERE IdAppUserContext = @IdAppUserContext

		SELECT @IdWebsite = IdWebsite
		FROM Cache_ParentAccounts
		WHERE IdAccountgroup = @IdAccountgroup
			AND IdAccount = @IdAccount

		SET @PropertyWebsitePreLink = (
				SELECT PropertyWebsiteLink_Pre
				FROM Configuration_AgentNewListings
				WHERE IdWebsite = @IdWebsite
				)
		SET @PropertyWebsitePostLink = (
				SELECT PropertyWebsiteLink_Post
				FROM Configuration_AgentNewListings
				WHERE IdWebsite = @IdWebsite
				)
		SET @LoginToken = (
				SELECT Token
				FROM AppUser_TemporaryLoginTokenDetails
				WHERE IdAppuser = @IdAppuser
				)
		SET @CreateWebsiteLink = @PropertyWebsitePreLink + @LoginToken + @PropertyWebsitePostLink
		SET @IdRequest = (
				SELECT IdRequest
				FROM PropertyWebsite_CancelSubscription
				WHERE SubscriptionId = @SubscriptionId
				)
		SET @CombinedInfo = '{"IdRequest":' + CAST(@IdRequest AS VARCHAR) + ',' + '{"PropertyWebsiteCreateLink":' + @CreateWebsiteLink + '}'

		IF (@ProcessStatus = 1)
		BEGIN
			EXEC [usp_CRM_CancelSubscription] @SubscriptionId = @SubscriptionId
				,@PaymentStatus = 'canceled'
				,@SubscriptionEndDate = @EndDate

			UPDATE PropertyWebsite_CancelSubscription
			SET IsCanceled = 1
			WHERE SubscriptionId = @SubscriptionId
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM PropertyWebsite_CancelSubscription
				WHERE SubscriptionId = @SubscriptionId
					AND IsCanceled = 1
				)
		BEGIN
			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Property Website Subscription Canceled'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = @CombinedInfo
		END

		COMMIT TRANSACTION --Commit Successful Transaction Here
	END TRY

	BEGIN CATCH

		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Update_PropertyWebsite_CanceledSubscriptions
	TO [crm]