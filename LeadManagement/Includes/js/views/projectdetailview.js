
define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-manager", "modals/project-manager", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, fileUpload, projectManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("idTask", options["id"]);               
                me.render(options);
            });

        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "projectdetail", data: options }));
            UIManager.formatView(this);
            this.getProjectDetails();
            return this;
        },

        events: {
            "click .btn-detail": "navigateToDetail",
            "click #btn_addSubmission":"addSubmission"
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            var detailpage = $(e.currentTarget).data("type")=="listing"?"ListingDetail":"ProjectDetail"
            UIManager.navigateTo(detailpage, { id: id });
        },
        getProjectDetails: function () {
            api.getProjectUsers(function (userlookup) {
                
                api.getProjectDetail({ IdTask: api.getViewCache("idTask") }, function (response) {
                    api.setViewCache("projectDetail", response.Data.project);
                    if (response.Status) {
                        var html = UIManager.getTemplate({ path: "misc/", template: "projectTask", data: response.Data.project });
                        $("#projectData").html(html);
                        if(response.Data.submissions.length>0){
                            var display = "right";
                            var createdBy = 0;
                            response.Data.submissions.forEach(function (s) {
                                var user = userlookup.filter(function (user) { return user.IdAppUser == s.CreatedBy });
                                var agentPhoto = user[0].AgentPhoto=="" ? "../Includes/Images/default-placeholder.png" : user[0].AgentPhoto;
                                if (createdBy != s.CreatedBy) {
                                                          
                                    if (display == "left")
                                        display = "right";
                                    else
                                        display = "left";

                                    s["AgentPhoto"] = agentPhoto;
                                }
                                console.log(s);
                                s["display"] = display; 
                                createdBy = s.CreatedBy;
                            });
                            console.log(response.Data.submissions);
                            var submissions = $("#messageCenter .chat-box.timeline");
                            var html = UIManager.getTemplate({ path: "misc/", template: "projectsubmission", data: { submissions: response.Data.submissions } });
                            submissions.html(html);
                        }
                        
                    }
                });
            });
        },
        addSubmission: function () {
            var getProjectDetails = $.proxy(this.getProjectDetails, this);
            projectManager.addProjectSubmission({ IdTask: api.getViewCache("idTask") , Status:api.getViewCache("projectDetail").Status}, function (response) {
                getProjectDetails();
            });
        }

    });
});