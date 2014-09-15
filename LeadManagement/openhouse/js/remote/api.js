define(['config'], function (config) {
    // service url will change depending on web / mobile
    var host = config.host;
    var isMobile = config.isMobile;
    var accessToken = "";
    var api = {};
    var userDetail = null;
    var cache = {};

    //these methods are used to cache view level variables that will be cleared when user navigates to a different view/page
    api.setViewCache = function (key, value) {
        cache[key] = value;
    };
    api.resetViewCache = function () {
        cache = {};
    };
    api.getViewCache = function (key) {
        return cache[key];
    };

    api.getOpenHouseListings = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "GetOpenHouseListings", params, callback);
    };
    
    api.createOpenHouseLead = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateOpenHouseLead", formData, callback);
    };

    api.createOpenHouseLeadListings = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateOpenHouseLeadListings", formData, callback);
    };
    
    api.saveData = function (k, v) {
        v = JSON.stringify(v);
        if (v)
            if (localStorage)
                localStorage.setItem(k, v);
            else
                $.cookie(k, v);
        else
            if (localStorage)
                localStorage.removeItem(k);
            else
                $.removeCookie(k);
    };

    api.loadData = function (k) {
        return JSON.parse(localStorage.getItem(k)) || JSON.parse($.cookie(k) || 'null');
    };

    api.getUserToken = function () {

    };
    api.getUserName = function () {
        return (userDetail) ? userDetail.Name : null;
    };

    api.getUserType = function () {
        return (userDetail) ? userDetail.UserType : null;
    };

    api.getUserDetail = function (callback) {
        if (isMobile && userDetail)
            callback();
        else {
            apiRequest("/ajax/user.aspx", "Detail", {}, function (result) {
                userDetail = result;
                callback(result);
            });
        }
    };

    api.setUserDetail = function (data) {
        userDetail = data;
    };
    api.updateProfile = function (formData, callback) {
        apiRequest("/ajax/user.aspx", "UpdateProfile", formData, function (result) {
            if (result.success) {
                //QUESTION
                //api.saveData("authData", formData);
                userDetail = result.Data;
            }
            callback(result);
        });
    };

    api.getAccounts = function (hostname, callback) {
        var params = $.extend({}, { "hostname": hostname });
        apiRequest("/ajax/misc.aspx", "GetAccounts", params, callback);
    };


    api.persistLogin = function () {
        return ((api.loadData("persistLogin") == 1) && (isMobile)) ? api.loadData('authData') : null;
    };

    api.signUp = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "Signup", formData, function (result) {
            //saving whatever we have on signup form (user name, user last name and email so
            //when redirected back to login page we will fill in the email 
            if (result.success) {
                api.saveData("authData", formData);
            }
            callback(result);
        });
    };

    api.forgotPassword = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "ForgotPassword", formData, callback);
    };

    api.logoutUser = function (callback) {
        accessToken = "";
        userDetail = null;
        apiRequest("/ajax/auth.aspx", "Logout", {}, callback);

        if (isMobile) api.saveData("persistLogin", 0);
    };

    api.loginUser = function (formData, callback) {
        apiRequest("/ajax/auth.aspx", "Login", formData, function (result) {
            if (isMobile) {
                api.saveData("persistLogin", result.success ? 1 : 0);
                accessToken = result.success ? result.token : "";
            }

            if ((result.success) && (formData.saveData || isMobile)) api.saveData("authData", formData);

            callback(result);
        });
    };
   
   
    api.sendFeedback = function (comments, filedata, callback) {
        apiUpload({ "comments": comments, type: "feedback" }, filedata, callback);
    };
    
    api.getContacts = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "ViewAll", params, callback);
    };
    api.getContactGroups = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "ViewAllGroups", params, callback);
    };
    api.moveContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "MoveContactGroup", params, callback);
    };
    api.addContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "AddContactGroup", params, callback);
    };
    api.addContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "AddContact", params, callback);
    };
    api.getContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "Detail", params, callback);
    };
    api.updateContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "UpdateContact", params, callback);
    };
    api.deleteContactGroup = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "DeleteContactGroup", params, callback);
    };
    api.deleteContact = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/contacts.aspx", "DeleteContact", params, callback);
    };
   
    api.getCampaignEmails = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/campaigns.aspx", "GetCampaignEmails", params, callback);
    };
    api.getLeads = function (formData, callback) {
        var params = $.extend({ "mode": 1 }, formData);
        apiRequest("/ajax/leads.aspx", "ViewAll", params, callback);
    };
    
    api.getListings = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "ViewAll", params, callback);
    };
    api.getListing = function (formData, callback) {
        var params = $.extend({}, formData);
        apiRequest("/ajax/listings.aspx", "Detail", params, callback);
    };

    api.getAgents = function (callback) {
        //apiRequest("/ajax/user.aspx", "ViewAll", { }, callback);
        if (!cache.Agents) {
            apiRequest("/ajax/user.aspx", "ViewAll", {}, function (result) {
                cache.Agents = result;
                //console.log("loading agents from the server first time...");
                callback(result);

            });
        } else {
            callback(cache.Agents);
        }
    };
    
    api.getLeadStatus = function (mode) {
        mode = mode || 1;
        //1 - lead status
        //2 - customer status
        if (!cache.LeadStatusLookup) {
            apiRequest("/ajax/stats.aspx", "GetLeadStatus", {}, function (result) {
                cache.LeadStatusLookup = result.filter(function (status) {
                    return status.Value < 1000;
                });
                cache.CustomerStatusLookup = result.filter(function (status) {
                    return status.Value >= 1000;
                });
            }, true);
        }
        return mode == 1 ? cache.LeadStatusLookup : cache.CustomerStatusLookup;
    };
    api.getLeadType = function () {
        if (!cache.LeadTypeLookup) {
            apiRequest("/ajax/stats.aspx", "GetLeadType", {}, function (result) {
                cache.LeadTypeLookup = result;
            }, true);
        }
        return cache.LeadTypeLookup;
    };

    api.createLead = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateLead", formData, callback);
    };
    
    api.getSearchFilters = function (callback, spinnerTarget, spinnerEle) {
        apiRequest("/ajax/listings.aspx", "GetSearchFilters", {}, callback, false, spinnerTarget, spinnerEle);
    };
    
    api.logCall = function (idLead, idAgent, callback) {

        var comments = "";

        if (api.getUserType() == "Agent") {
            comments = api.getUserName() + " called from mobile";
        } else {
            comments = " called from mobile";
        }

        api.addLeadActivity(idLead, idAgent, { comments: comments, activitytype: ActivityTypeEnum.CALLED }, callback);

    };
    function apiUpload(params, filedata, callback) {
        $.ajax({
            url: 'UploadHandler.ashx?' + $.param(params),
            type: 'POST',
            data: filedata,
            dataType: 'json',
            processData: false,
            contentType: false,
            success: function (response) {
                callback(response);
            }
        }).error(function (err, ajaxOptions, thrownError) {
            //file upload error handler
        });
    }

    function apiRequest(url, action, params, callback, sync, spinnerTarget, spinnerEl) {
        // Add UI Loading Logic -- e.g. Add Spinning
        if (spinnerTarget && spinnerEl) {
            spinnerTarget.append(spinnerEl);
        }
        $.ajax({
            async: (sync) ? false : true,
            url: host + url,
            method: "POST",
            dataType: "json",
            data: {
                "token": accessToken,
                "action": action,
                "params": JSON.stringify(params)
            }
        }).success(function (result) {
            callback(result);
        }).error(function (err, ajaxOptions, thrownError) {
            if (isMobile && err.status == 503) {
                //unauthorized user - the authentication failed
                api.loginUser(api.loadData("authData"), function (result) {
                    if (result.success) {
                        //then try to call one more time the current request
                        apiRequest(url, action, params, callback);
                    }
                });
            }
            else if (err.status == 503 && action == "ViewAllNotifications") {
                clearInterval(cache["refreshId"]);
            }
        }).complete(function () {
            // Add UI Unloading Logic - e.g. Remove Spinning

            if (spinnerTarget && spinnerEl) {
                spinnerTarget.find(spinnerEl).remove();
            }


        });
    }

    return api;
});