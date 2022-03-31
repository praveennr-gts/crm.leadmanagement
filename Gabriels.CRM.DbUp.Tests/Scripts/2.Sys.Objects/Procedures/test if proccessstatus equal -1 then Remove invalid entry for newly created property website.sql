USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROC [testListingDetailsPage].[test if proccessstatus equal -1 then Remove invalid entry for newly created property website]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite_Log'
			,@Identity = 1
			,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite'
		,@Identity = 0
		,@Defaults = 1;

	DECLARE @IdPropertyWebsite INT = 1
		,@IdListing VARCHAR(50) = '170-l-82236-f77323945'
		,@ProcessStatus INT = 0
		,@WebsiteUrl VARCHAR(200) = ''
		,@DedicatedDomain VARCHAR(100) = ''
		,@Username VARCHAR(50) = ''
		,@Password VARCHAR(50) = ''
		,@ResponseLog VARCHAR(MAX) = 'the listing website already existed'
		,@DateCreated DATETIME = GETDATE()
		,@DateExpire DATETIME = DATEADD(mm, 6, GETDATE())
		,@IdTemplate INT = 1030
		,@IncludeBilling INT = 1
		,@InitialDedicatedDomain VARCHAR(100) = NULL
		,@RenewedDate DATETIME = NULL
		,@RedirectURL VARCHAR(500) = NULL
		,@DateAddedInitialDedicatedDomain DATETIME = GETDATE()

	CREATE TABLE Expected (
		IdPropertyWebsite INT
		,IdListing VARCHAR(50)
		,ProcessStatus INT
		,WebsiteUrl VARCHAR(200)
		,Username VARCHAR(50)
		,Password VARCHAR(50)
		,ResponseLog VARCHAR(MAX)
		,DedicatedDomain VARCHAR(200)
		)

	INSERT INTO Listing_PropertyWebsite (
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,DateCreated
		,DateExpired
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
		)
	SELECT @IdPropertyWebsite
		,@IdListing
		,@ProcessStatus
		,@WebsiteUrl
		,@DedicatedDomain
		,@Username
		,@Password
		,@ResponseLog
		,@DateCreated
		,@DateExpire
		,@IdTemplate
		,@IncludeBilling
		,@InitialDedicatedDomain
		,@RenewedDate
		,@RedirectURL
		,@DateAddedInitialDedicatedDomain

	INSERT INTO Expected (
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,Username
		,Password
		,ResponseLog
		,DedicatedDomain
		)
	SELECT @IdPropertyWebsite
		,@IdListing
		,- 1
		,@WebsiteUrl
		,@Username
		,@Password
		,@ResponseLog
		,@DedicatedDomain

	EXECUTE [dbo].[usp_Listing_UpdatePropertyWebsite] @IdPropertyWebsite = @IdPropertyWebsite
		,@ProcessStatus = - 1
		,@WebsiteUrl = @WebsiteUrl
		,@Username = @Username
		,@Password = @Password
		,@ResponseLog = @ResponseLog
		,@DedicatedDomain = @DedicatedDomain

	SELECT IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,Username
		,Password
		,ResponseLog
		,DedicatedDomain
	INTO actual
	FROM Listing_PropertyWebsite_Log
	WHERE IdPropertyWebsite = 1

	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END