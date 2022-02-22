USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetListingExpense].[test GetListingExpense for other clients]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;
	
	EXEC tSQLt.FakeTable @TableName = 'Listing_Expense'
			,@Identity = 0
			,@Defaults = 0;

	SELECT IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
	INTO Actual
	FROM Listing_Expense;

	SELECT IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
	INTO Expected
	FROM Listing_Expense;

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
	SELECT 1
		,'527-l-704-17_21314618'
		,'Advertisement'
		,1000.00
		,GETDATE()
		,'Test Comments'
		,'Y'
		,''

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
	SELECT IdListingExpense
		,IdListing
		,Category
		,Amount
		,DateCreated
		,Comments
		,Active
		,Attachments
	FROM Listing_Expense

	INSERT INTO Actual
	EXEC [usp_Listing_GetExpense] @IdListing = '527-l-704-17_21314618'

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO