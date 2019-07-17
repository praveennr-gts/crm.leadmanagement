IF NOT EXISTS(Select 1 FROM Configuration_ModelValidators Where IdWebsite=0)
Begin

Insert INTO Configuration_ModelValidators(IdWebsite,ContactValidator)
Select 0,'{
	"FirstName": {
		"IsRequired": true,
		"RegExp": "/^[a-z ,.''-]+$/i",
		"RegExpMessage": "Invalid characters were detected"
	},
	"LastName": {
		"IsRequired": false,
		"RegExp": "/^[a-z ,.''-]+$/i",
		"RegExpMessage": "Invalid characters were detected"
	},
	"Email":{
		"IsRequired": true,
		"RegExp": "^\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}$",
		"RegExpMessage": "Invalid characters were detected"
	}
}'

END