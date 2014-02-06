define(['module'], function (module) {
    var mobile = {};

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
