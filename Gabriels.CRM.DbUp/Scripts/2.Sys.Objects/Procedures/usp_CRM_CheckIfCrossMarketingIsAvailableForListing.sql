SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_CheckIfCrossMarketingIsAvailableForListing') IS NOT NULL
	DROP PROCEDURE usp_CRM_CheckIfCrossMarketingIsAvailableForListing
GO

CREATE PROCEDURE usp_CRM_CheckIfCrossMarketingIsAvailableForListing @IdAppUserContext INT
	,@IdListing VARCHAR(30)
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = b.IdAppUser
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT 1
			FROM CrossMarketing_Listings a WITH (NOLOCK)
			LEFT JOIN CrossMarketing_Listings_Users b WITH (NOLOCK) ON a.IdCrossMarketingListing = b.IdCrossMarketingListing
			WHERE Idlisting = @IdListing
				AND (ISNULL(a.LastEBlastDate,'')='' OR CONVERT(DATE, a.LastEBlastDate) < Convert(DATE, DATEADD(dd, - (DATEPART(dw, getdate()) - 1), getdate())))
				AND (
					a.IsSharedGlobally = 1
					OR b.IdAppUser = @IdAppUser
					)
			)
		SELECT 1 AS Result
	ELSE
		SELECT 0 AS Result
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CheckIfCrossMarketingIsAvailableForListing
	TO [crm]
