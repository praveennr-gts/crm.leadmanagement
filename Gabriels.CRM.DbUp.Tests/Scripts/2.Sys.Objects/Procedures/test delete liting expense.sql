USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC [testListingExpense].[test delete liting expense]
AS
BEGIN
	DROP TABLE

	IF EXISTS Actual;
		DROP TABLE

	IF EXISTS Expected;
		EXEC tSQLt.FakeTable @TableName = 'Listing_Expense'
			,@Identity = 0
			,@Defaults = 1;

	CREATE TABLE Actual (Active CHAR)

	CREATE TABLE Expected (Active CHAR)

	DECLARE @IdListingExpense INT = 1
		,@IdListing VARCHAR(50) = '258-l-1486-ym5wwh'
		,@Category VARCHAR(200) = 'Advertisement'
		,@Amount MONEY = 52200
		,@DateCreated DATETIME = GETDATE()
		,@Comments VARCHAR(MAX) = ''
		,@Active CHAR = 'N'
		,@Attachments VARCHAR(MAX) = ''

	INSERT INTO Expected (Active)
	SELECT @Active

	INSERT INTO Listing_Expense (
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

	EXECUTE [dbo].[usp_Listing_DeleteExpense] @IdListingExpense = @IdListingExpense

	INSERT INTO actual (Active)
	SELECT Active
	FROM Listing_Expense
	WHERE IdListingExpense = @IdListingExpense

	EXECUTE tSQLt.AssertEqualsTable 'expected'
		,'actual';
END