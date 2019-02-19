	SELECT DISTINCT IdContact INTO TempContacts FROM ContactTag WHERE IdTag IN (SELECT IdTag FROM Configuration_Tags WHERE [Key] IS NULL)

	UPDATE Configuration_Tags
	SET [Key] = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
	WHERE [Key] is null

	INSERT INTO ContactChangeLogs (
					IdContact
					,[Action]
					,[Source]
					)
				SELECT IdContact
					,'update'
					,'missing tag key'
				FROM TempContacts	
					
	DROP TABLE TempContacts