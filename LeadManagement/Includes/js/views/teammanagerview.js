define(["uimanager", "addonmanager", "api", "mobile", "config", "modals/team-manager", "backbone"], function (UIManager, AddonManager, api, mobile, config, teamManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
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
            "click #btnAdd": "createTeam",
            "click .btn-edit": "editTeam",
            "click .btn-delete": "deleteTeam",
            "keyup .js-search-team": "searchTeam"
        },

        renderMobile: function (options) {
            //we will not have mobile section for deal manager 
        },
        getTeams: function () {
           
            var view = this;
            api.getTeams(function (response) {
                if (response.Status) {
                    var result = response.Data.teams;
                    view.$el.html(UIManager.getTemplate({
                        template: "teammanager",
                        data: {
                            "teams": result
                        }
                    }));

                    UIManager.formatView(view);

                }
            });

        },
        renderBrowser: function (options) {
            this.getTeams();
        },
        createTeam: function () {
            var getTeams = $.proxy(this.getTeams, this);
            teamManager.showAddTeamEditor(getTeams);
        },
        editTeam: function (e) {
            var id = $(e.currentTarget).data("id");
            var name = $(e.currentTarget).data("title");
            var getTeams = $.proxy(this.getTeams, this);

            teamManager.showEditTeamEditor(id, name, getTeams);
        },
        deleteTeam: function (e) {
            var id = $(e.currentTarget).data("id");
            var name = $(e.currentTarget).data("title");
            var getTeams = $.proxy(this.getTeams, this);

            teamManager.showDeleteTeamEditor(id, name, getTeams);
        },
        searchTeam: function (e) {
            var text = $(e.target).val().toLowerCase();
            var teams = $(".js-team");
            var noResult = $(".js-no-result");
            if (text == '') {
                teams.show()
            } else {
                teams.each(function () {
                    var match = $(this).find('h6').text().toLowerCase();
                    match.indexOf(text) !== -1 ? $(this).show() : $(this).hide();
                });
            };
            teams.filter(":visible").length === 0 ? noResult.show() : noResult.hide();
        }
    });
});