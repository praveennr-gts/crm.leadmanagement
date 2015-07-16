define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var pocketlistingmanagerview = {};

    //POCKETLISTINGMANAGER
    pocketlistingmanagerview.getPocketListings = function (data, callback) {
        //console.log("calling overload getPocketListings - getOfflineListings");
        api.getOfflineListings({}, function (response) {
            callback(response);
        });
    };
    //END POCKETLISTINGMANAGER



    return {
        pocketlistingmanagerview: pocketlistingmanagerview
    };
});