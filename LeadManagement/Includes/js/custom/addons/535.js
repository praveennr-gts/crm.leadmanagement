define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var contactmanagerview = {};
    contactmanagerview.showDownloadButton = function () {
        return true;
    };
    return {
        contactmanagerview: contactmanagerview
    };
});