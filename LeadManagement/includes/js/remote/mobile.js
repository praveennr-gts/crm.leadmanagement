define(['module', 'api'], function (module, api) {
    var mobile = {};

    var platform = '';
    var idRegistration = '';

    mobile.onNotificationGCM = function (e) {
        switch (e.event) {
            case 'registered':
                if (e.regid.length > 0) {
                    platform = 'G';
                    idRegistration = e.regid;
                    console.log("Regid " + e.regid);
                }
                break;

            case 'message':
                // this is the actual push notification. its format depends on the data model from the push server
                console.log('message = ' + e.message + ' msgcnt = ' + e.msgcnt);
                break;

            case 'error':
                console.log('GCM error = ' + e.msg);
                break;

            default:
                console.log('An unknown GCM event has occurred');
                break;
        }
    };

    mobile.makeCall = function (number) {
        // TODO: Update this pseudo code
        // validate number
        // Make phone call to number

        //TODO: should we try to remove all dashes and spaces from the phone number?
        var valid = false;
       
        var regexUsaPhone = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
        var regexIntPhone = /^\+(?:[0-9] ?){6,14}[0-9]$/;
        if (regexUsaPhone.test(number) || regexIntPhone.test(number)) {
            valid = true;
        }
        console.log("valid:" + valid);
        //return;
        if (valid) {
            window.location.href = 'tel:' + number;
        } else {
            //what should we do - we should really disable the phone button and show the phone for manual 
            //calling  
            Growl.error({ title: "Error", text: "Invalid Phone Number." });
        }


    };

    mobile.updatePushNotification = function (register) {
        if ((platform) && (idRegistration))
            api.updatePushNotification(platform, idRegistration, register);
    };


    mobile.onDeviceReady = function () {
        var pushNotification = window.plugins.pushNotification;

        var successHandler = function (result) {
            console.log('Callback Success! Result = ' + result);
        };

        var errorHandler = function (error) {
            console.log(error);
        };

        pushNotification.register(successHandler, errorHandler, { "senderID": "420277817321", "ecb": "onNotificationGCM" });
    };

    mobile.addToContact = function (params) {
        /*
        var myContact = navigator.contacts.create(params);
        myContact.note = "CRM Lead Management Contact";
        myContact.save(onsuccess, onerror);

        console.log("The contact, " + myContact.displayName + ", note: " + myContact.note);
        console.log(params);*/
        console.log("in AddToContact");

        try {
            var contact = navigator.contacts.create({ "displayName": "Dooney Evans" });

            console.log(contact);

            var contactName = {
                formatted: "Dooney Evans",
                familyName: "Evans",
                givenName: "Dooney",
                middleName: ""
            };

            contact.name = contactName;

            var phoneNumbers = [1];
            phoneNumbers[0] = new ContactField('work', '512-555-1234', true);
            contact.phoneNumbers = phoneNumbers;

            contact.save(
                  function () { alert("Contact saved."); },
                  function (e) { alert("Contact save failed: " + e.code); }
              );
            console.log("you have saved the contact");
        } catch (err) {
            console.log("error: " + err);
        }

    };

    function onsuccess() {
        alert("Save Success");

    };

    function onerror(contactError) {
        console.log(contactError);
    };

    return mobile;
});
