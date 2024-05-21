SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_CreatePropertyWebsiteRequest] @IdListing VARCHAR(50)
	,@IdAppUser INT
	,@DomainName VARCHAR(500)
	,@IdTemplate INT
	,@ListingAddress VARCHAR(500)
	,@RequestType INT = 1
	,@SubscriptionId VARCHAR(100) = ''
	,@PrimaryColor VARCHAR(200) = NULL
AS
BEGIN
	DECLARE @IdPropertyWebsite INT
		,@ExistingDomain VARCHAR(500) = NULL
		,@IdWebsite INT
		,@MonthExpiration INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@UserClientIdWebsite INT
		,@Cur_IdListing VARCHAR(50)
		,@IdRequest INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser

	SET @UserClientIdWebsite = (
			SELECT ClientIdWebSite
			FROM Cache_ParentAccounts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)

	IF @IdAccountGroup = 680
		OR @IdAppUser = 21
	BEGIN
		SET @DomainName = ''
	END

	IF (@IdListing LIKE '%-%')
	BEGIN
		SET @IdWebsite = (
				SELECT LEFT(@IdListing, CHARINDEX('-', @IdListing) - 1)
				)
	END
	ELSE
	BEGIN
		SET @IdWebsite = @UserClientIdWebsite
		SET @Cur_IdListing = @IdListing + '-' + 'pocket'
	END

	IF EXISTS (
			SELECT 1
			FROM Configuration_PropertyWebsite
			WHERE IdWebsite = @IdWebsite
			)
		SET @MonthExpiration = (
				SELECT MonthsToExpiration
				FROM Configuration_PropertyWebsite
				WHERE IdWebsite = @IdWebsite
				)
	ELSE
		SET @MonthExpiration = (
				SELECT MonthsToExpiration
				FROM Configuration_PropertyWebsite
				WHERE IdWebsite = 0
				)

	IF EXISTS (
			SELECT 1
			FROM PropertyWebsiteRequest WITH (NOLOCK)
			WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
				AND ProcessStatus NOT IN (
					1
					,- 2
					)
			)
	BEGIN
		INSERT INTO dbo.Queue_Email (
			FromAddress
			,ToAddress
			,[Subject]
			,Body
			,DateCreated
			)
		VALUES (
			'Xcelerate CRM <crm@gabriels.net>'
			,'praveen@gabriels.net,robertg@GABRIELS.NET,ragul@gabriels.net,vinoth@gabriels.net'
			,'Property Website Request in Pending Status'
			,'Hi Team,<br><br>Please check on the Pending Property Website request for the listing ' + @IdListing + ' .<br><br>Thank You,<br>CRM'
			,GETDATE()
			)
	END
	ELSE
	BEGIN
		BEGIN TRY
			BEGIN TRAN

			UPDATE Listing_PropertyWebsite
			SET IdListing = @IdListing + 'BK'
			WHERE IdListing = @IdListing
				AND ProcessStatus = 1
				AND @IdAccountGroup = 680
				AND DateExpired < GETDATE()

			IF NOT EXISTS (
					SELECT 1
					FROM dbo.Listing_PropertyWebsite WITH (NOLOCK)
					WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
					)
				--OR IdListing = @IdListing
			BEGIN
				INSERT INTO dbo.Listing_PropertyWebsite (
					IdListing
					,ProcessStatus
					,DateExpired
					,IncludeBilling
					,IdTemplate
					,InitialDedicatedDomain
					,DateAddedInitialDedicatedDomain
					,IdWebsite
					,PrimaryColor
					)
				VALUES (
					CASE 
						WHEN (@IdListing LIKE '%-%')
							OR @IdAccountGroup = 680
							THEN @IdListing
						ELSE @IdListing + '-' + 'pocket'
						END
					,-- IdListing - varchar(50)
					CASE 
						WHEN ISNULL(@SubscriptionId, '') <> ''
							THEN - 2
						ELSE 0
						END
					,DATEADD(MONTH, @MonthExpiration, getdate())
					,1
					,@IdTemplate
					,@DomainName
					,CASE 
						WHEN ISNULL(@DomainName, '') <> ''
							THEN GETDATE()
						ELSE NULL
						END
					,@UserClientIdWebsite
					,@PrimaryColor
					)

				SET @IdPropertyWebsite = SCOPE_IDENTITY()
			END
			ELSE
			BEGIN
				SELECT @ExistingDomain = DedicatedDomain
				FROM Listing_PropertyWebsite WITH (NOLOCK)
				WHERE (
						REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
						--OR IdListing = @IdListing
						)
					AND ProcessStatus = 1

				SELECT @IdPropertyWebsite = IdPropertyWebsite
				FROM Listing_PropertyWebsite WITH (NOLOCK)
				WHERE (REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', ''))
					AND ProcessStatus IN (
						0
						,1
						,- 2
						)

				IF (
						ISNULL(@ExistingDomain, '') = ''
						AND ISNULL(@DomainName, '') <> ''
						)
				BEGIN
					UPDATE dbo.Listing_PropertyWebsite
					SET InitialDedicatedDomain = @DomainName
						,DateAddedInitialDedicatedDomain = GETDATE()
					WHERE IdPropertyWebsite = @IdPropertyWebsite
				END
				ELSE IF (
						ISNULL(@ExistingDomain, '') <> ''
						AND ISNULL(@DomainName, '') <> ''
						AND ISNULL(@DomainName, '') <> ISNULL(@ExistingDomain, '')
						)
				BEGIN
					INSERT INTO Listing_PropertyWebsite_AdditionalDomain (
						IdWebsite
						,IdListing
						,DomainName
						,DateCreated
						,IncludeBilling
						)
					SELECT @IdWebsite
						,@IdListing
						,@DomainName
						,GETDATE()
						,1
				END
			END

			INSERT INTO PropertyWebsiteRequest (
				IdPropertyWebsite
				,IdListing
				,IdAppUser
				,ProcessStatus
				,CreateDomainName
				,ResetDomainName
				,RequestType
				,DomainName
				,IdTemplate
				,ListingAddress
				,SubscriptionId
				,IdWebsite
				,PrimaryColor
				)
			SELECT @IdPropertyWebsite
				,CASE 
					WHEN (@IdListing LIKE '%-%')
						OR @IdAccountGroup = 680
						THEN @IdListing
					ELSE @IdListing + '-' + 'pocket'
					END
				,@IdAppUser
				,CASE 
					WHEN ISNULL(@SubscriptionId, '') <> ''
						THEN - 2
					ELSE 0
					END
				,CASE 
					WHEN ISNULL(@DomainName, '') <> ''
						THEN 1
					ELSE 0
					END
				,CASE 
					WHEN ISNULL(@DomainName, '') = ''
						AND ISNULL(@ExistingDomain, '') <> ''
						THEN 1
					ELSE 0
					END
				,@RequestType
				,CASE 
					WHEN ISNULL(@DomainName, '') = ''
						THEN @ExistingDomain
					ELSE @DomainName
					END
				,@IdTemplate
				,@ListingAddress
				,ISNULL(@SubscriptionId, '')
				,@UserClientIdWebsite
				,@PrimaryColor

			COMMIT TRAN
		END TRY

		BEGIN CATCH
			ROLLBACK TRAN
		END CATCH
	END

	IF (@IdListing LIKE '%-%')
		OR @IdAccountGroup = 680
	BEGIN
		EXEC [usp_Listing_GetPropertyWebsite] @IdListing
	END
	ELSE
	BEGIN
		EXEC [usp_Listing_GetPropertyWebsite] @Cur_IdListing
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePropertyWebsiteRequest
	TO [crm]