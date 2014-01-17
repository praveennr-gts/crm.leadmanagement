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


//Loads handlebars template via ajax -- replaced by a plugin below
//(function ($) {
//    $.fn.getTemplateAjax = function (context, path) {
//        var source;
//        var template;
//        var callback = $.proxy(function (data) {
//                source = data;
//                template = Handlebars.compile(source);
//                $(this).html(template(context));
//            }, this);

//        $.ajax({
//            url: "/includes/modal/" + path,
//            cache: true,
//            dataType: "text",
//            success: callback
//        });

//        return this;
//    }
//}(jQuery));


/**
* [loadFromTemplate jQuery plugin that loads content from Handlebars template]
* @param {Object}   params   [All options of the plugin]
* params.path = My templates folder
* params.extension = My template extension
* params.template = My template file name or string with the HTML
* params.data = JSON data location (array)
* more info https://github.com/CKGrafico/jQuery_HandlebarsJS
*/
(function ($) {
    // Objeto de templates
    var handlebars_templates = {};

    $.fn.loadFromTemplate = function (params) {

        var end = false;

        // Extend default options with custom options
        options = $.extend({}, $.fn.loadFromTemplate.dafaults, params);

        // Private methods of the plugin
        var methods = {
            // Get json data
            getData: function () {
                if (typeof options.data == "object") {
                    methods.renderData.call(this, options.data);
                } else {
                    var _this = this;
                    $.getJSON(options.data, function (data) {
                        methods.renderData.call(_this, data);
                    });
                }
            },
            // get final HTML and append to the element
            renderData: function (data) {
                var html = handlebars_templates[options.template](data);
                if (options.render_method == 'html') {
                    this.html(html).each(options.callbackPerEach);
                } else {
                    this.append(html).each(options.callbackPerEach);
                }
                methods.doCallback.call(this);
            },
            // Compile Handlebars Template
            compileTemplate: function () {
                var $template = $(options.template);
                if ($template.length) {
                    handlebars_templates[options.template] = Handlebars.compile(options.template);
                    methods.getData.call(this);
                } else {
                    var _this = this;
                    $.get(options.path + options.template + options.extension, function (results) {
                        handlebars_templates[options.template] = Handlebars.compile(results);
                        methods.getData.call(_this);
                    });
                }
            },
            doCallback: function () {
                // Do the calback if necessary
                if (!end) {
                    end = true;
                    if (options.callback) {
                        options.callback.call(this);
                    } else if (typeof params == "function") {
                        params.call(this);
                    }
                }

            }
        };
        if (typeof handlebars_templates[options.template] == "function") {
            // If the template is preloaded data compiled
            methods.getData.call(this);
        } else {
            // If the themplate isn't compiled I compile
            methods.compileTemplate.call(this);
        }
        // returns the elements we have passed to the plugin
        // it allows you to chain multiple functions and plugins together on one jQuery element.
        return this;
    };

    $.fn.loadFromTemplate.dafaults = {
        template: "template",
        data: "data.json",
        path: "/includes/modal/",
        render_method: 'append',
        extension: ".tpl",
        callback: $.noop,
        callbackPerEach: $.noop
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
