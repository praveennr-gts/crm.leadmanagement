SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestListingDetailsPageGetListingEnhancement].[test GetListingEnhancement]
AS 
BEGIN
	
	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;    

	EXEC tSQLt.FakeTable @TableName = 'Enhanced_ListingsMultimedia'
			,@Identity = 0
			,@Defaults = 1;


		CREATE TABLE [dbo].[Actual] (
			[IdAccountGroup] [int] NOT NULL,
			[IdAccount] [int] NOT NULL,
			[IdListing] [nvarchar](100) NOT NULL,
			[Path] [nvarchar](300) NULL,
			[OrderNo] [int] NOT NULL,
			[Caption] [nvarchar](200) NULL,
			[Type] [int] NOT NULL,
			[UploaderAppUserId] [int] NULL,
			[UploaderAppUserName] VARCHAR(500),
			[Title] [nvarchar](200) NULL,
			[UploadedDate] [datetime] NULL
			)

		CREATE TABLE [dbo].[Expected] (
			[IdAccountGroup] [int] NOT NULL,
			[IdAccount] [int] NOT NULL,
			[IdListing] [nvarchar](100) NOT NULL,
			[Path] [nvarchar](300) NULL,
			[OrderNo] [int] NOT NULL,
			[Caption] [nvarchar](200) NULL,
			[Type] [int] NOT NULL,
			[UploaderAppUserId] [int] NULL,
			[UploaderAppUserName] VARCHAR(500),
			[Title] [nvarchar](200) NULL,
			[UploadedDate] [datetime] NULL
			)

		DECLARE @IdListing NVARCHAR(500) = '10305157', @AccountHierarchy NVARCHAR(500) = '170/165/2/169/170', @TodDate DATETIME = GETDATE()

		INSERT INTO Enhanced_ListingsMultimedia(
				 [IdAccountGroup]
			  ,[IdListing]
			  ,[OrderNo]
			  ,[Path]
			  ,[Caption]
			  ,[IdAccount]
			  ,[Type]
			  ,[Uploader]
			  ,[Title]
			  ,[UploadedDate]
			  ,[UploaderAppUserId])
		SELECT 170,'10305157',1,'https://s3.amazonaws.com/xcelerate.media/%5B89256566-f0a8-4595-b918-28e03caab5a5%5DCityhomes%202.png',NULL,170,1,NULL,'Cityhomes 2.png',@TodDate,1617
		UNION ALL
		SELECT 170,'10305157',2,'https://s3.amazonaws.com/xcelerate.media/%5Bdb90e506-c9f9-4948-9a3a-83170f4886d6%5DCityhomes%201.png',NULL,170,1,NULL,'Cityhomes 1.png',@TodDate,1617


		INSERT INTO [Expected]
		(
			[IdAccountGroup],
			[IdAccount],
			[IdListing],
			[Path],
			[OrderNo],
			[Caption],
			[Type],
			[UploaderAppUserId],
			[UploaderAppUserName],
			[Title],
			[UploadedDate]
			)
		SELECT DISTINCT
		[IdAccountGroup]
		,[IdAccount]
      ,[IdListing]
	   ,[Path]
      ,[OrderNo]
      ,[Caption]
      ,[Type]
	  ,[UploaderAppUserId]
	  ,b.Firstname+' '+b.Lastname
      ,[Title]
      ,@TodDate
	 FROM Enhanced_ListingsMultimedia a
	 INNER JOIN Appuser b
	 ON a.[UploaderAppUserId] = b.IdAppuser
	 WHERE a.IdListing = @IdListing

	 INSERT INTO [actual]
	 EXEC [usp_EnhanceListing_GetMultimedia] @AccountHierarchy = @AccountHierarchy
	,@IdListing = @IdListing

	EXECUTE tSQLt.AssertEqualsTable 'expected'
			,'actual';
END
GO

	