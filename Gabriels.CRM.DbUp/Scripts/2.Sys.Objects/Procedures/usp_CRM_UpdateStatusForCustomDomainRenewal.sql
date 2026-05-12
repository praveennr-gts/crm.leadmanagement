SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateStatusForCustomDomainRenewal] @DomainName NVARCHAR(300)
	,@ProcessStatus BIT = 0
AS
BEGIN
	IF (@ProcessStatus = 1)
	BEGIN
		UPDATE [CustomDomain_Renewal]
		SET [ProcessStatus] = @ProcessStatus
		WHERE [DomainName] = @DomainName

		UPDATE [CustomDomain_Renewal_Request]
		SET [ProcessStatus] = @ProcessStatus
		WHERE [DomainName] = @DomainName

		IF EXISTS (
				SELECT TOP 1 1
				FROM [CustomDomain_Renewal_Request]
				WHERE [DomainName] = @DomainName
				)
		BEGIN
			DECLARE @IdAppUserContext INT
				,@IdPropertyWebsite INT

			SELECT @IdPropertyWebsite = IdPropertyWebsite
			FROM [CustomDomain_Renewal_Request]
			WHERE [DomainName] = @DomainName

			UPDATE Listing_PropertyWebsite
			SET DateExpired = DATEADD(MONTH, 12, DateExpired)
				,RenewedDate = GETDATE()
			WHERE IdPropertyWebsite = @IdPropertyWebsite

			SELECT DISTINCT A.DateCreated AS RequestDate
				,'reactivate property domain' AS RequestType
				,1 AS RenewDomainRequest
				,'http://' + A.DomainName AS PropertyWebsiteUrl
				,B.FirstName + ' ' + B.LastName AS Name
				,C.ListingAddress AS ListingAddress
				,B.IdAppUserContext
			INTO #notifydata
			FROM CustomDomain_Renewal_Request A
			LEFT JOIN vw_AppUser_AppUserContexts B ON A.IdAppuser = B.IdAppUser
				AND DefaultContext = 1
			LEFT JOIN PropertyWebsiteRequest C ON c.IdPropertyWebsite = a.IdPropertyWebsite

			DECLARE @notifydata VARCHAR(MAX)

			SET @notifydata = (
					SELECT RequestDate
						,RequestType
						,RenewDomainRequest
						,PropertyWebsiteUrl
						,Name
						,ListingAddress
					FROM #notifydata
					FOR JSON AUTO
					)
			SET @notifydata = REPLACE(REPLACE(REPLACE(@notifydata, '\', ''), '[', ''), ']', '')

			SELECT @IdAppUserContext = IdAppUserContext
			FROM #notifydata

			EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = 8
				,@Comments = ''
				,@IdAppUserContext = @IdAppUserContext
				,@NotificationData = @notifydata
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateStatusForCustomDomainRenewal
	TO [crm]