SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Notification_GetAcknowledgeLeadRoutingTemplate') IS NOT NULL
	DROP PROCEDURE usp_Notification_GetAcknowledgeLeadRoutingTemplate
GO

CREATE PROCEDURE [dbo].[usp_Notification_GetAcknowledgeLeadRoutingTemplate] @VerificationCode VARCHAR(4000)
AS
BEGIN

IF(@VerificationCode LIKE '%~%')
SET @VerificationCode = LEFT(@VerificationCode,CHARINDEX('~',@VerificationCode)-1)

	DECLARE @IdContact INT
		,@IdWebsite INT
		,@DefaultConfig BIT = 1

	SELECT @IdContact = L.IdContact
	FROM Process_LeadRouting P WITH (NOLOCK)
	INNER JOIN [Lead] L ON P.IdLead = L.IdLead
	WHERE VerificationCode = @VerificationCode

	IF @IdContact IS NULL
	BEGIN
		SELECT @IdContact = L.IdContact
		FROM Archive_LeadRouting P WITH (NOLOCK)
		INNER JOIN [Lead] L ON P.IdLead = L.IdLead
		WHERE VerificationCode = @VerificationCode
	END

	SELECT @IdWebsite = CP.IdWebsite
	FROM Contact C WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON C.IdAccountGroup = CP.IdAccountGroup
		AND C.IdAccount = CP.IdAccount
	WHERE C.IdContact = @IdContact

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.[Configuration_LeadRouting_Template] WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @DefaultConfig = 0

	SELECT Template
	FROM dbo.[Configuration_LeadRouting_Template] WITH (NOLOCK)
	WHERE IdWebsite = CASE 
			WHEN @DefaultConfig = 0
				THEN @IdWebsite
			ELSE 0
			END
END
GO

GRANT EXEC
	ON [dbo].usp_Notification_GetAcknowledgeLeadRoutingTemplate
	TO [crm]