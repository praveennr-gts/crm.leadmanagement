SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_CreatePropertyWebsiteRequest] @IdListing VARCHAR(50)
	,@IdAppUser INT
	,@DomainName VARCHAR(500)
	,@IdTemplate INT
	,@ListingAddress VARCHAR(500)
	,@RequestType INT = 1
	,@StripeSessionId VARCHAR(100) = ''
AS
BEGIN
	DECLARE @IdPropertyWebsite INT
		,@ExistingDomain VARCHAR(500) = NULL
		,@IdWebsite INT
		,@MonthExpiration INT
		,@IdAccountGroup INT
		
	SELECT @IdAccountGroup = IdAccountGroup
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser

	IF @IdAccountGroup = 680
	BEGIN
		SET @DomainName = ''
	END

	SET @IdWebsite = (
			SELECT LEFT(@IdListing, CHARINDEX('-', @IdListing) - 1)
			)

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
					)
				VALUES (
					@IdListing
					,-- IdListing - varchar(50)
					CASE 
						WHEN ISNULL(@StripeSessionId, '') <> ''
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
				,StripeSessionId
				)
			SELECT @IdPropertyWebsite
				,@IdListing
				,@IdAppUser
				,CASE 
					WHEN ISNULL(@StripeSessionId, '') <> ''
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
				,ISNULL(@StripeSessionId, '')

			COMMIT TRAN
		END TRY

		BEGIN CATCH
			ROLLBACK TRAN
		END CATCH
	END

	EXEC [usp_Listing_GetPropertyWebsite] @IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePropertyWebsiteRequest
	TO [crm]