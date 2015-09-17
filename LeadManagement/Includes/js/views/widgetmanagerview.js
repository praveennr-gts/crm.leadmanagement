define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            //http://jsfiddle.net/juddlyon/Q2TYv/10/
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                me.render(options);
            });
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {

        },

        renderMobile: function (options) {
            //TODO
        },

        renderBrowser: function (options) {
            var $el = this.$el;


            api.getCustomWidgets({}, function (result) {
                var widgets = result.Data.widgets;
                api.setViewCache("widgets", widgets);

                var data = $.extend({}, options, { widgets: widgets });
                console.log(widgets);
                $el.html(UIManager.getTemplate({ template: "widgetmanager", data: data }));

            });

            UIManager.formatView(this);
            $("body").on('click', '.btn', function () {
                var configs = [];

                var widgetConfig = api.getViewCache("widgets").filter(function (w) {
                    return w.IdWidget == api.getViewCache("idWidget");
                });

                //var defaults = widgetConfig.DefaultSettings;

                var defaults = [
                    { type: "video", "url": "", section: "Video player for company message", position:"left" },
                    {
                        type: "banner",
                        section: "Rotating banner",
                        position:"center",
                        links: [
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" }
                        ]
                    },
                    {
                        type: "banner",
                        section: "Training registration link",
                        position:"right",
                        links: [
                            { imageUrl: "", url: "" },
                            { imageUrl: "", url: "" }
                        ]
                    }];

                var videoSection = defaults.filter(function (s) {
                    return s.type == "video";
                });


                $("#widgetConfig").find(".video").each(function () {
                    var section = $.extend({}, videoSection[0], $(this).serializeObjectById());
                    configs.push(section);
                });

                $("#widgetConfig").find(".banner").each(function () {
                    var bannerSection = defaults.filter(function (s) {
                        return s.type == "banner";
                    });
                    var links = [];

                    $(this).find(".control").each(function () {
                        var link = $(this).serializeObjectById();
                        links.push(link);
                    });
                    var section =  $.extend({}, bannerSection[0], {links:links}); 
                    configs.push(section);
                });

                console.log(JSON.stringify(configs));
            });

            $("body").on('change', '.uploader', function (e) {
                console.log($(this).val());
                var imageUrl = $(this).val();
                $(this).parent().find("input[type='hidden']").val(imageUrl);
            });
            $("body").on('click', '.widget-name', function () {
                if ($(this).hasClass("active")) return false;
                else {
                    var idwidget = $(this).children().data("value");
                    $("#widgetList").find("li").removeClass("active");
                    $("#widgetConfig > div").remove();

                    if (idwidget !== 0) {
                        api.setViewCache("idWidget", idwidget);

                        var widgetConfig = api.getViewCache("widgets").filter(function (w) {
                            return w.IdWidget == idwidget;
                        });
                        $(this).addClass("active");

                        var form = $("#widgetConfig");
                        var widget = $.extend({}, options, { widget: widgetConfig });

                        //this will move to db...
                        //var defaults = widget.DefaultSettings;
                        //var configurationsSettings = widget.ConfigurationSEttings;

                        var configurationsSettings =[{"type":"video","url":"https://www.youtube.com/embed/1rtE4jLGG8Q","section":"Video player for company message","position":"left"},{"type":"banner","section":"Rotating banner","position":"center","links":[{"imageUrl":"C:\\fakepath\\crm-logo.png","url":"gabriels.net"},{"imageUrl":"","url":""},{"imageUrl":"","url":""},{"imageUrl":"","url":""},{"imageUrl":"","url":""}]},{"type":"banner","section":"Rotating banner","position":"center","links":[{"imageUrl":"C:\\fakepath\\xcellerate.png","url":"google.com"},{"imageUrl":"","url":""}]}];
                        var defaults = [
                        { type: "video", "url": "", section: "Video player for company message", position: "left" },
                        {
                            type: "banner",
                            section: "Rotating banner",
                            position: "center",
                            links: [
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" }
                            ]
                        },
                        {
                            type: "banner",
                            section: "Training registration link",
                            position: "right",
                            links: [
                                { imageUrl: "", url: "" },
                                { imageUrl: "", url: "" }
                            ]
                        }];
                        var settings = $.extend({}, defaults, configurationsSettings);
                        $.each(settings, function (ind, section) {

                            var template = "#tpl_" + section.type;
                            form.append(Mustache.render($(template).html(), section)).find(".uniform").uniform();

                        });
                        form.after("<button class='btn btn-blue'>Save Configuration</button>");


                    } else {
                        $("#widgetConfig").html("");
                        api.setViewCache("idWidget", null);
                    }

                }
            });


        }

    });
});
