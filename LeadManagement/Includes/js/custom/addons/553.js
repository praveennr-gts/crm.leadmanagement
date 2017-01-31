//Peace SIR
define(["config", "api", "uimanager"], function (config, api, UIManager) {

    var leadmanagerview = {};
    var contactmanagerview = {};

    contactmanagerview.showDownloadButton = function () {
        return api.getUserType() == "Broker" ;
    };
    //LEADMANAGER
       
    leadmanagerview.showDownloadButton = function () {
        return api.getUserType() == "Broker";
    };
       
    //END LEADMANAGER

    return {
        leadmanagerview: leadmanagerview,
        contactmanagerview: contactmanagerview
    };
});