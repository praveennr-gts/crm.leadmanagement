define(["uimanager", "config", "backbone"], function (UIManager, config) {
    return Backbone.View.extend({
        el: "#pageContent",

        initialize: function (options) {
            this.render(options);
            
        },

        render: function (options) {
            // delete all modals & tooltips
            $(".modal.fade, .d3-tip, .ex-tooltip").remove();
            // remove all event handlers
            $("body").off();
            //console.log(config);
            var template = "master";
            if (options.isMobile)
                template += "_" + options.platform;
            else {
                if (options["UserDetail"])
                    options = $.extend({}, options, { "enableMessageCenter": (config.enableMessageCenter && options.UserDetail.UserType == "Broker"),
                        "enableAdminV4SSO": config.enableAdminV4SSO,
                        "AdminMode": (options.UserDetail.UserType == "Broker"),
                        "TemplateHeaderLogo": options.UserDetail.TemplateHeaderLogo,
                        "SIR":(options.UserDetail.IdAccountGroup==10)
                    });
                
                if (options["PhotoUrl"] == '')
                    options["PhotoUrl"] = "/Includes/Images/default-placeholder.png";
                else
                    //options["PhotoUrl"] = "http://imagescdn.gabriels.net/nova/imagereader.aspx?w=200&h=200&BestFit=true&imageurl=" + options["PhotoUrl"];
                    options["PhotoUrl"] = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + options["PhotoUrl"];
                   
               
                if (options["ProfileImageUrl"] == '')
                    options["ProfileImageUrl"] = "/Includes/Images/default-placeholder.png";
                else
                    options["ProfileImageUrl"] = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + options["ProfileImageUrl"];
            }
            UIManager.setRestrictedViews(options.RestrictedViews);
            this.$el.html(UIManager.getTemplate({ template: template, data: options }));
            var myview = "views/" + options.view;

            var me = this;
            var setupNavbarCompleted = false;

            require([myview], function (View) {
                var subview = new View(options);
                me.listenTo(subview, "onSubviewRenderCompleted", function () {
                    if (!setupNavbarCompleted) {
                        setupNavbarCompleted = true;
                        UIManager.setupNavbar(subview, options.view, options.id);
                        UIManager.formatNavbar();                         
                        //common functionality such as nav link customization...
                        if (options["UserDetail"]) {
                            require(["addonmanager"], function (addonmanager) {
                                //common overload functions are created under masterview in addons...
                                addonmanager.getAddon("masterview", options, function (addon) {
                                    addon.formatNavbar();
                                    
                                })
                            })
                        }
                    }
                });
            });

            UIManager.formatView(this);

            return this;
        }
    });
});