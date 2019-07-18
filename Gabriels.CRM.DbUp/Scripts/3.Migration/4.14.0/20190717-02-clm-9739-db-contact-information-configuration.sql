IF NOT EXISTS(Select 1 FROM Configuration_ModelValidators Where IdWebsite=0)
Begin

Insert INTO Configuration_ModelValidators(IdWebsite,ContactValidator)
Select 0,'{  
   "FieldValidators":[  
      {  
         "FieldName":"FirstName",
         "Validator":{  
            "IsRequired":true,
            "RegExp":"^[a-zA-Z ,.''-]+$",
            "RegExpJS":"^[a-zA-Z ,.''-]+$",
            "RegExpMessage":"Invalid characters were detected"
         }
      },
      {  
         "FieldName":"LastName",
         "Validator":{  
            "IsRequired":true,
            "RegExp":"^[a-zA-Z ,.''-]+$",
            "RegExpJS":"^[a-zA-Z ,.''-]+$",
            "RegExpMessage":"Invalid characters were detected"
         }
      },
      {  
         "FieldName":"Email",
         "Validator":{  
            "IsRequired":true,
            "RegExp":"^\\w+([-+.'']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*$",
            "RegExpJS":"^\w+([-+.'']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$",
            "RegExpMessage":"Invalid characters were detected"
         }
      }
   ]
}'

END