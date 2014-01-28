$.fn.serializeObject = function () {
    var o = {};
    var a = this.serializeArray();
    $.each(a, function () {
        if (o[this.name] !== undefined) {
            if (!o[this.name].push) {
                o[this.name] = [o[this.name]];
            }
            o[this.name].push(this.value || '');
        } else {
            o[this.name] = this.value || '';
        }
    });
    return o;
};

$.fn.deserializeJSON = function (json) {
    for (var key in json) {
        var o = this.find("[name='" + key + "']");
        if (o) o.val(json[key]);
    }
};

//Extention to get url parameters



//Loads mustache template via ajax -- Brian / Yan
(function ($) {
    var mustache_templates = {};

    $.fn.getTemplateAjax = function (params) {
        options = $.extend({}, $.fn.getTemplateAjax.dafaults, params);

        var template = mustache_templates[params.template];

        if (!template) {
            $.ajax({
                url: options.path + params.template + options.extension,
                dataType: "text",
                async: false,
                success: function (data) {
                    mustache_templates[params.template] = template = data;
                }
            });
        }

        return Mustache.render(template, params.data);
    };

    $.fn.getTemplateAjax.dafaults = {
        path: "/includes/templates/",
        extension: ".tpl",
        callback: $.noop
    };

} (jQuery));


/*!
* jQuery Cookie Plugin v1.4.0
* https://github.com/carhartl/jquery-cookie
*
* Copyright 2013 Klaus Hartl
* Released under the MIT license
*/
(function (factory) {
    if (typeof define === 'function' && define.amd) {
        // AMD. Register as anonymous module.
        define(['jquery'], factory);
    } else {
        // Browser globals.
        factory(jQuery);
    }
} (function ($) {

    var pluses = /\+/g;

    function encode(s) {
        return config.raw ? s : encodeURIComponent(s);
    }

    function decode(s) {
        return config.raw ? s : decodeURIComponent(s);
    }

    function stringifyCookieValue(value) {
        return encode(config.json ? JSON.stringify(value) : String(value));
    }

    function parseCookieValue(s) {
        if (s.indexOf('"') === 0) {
            // This is a quoted cookie as according to RFC2068, unescape...
            s = s.slice(1, -1).replace(/\\"/g, '"').replace(/\\\\/g, '\\');
        }

        try {
            // Replace server-side written pluses with spaces.
            // If we can't decode the cookie, ignore it, it's unusable.
            // If we can't parse the cookie, ignore it, it's unusable.
            s = decodeURIComponent(s.replace(pluses, ' '));
            return config.json ? JSON.parse(s) : s;
        } catch (e) { }
    }

    function read(s, converter) {
        var value = config.raw ? s : parseCookieValue(s);
        return $.isFunction(converter) ? converter(value) : value;
    }

    var config = $.cookie = function (key, value, options) {

        // Write

        if (value !== undefined && !$.isFunction(value)) {
            options = $.extend({}, config.defaults, options);

            if (typeof options.expires === 'number') {
                var days = options.expires, t = options.expires = new Date();
                t.setTime(+t + days * 864e+5);
            }

            return (document.cookie = [
				encode(key), '=', stringifyCookieValue(value),
				options.expires ? '; expires=' + options.expires.toUTCString() : '', // use expires attribute, max-age is not supported by IE
				options.path ? '; path=' + options.path : '',
				options.domain ? '; domain=' + options.domain : '',
				options.secure ? '; secure' : ''
			].join(''));
        }

        // Read

        var result = key ? undefined : {};

        // To prevent the for loop in the first place assign an empty array
        // in case there are no cookies at all. Also prevents odd result when
        // calling $.cookie().
        var cookies = document.cookie ? document.cookie.split('; ') : [];

        for (var i = 0, l = cookies.length; i < l; i++) {
            var parts = cookies[i].split('=');
            var name = decode(parts.shift());
            var cookie = parts.join('=');

            if (key && key === name) {
                // If second argument (value) is a function it's a converter...
                result = read(cookie, value);
                break;
            }

            // Prevent storing a cookie that we couldn't decode.
            if (!key && (cookie = read(cookie)) !== undefined) {
                result[name] = cookie;
            }
        }

        return result;
    };

    config.defaults = {};

    $.removeCookie = function (key, options) {
        if ($.cookie(key) === undefined) {
            return false;
        }

        // Must not alter options, thus extending a fresh object...
        $.cookie(key, '', $.extend({}, options, { expires: -1 }));
        return !$.cookie(key);
    };

}));

$.fn.dataTableExt.oApi.fnReloadAjax = function (oSettings, sNewSource, fnCallback, bStandingRedraw) {
    // DataTables 1.10 compatibility - if 1.10 then versionCheck exists.
    // 1.10s API has ajax reloading built in, so we use those abilities
    // directly.
    if ($.fn.dataTable.versionCheck) {
        var api = new $.fn.dataTable.Api(oSettings);

        if (sNewSource) {
            api.ajax.url(sNewSource).load(fnCallback, !bStandingRedraw);
        }
        else {
            api.ajax.reload(fnCallback, !bStandingRedraw);
        }
        return;
    }

    if (sNewSource !== undefined && sNewSource !== null) {
        oSettings.sAjaxSource = sNewSource;
    }

    // Server-side processing should just call fnDraw
    if (oSettings.oFeatures.bServerSide) {
        this.fnDraw();
        return;
    }

    this.oApi._fnProcessingDisplay(oSettings, true);
    var that = this;
    var iStart = oSettings._iDisplayStart;
    var aData = [];

    this.oApi._fnServerParams(oSettings, aData);

    oSettings.fnServerData.call(oSettings.oInstance, oSettings.sAjaxSource, aData, function (json) {
        /* Clear the old information from the table */
        that.oApi._fnClearTable(oSettings);

        /* Got the data - add it to the table */
        var aData = (oSettings.sAjaxDataProp !== "") ?
        that.oApi._fnGetObjectDataFn(oSettings.sAjaxDataProp)(json) : json;

        for (var i = 0; i < aData.length; i++) {
            that.oApi._fnAddData(oSettings, aData[i]);
        }

        oSettings.aiDisplay = oSettings.aiDisplayMaster.slice();

        that.fnDraw();

        if (bStandingRedraw === true) {
            oSettings._iDisplayStart = iStart;
            that.oApi._fnCalculateEnd(oSettings);
            that.fnDraw(false);
        }

        that.oApi._fnProcessingDisplay(oSettings, false);

        /* Callback user function - for event handlers etc */
        if (typeof fnCallback == 'function' && fnCallback !== null) {
            fnCallback(oSettings);
        }
    }, oSettings);
};


var ModalManager = {
    modals: {},

    // Load existing modals
    getModal: function (name, defaults, callback) {
        //remove all event listener on .btn-once -- for reusable modal only.
        
        var modal = this.modals[name];
        if (modal) {
            modal.find(".btn-once").off();
            this.setupModal(modal, defaults, callback);
        }

        return modal;
    },

    // Load modal from template
    loadModal: function (name, context, defaults, callback) {
        var modalHtml = $.fn.getTemplateAjax({ template: name, data: context, path: "/includes/modals/"});
        var modal = $(modalHtml);

        if (name in this.modals)
            this.modals[name].remove();

        this.modals[name] = modal;
        $("body").append(modal);

        modal.find(".chzn-select").select2();
        modal.find(".uniform").uniform();

        this.setupModal(modal, defaults, callback);

        return modal;
    },

    setupModal: function (modal, defaults, callback) {

        if (defaults) {
            modal.deserializeJSON(defaults);
            modal.find(".chzn-select").trigger("change");
            $.uniform.update();
        }

        if (callback) {
            var form = modal.find("form:first");

            modal.off(".modalManager");

            modal.on("click.modalManager", "input,textarea", function () {
                $(this).validationEngine('hide');
            });

            modal.on("click.modalManager", ".btn-submit", function () {
                if (form.validationEngine("validate")) {
                    var data = form.serializeObject();

                    callback(data, function(result)
                    {
                        if (result.Status)
                            Growl.success({ title: "Success", text: modal.data("title") + " succeeded" });
                        else
                            Growl.error({ title: "Error", text: modal.data("title") + " failed. Please retry." });

                        modal.modal('hide');
                    });
                }
            });
        }
    },
};

/**
* Copyright (c) 2010 Conrad Irwin <conrad@rapportive.com> MIT license.
* Based loosely on original: Copyright (c) 2008 mkmanning MIT license.
* https://github.com/rapportive-oss/jquery-parsequery/blob/master/jquery.parsequery.js
* Parses CGI query strings into javascript objects.
*
**/
(function ($) {
    $.parseQuery = function (options) {

        var config = { query: window.location.search || "" },
            params = {};

        if (typeof options === 'string') {
            options = { query: options };
        }
        $.extend(config, $.parseQuery, options);
        config.query = config.query.replace(/^\?/, '');

        if (config.query.length > 0) {
            $.each(config.query.split(config.separator), function (i, param) {
                var pair = param.split('='),
                    key = config.decode(pair.shift(), null).toString(),
                    value = config.decode(pair.length ? pair.join('=') : null, key);

                if (config.array_keys.test ? config.array_keys.test(key) : config.array_keys(key)) {
                    params[key] = params[key] || [];
                    params[key].push(value);
                } else {
                    params[key] = value;
                }
            });
        }
        return params;
    };
    $.parseQuery.decode = $.parseQuery.default_decode = function (string) {
        return decodeURIComponent((string || "").replace(/\+/g, ' '));
    };
    $.parseQuery.array_keys = function () {
        return false;
    };
    $.parseQuery.separator = "&";
} (jQuery));



// ********* Global Variables **********//
//ACTIVITY TYPE enumerator
var ActivityTypeEnum = {
    DEFAULT: 0,
    REASSIGNLEAD: 1 ,
    EMAILSENT: 10,
    CALLED: 20,
    ADDNOTE: 30
};

var api = new function () {
    // service url will change depending on web / mobile
    var host = "";
    var accessToken = "";
    
    this.getAccounts = function(callback) {
        apiRequest("/ajax/misc.aspx", "GetAccounts", { }, callback);
    };
    this.logoutUser = function(callback) {
        apiRequest("/ajax/auth.aspx", "Logout", { }, callback);
    };
    this.loginUser = function(formData, callback) {
        apiRequest("/ajax/auth.aspx", "Login", formData, callback);
    };

    this.getLeads = function(callback)
    {
        apiRequest("/ajax/leads.aspx", "ViewAll", { }, callback);
    };

    this.getListings = function(callback)
    {
        apiRequest("/ajax/listings.aspx", "ViewAll", {}, callback);
    }

    this.getLeadDetail = function (idLead, callback) {
        apiRequest("/ajax/leads.aspx", "Detail", { "idlead": idLead }, callback);
    };

    this.getAgents = function(callback) {
        apiRequest("/ajax/user.aspx", "ViewAll",{}, callback);
    };
    
    this.getLeadMessage = function (callback) {
        apiRequest("/ajax/stats.aspx", "GetLeadMessage", {}, callback);
    };

    this.getLeadCount = function(callback) {
         apiRequest("/ajax/stats.aspx", "GetLeadCount", {}, callback);
    };
    
     this.createLead = function (formData, callback) {
        apiRequest("/ajax/leads.aspx", "CreateLead", formData, callback);
    };

    this.updateLead = function (idLead, formData, callback) {
        params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "UpdateLead", params, callback);
    };

    this.reassignLead = function (idLead, formData, callback) {
        params = $.extend({}, { "idlead": idLead }, formData);
        apiRequest("/ajax/leads.aspx", "ReassignLead", params, callback);
    };

    this.addLeadActivity = function(idLead, idAgent, formData, callback) {
    
        params = $.extend({}, { "idlead": idLead, "idagent":idAgent }, formData);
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
                "accessToken": accessToken
            }
        }).success(function (result) {
            callback(result);
        }).complete(function () {
            // Add UI Unloading Logic - e.g. Remove Spinning
        });
    }

    ;
}