define(["mustache", "uimanager", "addonmanager", "config", "api", "modals/upload-manager", "modals/generate-template", "backbone", "templateStudio"], function (Mustache, UIManager, AddonManager, config, api,  publicUpload, generateTemplate) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("referer", "thememanager/" + options["id"]);
                var page = "";
                switch(options["id"]){
                    case "company_themes":
                        page="company";
                        break;
                    case "xcelerate_library":
                        page="xcelerate";
                        break;
                    default:
                        page="company";
                        break;
                }
                api.setViewCache("page", page);
                api.setViewCache("upload", new publicUpload({ IdFileType: FileTypeEnum.MEDIA }));
                me.render(options);
            });
            api.setViewCache("IdWebsite", null);
        },

        render: function (options) {
            options.isMobile ? this.renderMobile(options) : this.renderBrowser(options);
            return this;
        },

        events: {
            "click #toolBar #btnAdd": "addTemplate",
            "click .btn-edit-template": "editTemplate",
            "click #groupAdd": "processTemplateGroup",
            "change .icheck": "inputCheck",
            "click .js-move-to": "moveGroup",
            "click .btn-clone-template": "cloneTemplate",
            //"click .btn-template-detail, .btn-edit-template": "navigateToDetail",
            "click .btn-template-detail": "navigateToDetail",
            "click #btn_drip": "dripEmailWizard",
            "keyup .search-temp": "searchTemplate",
            "keyup  .js-search-themes": "searchThemes",
            "click  .js-select-theme": "selectTheme"
            //"click #btn_associate": "setAssociation"
        },

       renderBrowser: function (options) {
            var me = this;
            var el = this.$el;
            el.html(UIManager.getTemplate({
                "template": "thememanager"
            }));
            var initGroups = $.proxy(this.initGroups, this);

            UIManager.formatView(this);
            api.setViewCache("IdWebsite", options.UserDetail.IdWebsite);
            
            api.getThemes({ Section: api.getViewCache("page") }, function (response) {
                
                var themes = response.Data.themes;
                var temp = themes.map(function (t) {
                    return t.themeGroup||'';
                });
                
                var groups = [];
                $.each(temp, function (ind, ele) {
                    if (groups.indexOf(ele) == -1 && ele!='' ) {
                        groups.push(ele);
                    }
                });
                api.setViewCache("themeGroups", groups);
                initGroups();               

                $(".js-themes-placeholder").replaceWith(Mustache.render($('.js-theme-thumbnail').html(), { "themes": themes }));
                api.setViewCache("themes", themes);

                api.getViewCache("addon").setDefaultThemeGroup(api.getViewCache("page"));
            });    
            
            api.getAgentContactInfo({}, function (response) {
                if (response.Status) {
                    api.setViewCache('agentData', response.Data.agentContactInfo);
                }
            });
            
        },

        renderMobile: function (options) {
            //TODO
        },

       

       
        selectTheme: function (e) {
            var params = {
                'id': $(e.currentTarget).data('id'),
                'name': e.currentTarget.name + " - " + getShortDateString(new Date())
            };
            generateTemplate.render(api.getViewCache("IdWebsite"), "company", params);
        },

        searchThemes: function (e) {
            var name = $(".js-search-themes").val().toLowerCase();           
            var group = $(".js-filter-group").find(".icon-check").parent().data("status");
            console.log(group);
                $(".js-theme").each(function () {
                    var id = $(this).data("id");
                    var themeGroup = $(this).data("themegroup");
                    (group == "" || themeGroup.indexOf(group) !== -1 ) ? $(this).show() : $(this).hide();                            

                });       
            
                
                $(".js-theme:visible").each(function () {
                    var themename = $(this).data("name").toLowerCase();
                    (name=="" || themename.indexOf(name) !== -1) ? $(this).show() : $(this).hide();
                });
            
                $(".js-theme:visible").length === 0 ? $(".js-no-result").show() : $(".js-no-result").hide();
            
            
        },

        

        initGroups: function () {
            var searchThemes = $.proxy(this.searchThemes, this);
            var data = api.getViewCache("themeGroups"),
                groupItems = '',
                moveToItems = '';

            if (data !== undefined) {
                $(".js-remove-groups").empty();

                $.each(data, function (ind, ele) {
                    groupItems += '<li><a data-statusdisplay= "' + ele + '" data-status="' + ele + '"><i class="icon-check-empty"></i>' + ele + '</a></li>';
                    
                });

                groupItems += '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li>';

                //adding list items for "Group"
                $(".js-templates-group").append(groupItems);
                
                $(".js-filter-group").on('click.filterGroup', 'li', function () {
                    console.log("in the event");
                    var themeGroups = $(".js-filter-group");
                    var title = $.trim(themeGroups.find(".title").text());
                    var status = $(this).find("a").data("status");
                    var statusDisplay = $(this).find("a").data("statusdisplay");

                    if (statusDisplay !== title) {
                        themeGroups.find(".title").text(statusDisplay).show();
                        themeGroups.find(".icon-group").hide();
                        themeGroups.find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                        if (status === "") {
                            themeGroups.find(".title").text("All");
                        }
                    };

                   searchThemes();
                });            
                

                
               

            }
        }

    });
});