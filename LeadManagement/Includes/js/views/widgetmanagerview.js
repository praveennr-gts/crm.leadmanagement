define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone", "ckeditor-jquery"], function (Mustache, UIManager, AddonManager, api, mobile, config) {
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
        generateImage: function (val, file) {
            var showHideUploader = $.proxy(this.showHideUploader, this);
            //first lets try to upload the file data 
            //if uploaded successfully lets then display it...
            //corresponding hidden control is 
            var container = $(val).parent();
            console.log(container.parent());
            var xmlHttpRequest = new XMLHttpRequest();
            xmlHttpRequest.onreadystatechange = function (e) {
                console.log(e);
                //we cant access status or most of the xmlHttpRequest data...
                if (xmlHttpRequest.readyState == 4 && xmlHttpRequest.status == 200) {
                    try {
                        var message = JSON.parse(xmlHttpRequest.responseText);
                        if (message.status) {
                            Growl.success({ title: message.title, text: message.text });
                            container.parent().find(".image-details").last().find("input[type='hidden']").val(message.url);
                            console.log(message.url);
                            container.find("input[type='file']").remove();
                            container.append('<input type="file" class="uploader"/>');
                        }
                        else {
                            console.log(message.error);
                            Growl.error({ title: message.title, text: message.text });
                        }

                    } catch (ex) {
                        console.log("ex");
                    }

                }
            };
            //TODO: this was used in upload pocket listing photos but can be reused here - maybe lets change the name say uploadMediaFile
            //TODO: or something more generic
            var uploadListingUrl = api.getViewCache("ServiceUrl") + "/uploadmedia";
            xmlHttpRequest.open("POST", uploadListingUrl, true);
            var dashes = '--';
            var boundary = 'crmlisting';
            var crlf = '\r\n';
            if (file.getAsBinary) { // Firefox
                var uploadeddata = dashes + boundary + crlf +
                            "Content-Disposition: form-data;" +
                            "name=\"" + settings.name + "\";" +
                            "filename=\"" + unescape(encodeURIComponent(file.name)) + "\"" + crlf +
                            "Content-Type: application/octet-stream" + crlf + crlf +
                            file.getAsBinary() + crlf + dashes + boundary + dashes;

                xmlHttpRequest.setRequestHeader("Content-Type", "multipart/form-data;boundary=" + boundary);
                xmlHttpRequest.sendAsBinary(uploadeddata);

            } else if (window.FormData) { // Chrome

                var formData = new FormData();
                formData.append("file", file);
                xmlHttpRequest.send(formData);
            }

            var reader = new FileReader();
            reader.onload = function (val) {
                console.log("reader on load...");
                html = Mustache.render($("#tpl_section").html(), {
                    url: val.target.result
                });
                container.parent().find(".last").before(html);
                showHideUploader();
            };

            reader.readAsDataURL(file);
            return false;
        },

        renderBrowser: function (options) {
            var generateImage = $.proxy(this.generateImage, this);
            var showHideUploader = $.proxy(this.showHideUploader, this);

            var $el = this.$el;
            api.getCustomWidgets({}, function (result) {
                var widgets = result.Data.widgets;
                api.setViewCache("widgets", widgets);
                api.setViewCache("ServiceUrl", result.Data.ServiceUrl);
                var data = $.extend({}, options, { widgets: widgets });
                //console.log(widgets);
                $el.html(UIManager.getTemplate({ template: "widgetmanager", data: data }));
            });

            UIManager.formatView(this);

            $("body").on('click', '.icon-remove-sign', function (e) {
                $(this).parent().parent().remove();
                showHideUploader();
            });

            $("body").on("click", "button.edit", function (e) {
                var ele = null;
                var dataid = '';
                console.log($(e.currentTarget).hasClass("tab"));
                if ($(e.currentTarget).hasClass("tab")) {
                    //get content of the current tab
                    ele = $(".tab-pane.active");
                    dataid = $(".tab-pane.active").attr("data-id");
                } else if ($(e.currentTarget).hasClass("message")) {
                    //get content of the company message
                    ele = $(".htmlcontainer");
                    dataid = "html";
                }
                var content = ele.html();
                var modal = UIManager.loadModal('modal-edit-content',
                    {},
                    {},
                    function () {
                        var newContent = CKEDITOR.instances["textarea-edit"].getData();
                        ele.html(newContent);
                        $('[data-id="' + dataid + '"]').val(newContent);
                        modal.modal("hide");
                    }, true);

                var myEditor = CKEDITOR.replace("textarea-edit", {
                    customConfig: '../ckeditor/config_simple_source-mode.js'
                });
                myEditor.setData(content);
                //CKEDITOR.instances["textarea-edit"].getCommand('Source').Execute();           
                myEditor.updateElement();
                modal.modal("show");
                return false;
            });
            $("body").on('click', '.save', function () {
                var configs = [];
                var defaults = [];
                try {
                    defaults = JSON.parse(api.getViewCache("widget").DefaultConfiguration).sections || [];
                }
                catch (ex) {
                    //console.log(ex);
                }
                var idwidget = api.getViewCache("widget").IdCustomWidget;

                var videoSection = defaults.filter(function (s) {
                    return s.type == "video";
                });

                var tabsSection = defaults.filter(function (s) {
                    return s.type == "tabs";
                });

                var htmlSection = defaults.filter(function (s) {
                    return s.type == "html";
                });

                $("#widgetConfig").find(".html").each(function () {
                    var section = $.extend({}, htmlSection[0], $(this).serializeObjectById());
                    configs.push(section);
                });

                $("#widgetConfig").find(".video").each(function () {
                    var section = $.extend({}, videoSection[0], $(this).serializeObjectById());
                    configs.push(section);
                });

                $("#widgetConfig").find(".banner").each(function (ind, ele) {
                    var position = $(ele).data("position");
                    var bannerSection = defaults.filter(function (s) {
                        return (s.type == "banner" &&
                               s.position == position);
                    });

                    var links = [];

                    $(this).find(".control").each(function () {
                        var link = $(this).serializeObjectById();
                        links.push(link);
                    });
                    var section = $.extend({}, bannerSection[0], { links: links });
                    configs.push(section);
                });

                $("#widgetConfig").find(".tabs").each(function (ind, ele) {
                    var tabs = [];
                    $(this).find("[type='hidden']").each(function (i, t) {
                        var tab = $.extend({}, tabsSection[0].tabs[i], { content: $(this).val() });
                        tabs.push(tab);
                    });
                    var section = $.extend({}, tabsSection[0], { tabs: tabs });
                    configs.push(section);
                });
                var sections = { "sections": configs };
                console.log(JSON.stringify(sections));

                api.updateCustomWidgetConfigurationById({ IdCustomWidget: idwidget, WidgetConfiguration: JSON.stringify(sections) }, function (result) {
                    if (result.Status) {
                        Growl.success({ title: "Success", text: "Success updating widget configuration" });
                    } else {
                        Growl.error({ title: "Error", text: "Error updating widget configuration" });
                    }
                });

            });


            $("body").on('change', '.uploader', function (e) {
                var file = this.files[0];
                generateImage(this, file);
            });
            $("body").on('click', '.widget-name', function (e) {

                var idwidget = $(this).children().data("value");
                var widgets = api.getViewCache("widgets");
                var found = widgets.filter(function (ele) {
                    return ele.IdCustomWidget == idwidget;
                });
                if (found.length > 0) {
                    var widget = found[0];
                    api.setViewCache("widget", widget);
                    $("#widgetList").find("li").removeClass("active");
                    $("#widgetConfig > div").remove();
                    //console.log(widget.WidgetConfiguration);

                    var widgetConfig = [];
                    var defaultConfig = [];
                    try {
                        widgetConfig = JSON.parse(widget.WidgetConfiguration).sections || [];
                    } catch (ex) {
                        console.log(ex);
                    }

                    try {
                        defaultConfig = JSON.parse(widget.DefaultConfiguration).sections || [];
                    } catch (ex) {
                        console.log(ex);
                    }

                    var bannersDefaultSettings = defaultConfig.filter(function (s) {
                        return s.type == "banner";
                    });

                    $.each(bannersDefaultSettings, function (ind, ele) {
                        var widgetBanner = widgetConfig.filter(function (w) {
                            return w.position == ele.position && w.type == "banner";
                        });
                        if (widgetBanner.length > 0) {
                            var banner = widgetBanner[0];
                            banner["maxCount"] = ele.links.length;
                        }
                    });

                                           
                    var settings = $.extend({}, defaultConfig, widgetConfig);



                    var form = $("#widgetConfig");
                    $.each(settings, function (ind, section) {

                        var template = "#tpl_" + section.type;
                        form.append(Mustache.render($(template).html(), section)).find(".uniform").uniform();

                    });
                    showHideUploader();
                    if ($(".save-wrapper").length == 0) {
                        form.after("<div class='save-wrapper'><button class='btn btn-blue save'>Save Configuration</button></div>");
                    }

                } else {
                    $("#widgetConfig").html("");
                    api.setViewCache("widget", null);
                }


            });


        },
        showHideUploader: function () {
            var form = $("#widgetConfig");
            $.each(form.find(".banner > ul"), function (ind, ele) {
                var imageCount = $(ele).find(".image-details").length;
                var maxImageCount = $(ele).data("maxcount")
                if (imageCount < maxImageCount) {
                    $(ele).find("li.last").show();
                } else {
                    $(ele).find("li.last").hide();
                }
            });
        }


    });
});
