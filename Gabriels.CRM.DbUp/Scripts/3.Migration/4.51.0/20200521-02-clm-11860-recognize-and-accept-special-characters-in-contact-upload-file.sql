UPDATE Configuration_ModelValidators
SET ContactValidator = '{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"^[^0-9\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"LastName","Validator":{"IsRequired":true,"RegExp":"^[^0-9\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"Email","Validator":{"IsRequired":true,"RegExp":"^[^-+.'',&\\s\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+[^,&\\s\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
WHERE IdWebsite = 0
GO

UPDATE Configuration_ModelValidators
SET ContactValidator = '{"FieldValidators":[{"FieldName":"FirstName","Validator":{"IsRequired":true,"RegExp":"^[^0-9\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"LastName","Validator":{"IsRequired":false,"RegExp":"^[^0-9\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+$","RegExpMessage":"Invalid characters were detected"}},{"FieldName":"Email","Validator":{"IsRequired":false,"RegExp":"^[^-+.'',&\\s\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]+[^,&\\s\\/\\]\\\\!¡÷?¿=@#$%ˆ^*(){}[|~<>;:]*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$","RegExpMessage":"Invalid characters were detected"}}]}'
WHERE IdWebsite > 0
GO
