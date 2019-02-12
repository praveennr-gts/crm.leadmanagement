IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DealStatus'
		)
	DROP TABLE DealStatus


IF OBJECT_ID('usp_Configuration_DealStatus') IS NOT NULL
	DROP PROCEDURE usp_Configuration_DealStatus
GO