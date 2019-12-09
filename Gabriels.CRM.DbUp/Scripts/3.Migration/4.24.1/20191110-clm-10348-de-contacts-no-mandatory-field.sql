IF EXISTS(SELECT 1 FROM Configuration_ModelValidators WHERE IdWebsite=526)
	DELETE Configuration_ModelValidators WHERE IdWebsite=526

INSERT INTO Configuration_ModelValidators(IdWebsite,ContactValidator)
SELECT 526, '{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"^[a-zA-Z ,.''&-]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"^[a-zA-Z ,.''-]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'

