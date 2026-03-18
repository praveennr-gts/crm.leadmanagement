SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdatePaymentLog] @InvoiceId VARCHAR(100) = NULL
	,@InvoiceStatus VARCHAR(100) = NULL
	,@SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@AdditionalInfo VARCHAR(500) = NULL
	,@SubscriptionEndDate DATETIME = NULL
	,@IdListing VARCHAR(300) = NULL
	,@IdAgent VARCHAR(300) = NULL
AS
BEGIN
	DECLARE @IdRole INT
		,@IdAppUser INT
		,@RoleName VARCHAR(200)
		,@IdNotificationType INT
		,@IdPaymentType INT
		,@IdAppUserContext INT
		,@HasFullVelocitySubscription BIT = 0
		,@HasBW_MasterAccount BIT = 0
	DECLARE @Filtered AS TABLE (
		IdPayment INT
		,IdPaymentType INT
		,RN INT
		)

	INSERT INTO @Filtered (
		IdPayment
		,IdPaymentType
		,RN
		)
	SELECT IdPayment
		,IdPaymentType
		,ROW_NUMBER() OVER (
			PARTITION BY IdPaymentType ORDER BY IdPayment DESC
			) RN
	FROM Payments_Logs
	WHERE SubscriptionId = @SubscriptionId
		AND (
			IdListing = @IdListing
			OR (
				ISNULL(IdListing, '') = ''
				AND @IdListing IS NULL
				)
			)
		AND (
			IdAgent = @IdAgent
			OR (
				ISNULL(IdAgent, '') = ''
				AND @IdAgent IS NULL
				)
			)

	UPDATE p
	SET p.InvoiceId = ISNULL(@InvoiceId, p.InvoiceId)
		,p.InvoiceStatus = ISNULL(@InvoiceStatus, p.InvoiceStatus)
		,p.SubscriptionId = ISNULL(@SubscriptionId, p.SubscriptionId)
		,p.PaymentStatus = ISNULL(@PaymentStatus, p.PaymentStatus)
		,p.AdditionalInfo = ISNULL(@AdditionalInfo, p.AdditionalInfo)
		,p.DateUpdated = GETDATE()
		,p.SubscriptionEndDate = ISNULL(@SubscriptionEndDate, p.SubscriptionEndDate)
	FROM Payments_Logs p
	INNER JOIN @Filtered F ON P.IdPayment = F.IdPayment
	INNER JOIN Configuration_PaymentTypes c ON c.IdPaymentType = p.IdPaymentType
	WHERE p.SubscriptionId = @SubscriptionId
		AND (
			p.IdListing = @IdListing
			OR (
				ISNULL(p.IdListing, '') = ''
				AND @IdListing IS NULL
				)
			)
		AND (
			p.IdAgent = @IdAgent
			OR (
				ISNULL(p.IdAgent, '') = ''
				AND @IdAgent IS NULL
				)
			)
		AND F.RN = 1

	IF @PaymentStatus = 'paid'
	BEGIN
		SELECT @IdAppUser = A.IdAppUser
			,@IdRole = E.IdRole
			,@IdPaymentType = B.IdPaymentType
		FROM Payments_Logs A WITH (NOLOCK)
		INNER JOIN Configuration_PaymentTypes B WITH (NOLOCK) ON A.IdPaymentType = B.IdPaymentType
		LEFT JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON A.IdAppUser = C.IdAppUser
			AND C.DefaultContext = 1
		LEFT JOIN Cache_ParentAccounts D WITH (NOLOCK) ON C.IdAccountGroup = D.IdAccountGroup
			AND C.IdAccount = D.IdAccount
		LEFT JOIN Configuration_Website_PaymentTypes E WITH (NOLOCK) ON E.IdWebsite = D.IdWebsite
			AND E.IdPaymentType = A.IdPaymentType
		WHERE SubscriptionId = @SubscriptionId
			AND (
				A.IdListing = @IdListing
				OR (
					ISNULL(A.IdListing, '') = ''
					AND @IdListing IS NULL
					)
				)
			AND (
				A.IdAgent = @IdAgent
				OR (
					ISNULL(A.IdAgent, '') = ''
					AND @IdAgent IS NULL
					)
				)

		UPDATE PropertyWebsiteRequest
		SET ProcessStatus = 0
		WHERE SubscriptionId = @SubscriptionId
			AND ProcessStatus = - 2
			AND IdListing = @IdListing

		UPDATE Listing_PropertyWebsite
		SET ProcessStatus = 0
			,DateExpired = @SubscriptionEndDate
		WHERE IdListing = @IdListing
			AND ProcessStatus = - 2

		UPDATE Payments_Logs
		SET SubscriptionEndDate = DATEADD(YY, 1, Datecreated)
		WHERE SubscriptionId = @SubscriptionId
			AND ISNULL(SubscriptionEndDate, '') = ''
			AND IdPaymentType IN (
				7
				,8
				,10
				,11
				,17
				)
			AND (
				IdListing = @IdListing
				OR (
					ISNULL(IdListing, '') = ''
					AND @IdListing IS NULL
					)
				)
			AND (
				IdAgent = @IdAgent
				OR (
					ISNULL(IdAgent, '') = ''
					AND @IdAgent IS NULL
					)
				)

		IF @IdPaymentType IN (
				12
				,13
				,14
				)
		BEGIN
			UPDATE BrokerWebsite_TrialPeriod
			SET IsPaymentCompleted = 1
			WHERE IdAppuser = @IdAppUser
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs
				WHERE IdAppUser = @IdAppUser
					AND IdPaymentType IN (
						12
						,13
						,14
						)
					AND PaymentStatus = 'paid'
					AND SubscriptionEndDate > GETDATE()
				)
		BEGIN
			SET @HasBW_MasterAccount = 1

			SELECT @IdRole = IdRole
			FROM Configuration_Website_PaymentTypes
			WHERE IdWebsite = 0
				AND IdPaymentType = 12
		END

		IF ISNULL(@IdRole, 0) <> 0
			AND @HasBW_MasterAccount = 1
		BEGIN
			SELECT @RoleName = RoleName
			FROM Roles
			WHERE IdRole = @IdRole

			UPDATE AppUser_Contexts
			SET Name = @RoleName
			WHERE IdAppUser = @IdAppUser
				AND IsDefault = 1

			UPDATE a
			SET a.IdRole = @IdRole
			FROM AppUser_Context_Roles a
			INNER JOIN AppUser_Contexts b ON a.IdAppUserContext = b.IdAppUserContext
			WHERE b.IdAppUser = @IdAppUser
				AND b.IsDefault = 1
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM Payments_Logs
				WHERE IdAppUser = @IdAppUser
					AND IdPaymentType = 4
					AND PaymentStatus = 'paid'
					AND SubscriptionEndDate > GETDATE()
				)
			AND EXISTS (
				SELECT TOP 1 1
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles c ON b.IdRole = c.IdRole
				WHERE a.IdAppUser = @IdAppUser
					AND c.RoleName = 'FullVelocitySubscriptionAgent'
				)
		BEGIN
			SET @HasFullVelocitySubscription = 1
		END

		IF ISNULL(@IdRole, 0) <> 0
			AND @HasFullVelocitySubscription <> 1
		BEGIN
			SELECT @RoleName = RoleName
			FROM Roles
			WHERE IdRole = @IdRole

			UPDATE AppUser_Contexts
			SET Name = @RoleName
			WHERE IdAppUser = @IdAppUser
				AND IsDefault = 1

			UPDATE a
			SET a.IdRole = @IdRole
			FROM AppUser_Context_Roles a
			INNER JOIN AppUser_Contexts b ON a.IdAppUserContext = b.IdAppUserContext
			WHERE b.IdAppUser = @IdAppUser
				AND b.IsDefault = 1
		END

		SELECT @IdAppUserContext = IdAppUserContext
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppUser
			AND IsDefault = 1

		IF @IdPaymentType IN (
				2
				,9
				)
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Agent Website Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Agent Website Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = NULL
		END

		IF @IdPaymentType IN (
				5
				,6
				)
			AND ISNULL(@IdListing, '') = ''
		BEGIN
			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Post Purchase Welcome Email - Velocity CRM Notification'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = 'Post Purchase Welcome Email - Velocity CRM Notification'
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'The Free Account'
		END

		IF @IdPaymentType = 4
		BEGIN
			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_UINotification
					WHERE IdWebsite = 680
					)
			BEGIN
				DECLARE @IdUINotificationType IntTVP

				INSERT INTO @IdUINotificationType
				SELECT IdUINotificationType
				FROM Configuration_UINotification
				WHERE IdWebsite = 680
					AND IsDefaultNotification = 1

				EXEC usp_CRM_AddAppUser_UINotification @IdAppUserContext = @IdAppUserContext
					,@IdUINotificationType = @IdUINotificationType
			END

			SELECT @IdNotificationType = IdNotificationType
			FROM NotificationType
			WHERE [Description] = 'Velocity CRM Welcome'

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
				,@Comments = @SubscriptionId
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = 'Velocity CRM WelCome'
		END

		IF @IdPaymentType IN (
				5
				,6
				)
			AND ISNULL(@IdListing, '') <> ''
		BEGIN
			DECLARE @PropertyWebsiteCount INT = 0

			SELECT @PropertyWebsiteCount = COUNT(*)
			FROM Payments_Logs
			WHERE IdAppUser = @IdAppUser
				AND ISNULL(IdListing, '') <> ''

			IF @PropertyWebsiteCount = 1
			BEGIN
				SELECT @IdNotificationType = IdNotificationType
				FROM NotificationType
				WHERE [Description] = 'Post Purchase Welcome Email - Property Website Notification'

				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
					,@Comments = 'Post Purchase Welcome Email - Property Website Notification'
					,@IdAppUserContext = @IdAppUserContext
					,@NotificationData = @IdListing
			END
		END

		IF @IdPaymentType IN (
				6
				,8
				,10
				)
			AND ISNULL(@IdListing, '') <> ''
		BEGIN
			DECLARE @CustomDomainCost DECIMAL(10, 2) = 0.00
				,@SSLCost DECIMAL(10, 2) = 0.00
				,@TotalCost DECIMAL(10, 2) = 0.00
				,@DomainName NVARCHAR(300)
				,@Prop_SSL BIT = 0
				,@Token NVARCHAR(300)
				,@Prop_Datecreated DATETIME
				,@NotifiData VARCHAR(MAX)
				,@PlanUpgrade BIT = 0
				,@PlanCost DECIMAL(10, 2) = 0.00
				,@Plan_DomainName NVARCHAR(300)
				,@Plan_Prop_SSL BIT = 0

			IF EXISTS (
					SELECT TOP 1 1
					FROM Payments_Logs WITH (NOLOCK)
					WHERE IdListing = @IdListing
						AND IdPaymentType = 10
						AND PaymentStatus = 'paid'
						AND SubscriptionId = @SubscriptionId
					)
			BEGIN
				SET @DomainName = (
						SELECT DedicatedDomain
						FROM Listing_PropertyWebsite WITH (NOLOCK)
						WHERE IdListing = @IdListing
						)
				SET @Prop_Datecreated = (
						SELECT DateCreated
						FROM Payments_Logs WITH (NOLOCK)
						WHERE IdListing = @IdListing
							AND IdPaymentType = 10
							AND PaymentStatus = 'paid'
							AND SubscriptionId = @SubscriptionId
						)

				SELECT @CustomDomainCost = Cost
				FROM Configuration_PaymentTypes
				WHERE PaymentType = 'PropertyWebsiteCustomDomain'
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM Payments_Logs WITH (NOLOCK)
					WHERE IdListing = @IdListing
						AND IdPaymentType = 8
						AND PaymentStatus = 'paid'
						AND SubscriptionId = @SubscriptionId
					)
			BEGIN
				SET @Prop_SSL = 1

				SELECT @SSLCost = Cost
				FROM Configuration_PaymentTypes
				WHERE PaymentType = 'PropertyWebsiteSSLCertificate'
			END

			IF EXISTS (
					SELECT TOP 1 1
					FROM Payments_Logs WITH (NOLOCK)
					WHERE IdListing = @IdListing
						AND IdPaymentType = 6
						AND PaymentStatus = 'paid'
						AND SubscriptionId = @SubscriptionId
					)
			BEGIN
				IF EXISTS (
						SELECT TOP 1 1
						FROM Payments_Logs WITH (NOLOCK)
						WHERE IdListing = @IdListing
							AND IdPaymentType = 5
							AND PaymentStatus = 'paid'
						)
				BEGIN
					SET @PlanUpgrade = 1

					SELECT @PlanCost = Cost
					FROM Configuration_PaymentTypes
					WHERE PaymentType = 'AnnualPropertyWebsite'

					IF ISNULL(@DomainName, '') = ''
					BEGIN
						SET @Plan_DomainName = (
								SELECT DedicatedDomain
								FROM Listing_PropertyWebsite WITH (NOLOCK)
								WHERE IdListing = @IdListing
								)
					END

					IF @Prop_SSL = 0
					BEGIN
						IF EXISTS (
								SELECT TOP 1 1
								FROM Payments_Logs WITH (NOLOCK)
								WHERE IdListing = @IdListing
									AND IdPaymentType = 8
									AND PaymentStatus = 'paid'
									AND SubscriptionId = @SubscriptionId
								)
						BEGIN
							SET @Plan_Prop_SSL = 1
						END
					END
				END
			END

			SET @TotalCost = @CustomDomainCost + @SSLCost + @PlanCost
			SET @Token = (
					SELECT TOKEN
					FROM AppUser_TemporaryLoginTokenDetails
					WHERE IdAppuser = @IdAppUser
					)

			SELECT ISNULL(@DomainName, '') AS AgentWebsiteDomainName
				,CASE 
					WHEN @Prop_SSL = 1
						THEN 'Yes'
					ELSE 'No'
					END AS AgentWebsiteSSLCertificate
				,@TotalCost AS AgentWebsiteTotalAmount
				,@Prop_Datecreated AS AgentWebsitePurchaseDate
				,'http://velocity.sothebysrealty.com/login_with_email/' + @Token + '/DashboardPage' AS AgentWebsiteGoToAccount
			INTO #CombinedData

			SET @NotifiData = (
					SELECT AgentWebsiteDomainName
						,AgentWebsiteSSLCertificate
						,AgentWebsiteTotalAmount
						,AgentWebsitePurchaseDate
						,AgentWebsiteGoToAccount
					FROM #CombinedData
					FOR JSON AUTO
					)
			SET @NotifiData = REPLACE(REPLACE(@NotifiData, '[', ''), ']', '')

			IF (
					@Prop_SSL = 1
					OR ISNULL(@DomainName, '') <> ''
					OR @PlanUpgrade = 1
					)
			BEGIN
				EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 70
					,@Comments = 'Your Purchase Was Successful'
					,@IdAppUserContext = @IdAppUserContext
					,@NotificationData = @NotifiData
			END
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdatePaymentLog
	TO [crm]

