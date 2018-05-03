SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_Admin_RefreshDbObjects]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_Admin_RefreshDbObjects]
END
GO 


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--usp_Admin_RefreshDbObjects 0, 0, 1, 1, 1, 1
CREATE PROCEDURE [dbo].[usp_Admin_RefreshDbObjects]
	@refreshViews BIT = 1,
	@refreshDMLTriggers BIT = 1,
	@refreshProcedures BIT = 1,
	@refreshFunctions BIT = 1,
	@refreshDDLTriggers BIT = 1,
	@raiseError BIT = 1
AS
BEGIN

	SELECT '____________________________________________________________________________________________________________________________' AS Name, 
			'____________________________________________________________________________________________________________________________' AS Type, 
			'________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________________' AS Error 
	INTO _DBRefreshResults

	DELETE FROM _DBRefreshResults

	DECLARE @stmt_refresh_object NVARCHAR(400) 
	DECLARE @object NVARCHAR(100);
	IF(@refreshViews = 1)
	BEGIN
		PRINT ' -- Refreshing all VIEWS in database ' + Quotename(Db_name()) + ' :' 

		DECLARE c_refresh_object CURSOR FOR 
		  SELECT DISTINCT 'EXEC sp_refreshview ''' + Quotename(ss.NAME) + '.' + Quotename(so.NAME) + '''' AS stmt_refresh_views, so.NAME AS Name
		  FROM   sys.objects AS so 
				 INNER JOIN sys.sql_expression_dependencies AS sed 
						 ON so.object_id = sed.referencing_id 
				 INNER JOIN sys.schemas AS ss 
						 ON so.schema_id = ss.schema_id 
		  WHERE  so.type = 'V' 
				 AND sed.is_schema_bound_reference = 0 

		OPEN c_refresh_object 

		FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object

		WHILE @@FETCH_STATUS = 0 
		  BEGIN 
			  PRINT @stmt_refresh_object 
			  BEGIN TRY	
				BEGIN TRAN
					EXEC Sp_executesql @stmt_refresh_object
				COMMIT TRAN 
			  END TRY
			  BEGIN CATCH
				ROLLBACK TRAN
				INSERT INTO _DBRefreshResults
				SELECT @object, 'VIEW', ERROR_MESSAGE()
			  END CATCH

			  FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 
		  END 

		CLOSE c_refresh_object 

		DEALLOCATE c_refresh_object 
	END
	
	IF(@refreshDMLTriggers = 1)
	BEGIN
		PRINT ' -- Refreshing all DML TRIGGERS in database ' + Quotename(Db_name()) + ' :' 

		DECLARE c_refresh_object CURSOR FOR 
		  SELECT DISTINCT 'EXEC sp_refreshsqlmodule ''' + Quotename(schemas.NAME) + '.' + Quotename(triggers.NAME) + '''' AS stmt_refresh_dml_triggers, triggers.NAME AS Name
		  FROM   sys.triggers AS triggers WITH(nolock) 
				 INNER JOIN sys.objects AS objects WITH(nolock) 
						 ON objects.object_id = triggers.parent_id 
				 INNER JOIN sys.schemas AS schemas WITH(nolock) 
						 ON schemas.schema_id = objects.schema_id 
				 LEFT JOIN sys.sql_modules AS sql_modules WITH(nolock) 
						ON sql_modules.object_id = triggers.object_id 
				 LEFT JOIN sys.assembly_modules AS assembly_modules WITH(nolock) 
						ON assembly_modules.object_id = triggers.object_id 
				 LEFT JOIN sys.assemblies AS assemblies WITH(nolock) 
						ON assemblies.assembly_id = assembly_modules.assembly_id 
				 LEFT JOIN sys.database_principals AS principals WITH(nolock) 
						ON principals.principal_id = 
						   assembly_modules.execute_as_principal_id 
							OR principals.principal_id = 
							   sql_modules.execute_as_principal_id 
		  WHERE  Rtrim(objects.type) IN ( 'U', 'V' ) 
				 AND parent_class = 1 
				 AND sql_modules.is_schema_bound = 0 

		OPEN c_refresh_object 

		FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 

		WHILE @@FETCH_STATUS = 0 
		  BEGIN 
			  PRINT @stmt_refresh_object 
			  BEGIN TRY
				BEGIN TRAN
					EXEC Sp_executesql @stmt_refresh_object 
				COMMIT TRAN
			  END TRY
			  BEGIN CATCH
				ROLLBACK TRAN
				INSERT INTO _DBRefreshResults
				SELECT @object, 'DML TRIGGER', ERROR_MESSAGE()
			  END CATCH
			  FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 
		  END 

		CLOSE c_refresh_object 

		DEALLOCATE c_refresh_object 
	END
	
	IF(@refreshProcedures = 1)
	BEGIN
		PRINT ' -- Refreshing all PROCEDURES in database ' + Quotename(Db_name()) + ' :' 

		DECLARE c_refresh_object CURSOR FOR 
		  SELECT DISTINCT 'EXEC sp_refreshsqlmodule ''' + Quotename(s.NAME) + '.' + Quotename(p.NAME) + '''' AS stmt_refresh_procedures, p.NAME AS Name 
		  FROM   sys.procedures AS p WITH(nolock) 
				 LEFT JOIN sys.schemas AS s WITH(nolock) 
						ON p.schema_id = s.schema_id 
				 LEFT JOIN sys.sql_modules AS sm WITH(nolock) 
						ON p.object_id = sm.object_id 
				 LEFT JOIN sys.assembly_modules AS am WITH(nolock) 
						ON p.object_id = am.object_id 
				 LEFT JOIN sys.assemblies AS a 
						ON a.assembly_id = am.assembly_id 
				 LEFT JOIN sys.objects AS o WITH(nolock) 
						ON sm.object_id = o.object_id 
				 LEFT JOIN sys.database_principals AS dp WITH(nolock) 
						ON sm.execute_as_principal_id = dp.principal_id 
							OR am.execute_as_principal_id = dp.principal_id 
				 LEFT JOIN sys.database_principals AS dp1 WITH(nolock) 
						ON o.principal_id = dp1.principal_id 
		  WHERE  ( Cast(CASE 
						  WHEN p.is_ms_shipped = 1 THEN 1 
						  WHEN (SELECT major_id 
								FROM   sys.extended_properties 
								WHERE  major_id = p.object_id 
									   AND minor_id = 0 
									   AND class = 1 
									   AND NAME = 'microsoft_database_tools_support') IS 
							   NOT NULL 
								 THEN 1 
						  ELSE 0 
						END AS BIT) = 0 ) AND p.NAME NOT LIKE '%usp_Admin_RefreshDbObjects%'

		OPEN c_refresh_object 

		FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 

		WHILE @@FETCH_STATUS = 0 
		  BEGIN 
			  PRINT @stmt_refresh_object 
			  BEGIN TRY
				 BEGIN TRAN
					EXEC Sp_executesql @stmt_refresh_object 
				 COMMIT TRAN
			  END TRY
			  BEGIN CATCH
				ROLLBACK TRAN
				INSERT INTO _DBRefreshResults
				SELECT @object, 'PROCEDURE', ERROR_MESSAGE()
			  END CATCH
			  FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 
		  END 

		CLOSE c_refresh_object 

		DEALLOCATE c_refresh_object 
	END
	
	IF(@refreshFunctions = 1)
	BEGIN
		PRINT ' -- Refreshing all FUNCTIONS in database ' + Quotename(Db_name()) + ' :' 

		DECLARE c_refresh_object CURSOR FOR 
		  SELECT DISTINCT 'EXEC sp_refreshsqlmodule ''' + Quotename(Schema_name(o.schema_id)) + '.' + Quotename(o.NAME) + '''' AS stmt_refresh_functions, o.NAME AS Name  
		  FROM   sys.objects AS o WITH(nolock) 
				 LEFT JOIN sys.sql_modules AS sm WITH(nolock) 
						ON o.object_id = sm.object_id 
				 LEFT JOIN sys.assembly_modules AS am WITH(nolock) 
						ON o.object_id = am.object_id 
				 LEFT JOIN sys.database_principals p1 WITH(nolock) 
						ON p1.principal_id = o.principal_id 
				 LEFT JOIN sys.database_principals p2 WITH(nolock) 
						ON p2.principal_id = am.execute_as_principal_id 
				 LEFT JOIN sys.database_principals p3 WITH(nolock) 
						ON p3.principal_id = sm.execute_as_principal_id 
				 LEFT JOIN sys.assemblies AS ass WITH(nolock) 
						ON ass.assembly_id = am.assembly_id 
		  WHERE  o.type IN ( 'FN', 'IF', 'TF', 'AF', 
							 'FS', 'FT' ) 
				 AND sm.is_schema_bound = 0 

		OPEN c_refresh_object 

		FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 

		WHILE @@FETCH_STATUS = 0 
		  BEGIN 
			  PRINT @stmt_refresh_object 
			  BEGIN TRY
				BEGIN TRAN
					EXEC Sp_executesql @stmt_refresh_object
				COMMIT TRAN 
			  END TRY
			  BEGIN CATCH
				ROLLBACK TRAN
				INSERT INTO _DBRefreshResults
				SELECT @object, 'FUNCTION', ERROR_MESSAGE()
			  END CATCH
			  FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 
		  END 

		CLOSE c_refresh_object 

		DEALLOCATE c_refresh_object 
	END
	
	IF(@refreshDDLTriggers = 1)
	BEGIN
		PRINT ' -- Refreshing all DDL TRIGGERS on database ' + Quotename(Db_name()) + ' :' 

		DECLARE c_refresh_object CURSOR FOR 
		  SELECT DISTINCT 'EXEC sp_refreshsqlmodule ''' + Quotename(t.NAME) + ''',' + '''DATABASE_DDL_TRIGGER''' AS stmt_refresh_ddl_triggers, t.NAME AS Name   
		  FROM   sys.triggers AS t WITH(nolock) 
				 LEFT JOIN sys.sql_modules AS sm WITH(nolock) 
						ON t.object_id = sm.object_id 
				 LEFT JOIN sys.assembly_modules AS am WITH(nolock) 
						ON t.object_id = am.object_id 
				 LEFT JOIN sys.assemblies AS assemblies WITH(nolock) 
						ON assemblies.assembly_id = am.assembly_id 
				 LEFT JOIN sys.database_principals AS principals WITH(nolock) 
						ON principals.principal_id = sm.execute_as_principal_id 
							OR principals.principal_id = am.execute_as_principal_id 
		  WHERE  parent_class = 0 

		OPEN c_refresh_object 

		FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 

		WHILE @@FETCH_STATUS = 0 
		  BEGIN 
			  PRINT @stmt_refresh_object 
			  BEGIN TRY
				BEGIN TRAN
					EXEC Sp_executesql @stmt_refresh_object
				COMMIT TRAN 
			  END TRY
			  BEGIN CATCH
				ROLLBACK TRAN
				INSERT INTO _DBRefreshResults
				SELECT @object, 'DDL TRIGGER', ERROR_MESSAGE()
			  END CATCH
			  FETCH next FROM c_refresh_object INTO @stmt_refresh_object, @object 
		  END 

		CLOSE c_refresh_object 

		DEALLOCATE c_refresh_object 
	END
	
	SELECT * FROM _DBRefreshResults

	IF(@raiseError = 1 AND EXISTS(SELECT 1 FROM _DBRefreshResults))
	BEGIN
		DROP TABLE _DBRefreshResults

		RAISERROR(N'Refresh errors have occured!', 11, 1);
	END

	DROP TABLE _DBRefreshResults

	PRINT 'Metadata update for non-schema-bound objects is done.' 
END
 
GO

GRANT EXEC ON [dbo].[usp_Admin_RefreshDbObjects] TO [crm]