IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_EmailSocialMediaShare
		WHERE IdWebsite = 0
		)
	INSERT INTO Configuration_Website_EmailSocialMediaShare (
		IdWebsite
		,ImageHeight
		,ImageWidth
		,AccessToken
		)
	SELECT 0
		,600
		,800
		,'283011332773912|gBRU_Kv_VGC8SU26yss5ulFZcTc'