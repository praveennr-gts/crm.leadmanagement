USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROC [testListingDetailsPage].[test update Listing Enhancement]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'EnhanceListing_Multimedia_Log'

	EXEC tSQLt.FakeTable @TableName = 'EnhanceListing_Multimedia_Log_Photos'

	EXEC tSQLt.FakeTable @TableName = 'Enhanced_ListingsMultimedia'

	EXEC tSQLt.FakeTable @TableName = 'Enhanced_Listings'

	EXEC tSQLt.FakeTable @TableName = 'Queue_SyncListingsToAdmin'

	SELECT L.IdListing
		,QS.IPADDRESS
		,M.IdAccountGroup
		,M.IdAccount
		,M.Path
		,M.OrderNo
	INTO Expected
	FROM EnhanceListing_Multimedia_Log L
	INNER JOIN Enhanced_ListingsMultimedia M ON M.IdListing = L.IdListing
	INNER JOIN EnhanceListing_Multimedia_Log_Photos P ON m.path = P.path
	INNER JOIN Enhanced_Listings EL ON EL.IdListing = M.IdListing
	INNER JOIN Queue_SyncListingsToAdmin QS ON QS.IdListing = M.IdListing

	DECLARE @LM [typ_Multimedia]

	INSERT INTO @LM
	VALUES (
		N'https://dvvjkgh94f2v6.cloudfront.net/174ba08a/3253914/83dcefb7.jpeg?date=2020-09-20'
		,1
		,NULL
		,1
		,10
		,'ABC'
		,'2022-02-15 01:38:24.297'
		)
		,(
		N'https://s3.amazonaws.com/xcelerate.listings/%5B0855a93e-861b-4117-8728-ca3e8398f8b7%5D3.png'
		,2
		,NULL
		,1
		,10
		,'test1'
		,'2022-02-15 01:38:24.297'
		)
		,(
		N'https://s3.amazonaws.com/xcelerate.listings/%5Bd39b3f0d-e2c3-437a-aeb1-6e69ecbb1c85%5Dchildren-817365_640.jpg'
		,3
		,NULL
		,1
		,10
		,'test3'
		,'2022-02-15 01:38:24.297'
		)

	DECLARE @IdAppUser INT = 10
		,@IpAddress VARCHAR(100) = N'172.22.2.214'
		,@IdAccountgroup INT = 10
		,@IdAccount INT = 1075
		,@IdListing NVARCHAR(100) = '580-16_325391444'
		,@CommentsLong NVARCHAR(max) = NULL
		,@OpenHouse SMALLINT = NULL
		,@OpenHouse1Date DATETIME = NULL
		,@OpenHouse1Time NVARCHAR(50) = NULL
		,@OpenHouse2Date DATETIME = NULL
		,@OpenHouse2Time NVARCHAR(50) = NULL
		,@OpenHouse3Date DATETIME = NULL
		,@OpenHouse3Time NVARCHAR(50) = NULL
		,@OpenHouse4Date DATETIME = NULL
		,@OpenHouse4Time NVARCHAR(50) = NULL

	INSERT INTO Enhanced_ListingsMultimedia (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,Type
		,Path
		)
	SELECT 10
		,1075
		,'580-16_325391444'
		,1
		,1
		,'https://s3.amazonaws.com/xcelerate.listings/[8ab60603-9f8f-433d-bb2b-d3a4e11ff84f]Saruxa.jpg'

	INSERT INTO Enhanced_Listings (
		IdAccountGroup
		,IdAccount
		,IdListing
		)
	SELECT IdAccountGroup = 10
		,IdAccount = 1075
		,IdListing ='580-16_325391444'

	INSERT INTO expected (
		IdListing
		,IPADDRESS
		,IdAccountGroup
		,IdAccount
		,Path
		,OrderNo
		)
	SELECT @IdListing
		,@IpAddress
		,@IdAccountGroup
		,@IdAccount
		,[path]
		,OrderNo
	FROM @LM

	EXEC usp_EnhanceListing_Multimedia @IdAppUser = 10
		,@IpAddress = @IpAddress
		,@IdAccountgroup = @IdAccountgroup
		,@IdAccount = @IdAccount
		,@IdListing = @IdListing
		,@CommentsLong = N'updated new listing pics'
		,@LM = @LM

	SELECT L.IdListing
		,l.IPADDRESS
		,M.IdAccountGroup
		,M.IdAccount
		,M.Path
		,M.OrderNo
	INTO actual
	FROM EnhanceListing_Multimedia_Log L
	INNER JOIN Enhanced_ListingsMultimedia M ON M.IdListing = L.IdListing
	INNER JOIN EnhanceListing_Multimedia_Log_Photos P ON m.path = P.path
	INNER JOIN Enhanced_Listings EL ON EL.IdListing = M.IdListing
	INNER JOIN Queue_SyncListingsToAdmin QS ON QS.IdListing = M.IdListing
	WHERE M.IdListing = @IdListing


	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END