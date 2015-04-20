define(["uimanager", "api", "mobile", "config", "modals/team-manager", "backbone"], function (UIManager, api, mobile, config, teamManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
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
            "keyup .js-search-team": "searchTeam"
        },

        renderMobile: function (options) {
            //we will not have mobile section for deal manager 
        },
        getTeams: function () {
            var el = this.$el;
            api.getTeams(function (response) {
                if (response.Status) {
                    var result = response.Data.teams;
                    el.html(UIManager.getTemplate({
                        template: "teammanager",
                        data: {
                            "teams": result
                        }
                    }));

                    UIManager.formatView(this);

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
            console.log(id + "--" + name);
            teamManager.showEditTeamEditor(id, name, getTeams);
        },
        searchTeam: function (e){
            var text = $(e.target).val().toLowerCase();
            var teams = $(".js-team");
            var noResult = $(".js-no-result");
            if (text == '') { 
                teams.show() 
            } else {
                teams.each(function(){
                    var match = $(this).find('h6').text().toLowerCase();
                    match.indexOf(text) !== -1 ? $(this).show() : $(this).hide();
                });
            };
            teams.filter(":visible").length === 0 ? noResult.show() : noResult.hide();
        }
    });
});