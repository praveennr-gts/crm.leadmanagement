USE [CRM_Dev_UnitTests]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [TestCreatePropertyWebsite].[test CreatePropertyWebsite Insert to table Listing_PropertyWebsite If Exists]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS Actual;
    DROP TABLE IF EXISTS Expected;
    
    EXEC tSQLt.FakeTable @TableName = 'Listing_PropertyWebsite', @Identity = 0, @Defaults = 2;
	
	Declare @IdListing VARCHAR(50) = '527-l-704-17_21314618';
	
	INSERT INTO Listing_PropertyWebsite(IdListing,ProcessStatus,IncludeBilling)
	Select @IdListing,0,1
    
    SELECT
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
	INTO Actual
	FROM Listing_PropertyWebsite;
	
	SELECT
		IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
	INTO Expected
	FROM Listing_PropertyWebsite;

	--ACT
    EXEC [usp_Listing_CreatePropertyWebsite] @IdListing = @IdListing
		
	INSERT INTO Actual(IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain)
	SELECT IdPropertyWebsite
		,IdListing
		,ProcessStatus
		,WebsiteUrl
		,DedicatedDomain
		,Username
		,Password
		,ResponseLog
		,IdTemplate
		,IncludeBilling
		,InitialDedicatedDomain
		,RenewedDate
		,RedirectURL
		,DateAddedInitialDedicatedDomain
	FROM Listing_PropertyWebsite;
	
	--ASSERT
    EXECUTE tSQLt.AssertEqualsTable 
             'expected', 
             'actual';

END