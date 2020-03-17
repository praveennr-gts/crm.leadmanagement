SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_LeadActivity') IS NOT NULL
	DROP PROCEDURE usp_Configuration_LeadActivity
GO

CREATE PROCEDURE [dbo].[usp_Configuration_LeadActivity] @IdAccount INT
	,@IdAccountGroup INT
	,@IdTeam VARCHAR(200) = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@IsCustomer BIT = 0
	,@IsCompanyLead BIT = 0
AS
BEGIN
	
	DECLARE @IdWebsite VARCHAR(100), @IdCategory VARCHAR(100), @SQL NVARCHAR(MAX) = ''

			SET @IdWebsite = (SELECT IdWebsite FROM Cache_ParentAccounts WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount)

			SET @IdCategory = (SELECT TOP 1 MAX(IdCategory) FROM Configuration_LeadActivity WHERE IdWebsite =@IdWebsite)


		SET @SQL = 
			'SELECT a.ActivityType AS Type,a.[Description],CASE WHEN a.EnableStats=''Y'' THEN 1 ELSE 0 END as EnableStats'
			SET @SQL = @SQL+CASE WHEN ISNULL( +@IdCategory, + '') <> '' THEN ',b.IdCategory,b.CategoryName' ELSE '' END
			SET @SQL = @SQL+' FROM dbo.Configuration_LeadActivity a WITH (NOLOCK)'
			SET @SQL = @SQL+CASE WHEN ISNULL( + @IdCategory, + '') <> '' THEN  'LEFT JOIN dbo.Configuration_ActivityTypeCategories b WITH (NOLOCK) ON a.IdCategory = b.IdCategory  WHERE IdWebsite ='  + @IdWebsite  ELSE '' END
			SET @SQL = @SQL+CASE WHEN (ISNULL( + @IdCategory, + '') = '') AND  EXISTS (SELECT 1 FROM Configuration_LeadActivity WHERE IdWebsite = + @IdWebsite ) THEN  ' WHERE IdWebsite =' + @IdWebsite   ELSE '' END
			SET @SQL = @SQL+CASE WHEN (ISNULL( + @IdCategory, + '') = '') AND NOT  EXISTS (SELECT 1 FROM Configuration_LeadActivity WHERE IdWebsite = + @IdWebsite) THEN ' WHERE IdWebsite = 0' ELSE '' END
			SET @SQL = @SQL+CASE WHEN ISNULL( + @IdCategory, + '') <> '' THEN  'AND ((' + CAST(@IsCustomer AS VARCHAR) + '= 0 AND ISNULL(IsLeadActivityType, 0) = 1) OR (' + CAST(@IsCustomer AS VARCHAR) + '= 1 AND ISNULL(IsCustomerActivityType, 0) = 1))' ELSE '' END
			SET @SQL = @SQL+CASE WHEN @IsCompanyLead  = 1 THEN  ' OR (a.IsCompanyActivityType=1 AND a.IdWebsite ='+@IdWebsite+')' ELSE ' AND ISNULL(a.IsCompanyActivityType,0)=0' END
			SET @SQL = @SQL+' ORDER BY  SORTORDER'
			

	EXECUTE SP_EXECUTESQL @SQL
		
END

GO

GRANT EXEC
	ON [dbo].usp_Configuration_LeadActivity
	TO [crm]