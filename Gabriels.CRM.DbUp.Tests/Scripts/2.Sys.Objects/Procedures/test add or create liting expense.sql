USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROC [testListingExpense].[test add or create liting expense]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'Listing_Expense'
			,@Identity = 1
			,@Defaults = 1;

	CREATE TABLE Actual (
		IdListingExpense INT
		,IdListing VARCHAR(50)
		,Category VARCHAR(200)
		,Amount MONEY
		,DateCreated DATETIME
		,Comments VARCHAR(MAX)
		,Active CHAR
		,Attachments VARCHAR(MAX)
		)

	CREATE TABLE Expected (
		IdListingExpense INT
		,IdListing VARCHAR(50)
		,Category VARCHAR(200)
		,Amount MONEY
		,DateCreated DATETIME
		,Comments VARCHAR(MAX)
		,Active CHAR
		,Attachments VARCHAR(MAX)
		)

	DECLARE @IdListingExpense INT = 1
		,@IdListing VARCHAR(50) = '258-l-1486-ym5wwh'
		,@Category VARCHAR(200) = 'Advertisement'
		,@Amount MONEY = 52200
		,@DateCreated DATETIME = GETDATE()
		,@Comments VARCHAR(MAX) = ''
		,@Active CHAR = 'Y'
		,@Attachments VARCHAR(MAX) = ''

	
	INSERT INTO Expected (
		IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
		)
	SELECT @IdListingExpense
		,@IdListing
		,@Category
		,@Amount
		,@DateCreated
		,@Comments
		,@Active
		,@Attachments
		
	INSERT INTO actual
	EXECUTE [dbo].[usp_Listing_CreateExpense] @IdListing = @IdListing
		,@Category = @Category
		,@Amount = @Amount
		,@DateCreated = @DateCreated
		,@Comments = @Comments
		,@Attachments = @Attachments


	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END