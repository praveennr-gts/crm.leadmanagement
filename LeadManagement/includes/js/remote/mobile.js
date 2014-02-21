define(['module', 'api', 'uimanager'], function (module, api, UIManager) {
    var mobile = {};

    var idRegistration = '';
    var platform = '';

    mobile.onNotificationGCM = function (e) {
        switch (e.event) {
            case 'registered':
                if (e.regid.length > 0) {
                    idRegistration = e.regid;
                    platform = 'G';
                    api.updatePushNotification(platform, idRegistration, true);                    
                    console.log("Regid " + e.regid);
                }
                break;

          case 'message':
            // this is the actual push notification. its format depends on the data model from the push server
            console.log(JSON.stringify(e.payload));
            if (e.payload)
                UIManager.navigateToDetail('leaddetail', e.payload.id);
          break;

            case 'error':
                console.log('GCM error = ' + e.msg);
                break;

            default:
                console.log('An unknown GCM event has occurred');
                break;
        }
    };

    mobile.onNotificationAPN = function (e) {
        if (e.id)
          UIManager.navigateToDetail('leaddetail', e.id);
    };

    mobile.makeCall = function (number) {
        /*
        var regexUsaPhone = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
        var regexIntPhone = /^\+(?:[0-9] ?){6,14}[0-9]$/;
        if (regexUsaPhone.test(number) || regexIntPhone.test(number)) {
        valid = true;
        }

        if (regexIntPhone.test("+" + number)) {
        valid = true;
        number = "+" + number;
        }
        */

        var reg = /^[\d+\-\+]+$/;

        console.log("phone validation: " + reg.test(number));
        //should we call it here or should we call it from the module - we can pass 
        if (reg.test(number)) {
            window.location.href = 'tel:' + number;
        } else {
            Growl.error({ title: "Error", text: "Invalid Phone Number." });
        }

    };

    mobile.onDeviceReady = function () {

    };

    mobile.registerPushNotification = function()
    {
        var pushNotification = window.plugins.pushNotification;

        console.log("in push notification registration");
        console.log(device.platform);

        var errorHandler = function (error) {
            console.log(error);
        };

        switch (device.platform)
        {
            case "Android":                
                var successHandler = function (result) {
                    console.log('Callback Success! Result = ' + result);
                };
                pushNotification.register(successHandler, errorHandler, { "senderID": "420277817321", "ecb": "onNotificationGCM" });
                break;
            case "iOS":
                var tokenHandler = function(result){
                    console.log('device token = ' + result);
                    idRegistration = result;
                    platform = 'A';
                    api.updatePushNotification(platform, idRegistration, true);
                };
                pushNotification.register(tokenHandler, errorHandler, { "badge": "true", "sound": "true", "alert": "true", "ecb": "onNotificationAPN" });
                break;
            default:
                break;                
        };
    }

    mobile.addToContact = function (params) {
        try {
            var contact = navigator.contacts.create({ "displayName": params.name });

            var contactName = {
                formatted: params.name,
                familyName: "",
                givenName: "",
                middleName: ""
            };

            contact.name = contactName;

            var phoneNumbers = [1];
            phoneNumbers[0] = new ContactField('mobile', params.phone, true);
            contact.phoneNumbers = phoneNumbers;

            var emails = [1];
            emails[0] = new ContactField('email', params.email, false);
            contact.emails = emails;

            contact.note = "CRM Lead Management Contact";

            contact.save(
              function () {
                  console.log("Contact saved.");
                  Growl.success({ title: "Success", text: "Add to phonebook succeeded." });
              },
              function (e) {
                  console.log("Contact save failed: " + e.code);
                  Growl.error({ title: "Error", text: "Add to phonebook failed." });
              }
            );
            console.log("you have saved the contact");
        }
        catch (e) {
            alert(e);
        }
    };

    return mobile;
});
