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
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateStatusForCustomDomainRenewal
	TO [crm]