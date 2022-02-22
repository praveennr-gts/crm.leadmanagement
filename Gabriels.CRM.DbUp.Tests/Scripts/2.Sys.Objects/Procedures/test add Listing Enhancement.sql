USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROC [testListingDetailsPage].[test add Listing Enhancement]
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
		,'image11.jpg'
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
		,1
	FROM @LM

	EXEC usp_EnhanceListing_Multimedia @IdAppUser = 10
		,@IpAddress = @IpAddress
		,@IdAccountgroup = @IdAccountgroup
		,@IdAccount = @IdAccount
		,@IdListing = @IdListing
		,@CommentsLong = N'Added new listing pics'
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