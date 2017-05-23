
define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-manager", "modals/project-manager", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, fileUpload, projectManager) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idTask", options["id"]);
                    api.getProjectStatus(function (status) {
                        api.setViewCache("projectStatus", status);
                        me.render(options);
                    });
                });

            },

            render: function (options) {
                this.$el.html(UIManager.getTemplate({ template: "projectdetail", data: options }));
                $("#btn_editProject").parent().hide();
                $("#btn_deleteProject").parent().hide();
                $("#btn_complete").parent().hide();
                $("#btn_addTask").parent().hide();
                UIManager.formatView(this);
                this.getProjectDetails();
                $("body").on('click', '.closable-chat-box textarea', function (e) {                
                    $(this).closest(".closable-chat-box").addClass("open");
                    
                });
                return this;
            },

            events: {
                "click .btn-listing-detail": "navigateToDetail",
                "click #btn_addSubmission": "addSubmission",
                "click #btn_reassignProject": "reassignProjectTask",
                "click #btn_editProject": "editProjectTask",
                "click .btn-edit-comments": "updateComment",
                "click  #btn_addTask": "addProjectTask",
                "click .btn-quick-comment": "addQuickComment"
            },
            addProjectTask: function () {
                var settings = api.getViewCache("projectDetail");
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.addProjectTask({ IdParentTask: settings.IdTask }, function (data) {
                    if (data.Status) {
                        getProjectDetails();
                    }
                });
            },
            editProjectTask: function () {
                var settings = api.getViewCache("projectDetail");
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.editProjectTask(settings, function (data) {
                    if (data.Status) {

                        getProjectDetails();
                    }
                });
            },
            updateComment: function (e) {
                var id = $(e.currentTarget).data("id");
                console.log(id);
                var submission = api.getViewCache("projectSubmissions").filter(function (s) { return s.IdSubmission == id; })[0];
                console.log(submission);
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.updateProjectSubmission(submission, function (response) {
                    getProjectDetails();
                });
            },
            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                var detailpage = $(e.currentTarget).data("type") == "listing" ? "ListingDetail" : "ProjectDetail"
                UIManager.navigateTo(detailpage, { id: id });
            },
            reassignProjectTask: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.reassignProjectTask(api.getViewCache("projectDetail"), function (response) {
                    getProjectDetails();
                });
            },

            getProjectDetails: function () {
                var allowEdit = false;

                api.getProjectUsers(function (userlookup) {
                    api.getProjectDetail({ IdTask: api.getViewCache("idTask") }, function (response) {
                        if (response.Status) {
                            var project = response.Data.project;
                            project["WatchersDisplay"] = [];
                            var watchers = project["Watchers"].split(",");
                            for (var i = 0; i < watchers.length; i++) {
                                var user = userlookup.filter(function (u) { return u.IdAppUser == watchers[i]; })[0];
                                if (user) {
                                    project["WatchersDisplay"].push(user);
                                }
                            }

                            api.setViewCache("projectDetail", project);
                            api.setViewCache("projectSubmissions", response.Data.submissions);
                            if (api.getViewCache("addon").allowEditDeleteProject(response.Data.project.CreatedBy)) {
                                $("#btn_editProject").parent().show();
                                $("#btn_deleteProject").parent().show();
                                $("#btn_complete").parent().show();
                            }
                            //we need AgentPhoto and AgentName of current logged user...

                            var html = UIManager.getTemplate({ path: "misc/", template: "projectTask", data: $.extend({}, response.Data.project, {"ProfileImageUrl": api.getProfileImageUrl(), "UserName":api.getUserName(), "DisplayStatus": getValueByKey(api.getViewCache("projectStatus"), response.Data.project.Status) }) });
                            $("#projectData").html(html);
                            $("#subtasks").hide();
                            if (!project.IdParentTask) {
                                $("#btn_addTask").parent().show();
                                api.getProjectSubtasks({ IdTask: api.getViewCache("idTask") }, function (response) {
                                    if (response.Status && response.Data.subtasks.length > 0) {
                                        $("#subtasks").show();                                       
                                        var html = UIManager.getTemplate({ path: "misc/", template: "subtasks", data: { subtasks: response.Data.subtasks } });
                                        $("#subtasks").html(html);
                                    }

                                });

                            }

                            if (response.Data.submissions.length > 0) {
                                var display = "right";
                                var createdBy = 0;
                                response.Data.submissions.forEach(function (s) {
                                    var user = userlookup.filter(function (user) { return user.IdAppUser == s.CreatedBy });
                                    var agentPhoto = user[0].AgentPhoto == "" ? "../Includes/Images/default-placeholder.png" : user[0].AgentPhoto;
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
                                var submissions = $("#projectSubmission .chat-box.timeline");
                                var html = UIManager.getTemplate({ path: "misc/", template: "projectsubmission", data: { submissions: response.Data.submissions } });
                                submissions.html(html);
                            }

                        }
                    });
                });
            },
            addSubmission: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.addProjectSubmission({ IdTask: api.getViewCache("idTask"), Status: api.getViewCache("projectDetail").Status }, function (response) {
                    getProjectDetails();
                });
            },
            addQuickComment: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                api.addProjectSubmission({ IdTask: api.getViewCache("idTask"), Status: api.getViewCache("projectDetail").Status, Comments: $("#quickComment").val(), "AttachmentUrl":"" }, function (response) {
                    getProjectDetails();
                });
            }

        });
    });