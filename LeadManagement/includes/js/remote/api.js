define(['module'], function (module) {
    // service url will change depending on web / mobile
    var host = module.config().host;
    var isMobile = module.config().isMobile;
    var accessToken = "";
    var api = {};
    var userDetail = {};

    api.getUserName = function () {
        return userDetail.Name;
    };

    api.getUserDetail = function (callback) {
        apiRequest("/ajax/user.aspx", "Detail", {}, function (result) {
            userDetail = result;
            callback();
        });
    };

    api.getAccounts = function (callback) {
        apiRequest("/ajax/misc.aspx", "GetAccounts", {}, callback);
    };

    api.logoutUser = function (callback) {
        accessToken = "";
        apiRequest("/ajax/auth.aspx", "Logout", {}, callback);
    };

    api.loginUser = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "Login", formData, callback);
    };

    api.getLeads = function (callback) {
        apiRequest("/ajax/leads.aspx", "ViewAll", {}, callback);
    };

    api.getListings = function (callback) {
        apiRequest("/ajax/listings.aspx", "ViewAll", {}, callback);
    };

    api.getLeadDetail = function (idLead, callback) {
        apiRequest("/ajax/leads.aspx", "Detail", { "idlead": idLead }, callback);
    };

    api.getAgents = function (callback) {
        apiRequest("/ajax/user.aspx", "ViewAll", {}, callback);
    };

    api.getLeadMessage = function (callback) {
        apiRequest("/ajax/stats.aspx", "GetLeadMessage", {}, callback);
    };

    api.getLeadCount = function (callback) {
        apiRequest("/ajax/stats.aspx", "GetLeadCount", {}, callback);
    };

    api.createLead = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateLead", formData, callback);
    };

    api.updateLead = function (idLead, formData, callback) {
        params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "UpdateLead", params, callback);
    };

    api.reassignLead = function (idLead, formData, callback) {
        params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "ReassignLead", params, callback);
    };

    api.addLeadActivity = function (idLead, idAgent, formData, callback) {

        params = $.extend({}, { "idlead": idLead, "idagent": idAgent }, formData);
        apiRequest("/ajax/leads.aspx", "AddLeadActivity", params, callback);
    };

    function apiRequest(url, action, params, callback) {
        // Add UI Loading Logic -- e.g. Add Spinning
        $.ajax({
            url: host + url,
            method: "POST",
            dataType: "json",
            data: {
                "action": action,
                "params": JSON.stringify(params),
                "token": accessToken
            }
        }).success(function (result) {
            if (result.token && isMobile) {
                accessToken = result.token;
            }
            callback(result);
        }).complete(function () {
            // Add UI Unloading Logic - e.g. Remove Spinning
        });
    };

    return api;
});
