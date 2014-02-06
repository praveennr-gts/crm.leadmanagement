define(['module', 'api'], function (module, api) {
    var mobile = {};

    var platform = '';
    var idRegistration = '';

    function onNotificationGCM(e) {
      switch( e.event )
      {
          case 'registered':
              if ( e.regid.length > 0 )
              {
                platform = 'G';
                idRegistration = e.regid;
                console.log("Regid " + e.regid);
              }
          break;

          case 'message':
            // this is the actual push notification. its format depends on the data model from the push server
            console.log('message = '+e.message+' msgcnt = '+e.msgcnt);
          break;

          case 'error':
            console.log('GCM error = '+e.msg);
          break;

          default:
            console.log('An unknown GCM event has occurred');
            break;
      }
    };

    mobile.updatePushNotification = function(register)
    {        
        if ((platform) && (idRegistration))
            api.updatePushNotification(platform, idRegistration, register);
    }

    mobile.onDeviceReady = function(){
        var pushNotification = window.plugins.pushNotification;
        
        var successHandler = function(result)
        {
          console.log('Callback Success! Result = '+result);
        };

        var errorHandler = function(error)
        {
          console.log(error);
        };

        pushNotification.register(successHandler, errorHandler,{"senderID":"420277817321","ecb":"onNotificationGCM"});
    }

    mobile.addToContact = function (params) {

        var myContact = navigator.contacts.create(params);
        myContact.note = "CRM Lead Management Contact";
        myContact.save(onsuccess, onerror);

        console.log("The contact, " + myContact.displayName + ", note: " + myContact.note);
        console.log(params);
    };
    function onsuccess() {
        alert("Save Success");

    };
    function onerror(contactError) {
        alert(contactError.code);
    };

    return mobile;
});
