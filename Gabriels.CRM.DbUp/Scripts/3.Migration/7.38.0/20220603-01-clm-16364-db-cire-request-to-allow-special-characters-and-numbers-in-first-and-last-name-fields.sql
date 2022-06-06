UPDATE Configuration_ModelValidators
SET ContactValidator = '{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
WHERE IdWebsite IN (
		170
		,600
		,607
		,680
		)
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ModelValidators
		WHERE IdWebsite IN (
				681
				,682
				,683
				,684
				,685
				,686
				,687
				,688
				,689
				,690
				,691
				,692
				,693
				)
		)
BEGIN
	INSERT INTO Configuration_ModelValidators (
		IdWebsite
		,ContactValidator
		)
	SELECT 681
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 682
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 683
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 684
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 685
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 686
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 687
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 688
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 689
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 690
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 691
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 692
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
	
	UNION
	
	SELECT 693
		,'{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"","RegExpMessage":""}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"","RegExpMessage":""}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'	
END
GO