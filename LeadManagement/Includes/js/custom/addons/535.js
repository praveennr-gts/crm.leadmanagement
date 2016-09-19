define(["config", "api", "uimanager"], function (config, api, UIManager) {

    var contactmanagerview = {};
    contactmanagerview.showDownload = function (allowAgentAccessBrokerContacts, userType) {
        return true;
    };

    return {
        contactmanagerview: contactmanagerview
    };
});