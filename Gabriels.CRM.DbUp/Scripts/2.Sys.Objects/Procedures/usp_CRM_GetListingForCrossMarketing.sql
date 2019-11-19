SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingForCrossMarketing') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingForCrossMarketing
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingForCrossMarketing]
	@IdAppUserContext INT
	,@IdListing VARCHAR(30)
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@RecordType INT

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
		,@RecordType = b.RecordType

	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT 
		l.IsSharedGlobally
		,u.IdAppUser AS Users_IdAppUser
		,FirstName + ' ' + LastName AS Users_Name
	FROM CrossMarketing_Listings l
	LEFT JOIN CrossMarketing_Listings_Users u ON l.IdCrossMarketingListing = u.IdCrossMarketingListing
	LEFT JOIN AppUser b ON u.IdAppUser = b.IdAppUser
	WHERE l.IdListing = @IdListing 
		AND (l.IdAppUser = @IdAppUser OR @RecordType>2)
	
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingForCrossMarketing
	TO [crm]