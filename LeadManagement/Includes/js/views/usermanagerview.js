define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config) {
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
            "click #btnAdd": "addUser",
            "click .action": "processAction",
            "click .agentblog": "userblog",
            "click .register": "register"
        },
        renderMobile: function (options) {
            //we will not have mobile section for deal manager 
        },
        renderBrowser: function (options) {
            api.setViewCache("groups", api.getPermissionGroupsLookup());
            this.$el.html(UIManager.getTemplate({ template: "usermanager", data: options }));

            UIManager.formatView(this);

            var oTable = this.$("#myUsers table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>",
                "ajax": function (data, callback) {
                    api.getAppUsers({}, function (result) {
                        if (result.Status) {
                            var users = result.Data.users;
                            api.setViewCache("appusers", users);
                            callback({ "data": users });
                        }

                    });
                },
                "columns": [
                { "data": "FirstName" },
                { "data": "LastName" },
                { "data": "Email" },
                { "data": "RecordType" },
                { "data": "Active" },
                { "data": null }
            ],
                "columnDefs": [

            ],
                "rowCallback": function (nRow, aData) {
                    var permissions = api.getPermissionGroupsLookup().filter(function (ele) {
                        return ele.Key == aData.IdPermissionGroup;
                    });
                    $('td:eq(3)', nRow).html(aData.RecordType == 3 ? "Administrator - " + permissions[0].Value : "Agent");
                    var status = (aData.Active == true) ? "Active" : "Inactive";
                    if (aData.IdAppUser == 0) {
                        status = "Unregistered";
                    }
                    var valid = aData.Email && aData.Email != "";
                    $('td:eq(2)', nRow).html(valid ? aData.Email : "<span style='color:red'>[Missing Email]</span>");
                    $('td:eq(4)', nRow).html(status);
                    var name = aData.FirstName + " " + aData.LastName;
                    var actionContext = { row: [{ idrecord: aData.IdRecord, iduser: aData.IdAppUser, active: aData.Active, isAdmin: (aData.RecordType == 3), name: name, disabled: (valid ? "" : "disabled") }] };
                    var actionhtml = UIManager.getTemplate({ path: "misc/", template: "admin_action", data: actionContext });
                    //var actionhtml = Mustache.render($("#tpl_action").html(), actionContext);
                    
                    $('td:eq(5)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $("#lbl_count").html(display.length);
                }
            });

            $("#myUsers .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');



            $("#tableFilter").on('keyup', 'input', function () {
                oTable.search(this.value).draw();
            });



        },
        userblog: function (e) {
            var agentName = $(e.currentTarget).data("name");
            var iduser = $(e.currentTarget).closest("ul").data("id");
            var modal = { };
            console.log(iduser);
            var showBlogStatusSection = function (blogData, message) {
                modal.find(".blog-status").each(function () {
                    $(this).hide();
                });
                var processStatus = blogData.ProcessStatus;

                modal.find(".btn-create").hide();
                switch (processStatus) {
                    case -10:
                        {
                            modal.find("div[data-status='NO_BLOG']").show();
                            modal.find(".btn-create").show();
                            break;
                        }
                    case -1:
                        {
                            modal.find("div[data-status='ERROR']").show();
                            break;
                        }
                    case 0:
                    case 2:
                        {
                            modal.find("div[data-status='IN_PROGRESS']").show();
                            break;
                        }
                    case 1:
                        {

                            var agentBlogUrl = modal.find("a[name='AgentBlogUrl']").first();
                            agentBlogUrl.attr("href", "http://" + blogData.AgentBlogUrl);
                            agentBlogUrl.text(blogData.AgentBlogUrl);
                            modal.find("[name='Username']").text(blogData.Username);
                            modal.find("[name='Password']").text(blogData.Password);

                            modal.find("div[data-status='SITE']").show();
                            modal.find(".btn-create").show();
                            break;
                        }
                }
            };

            api.getAgentBlog({ IdAppUser: iduser }, function (response) {
                var blogData = response.Data.agentBlog;
                modal = UIManager.loadModal('modal-agent-blog', { title: "Agent Blog", name: agentName }, { name: agentName },
                function (formData, modalComplete) {
                    var params = { IdAppUser: iduser }; //parameters here are authentication token? 
                    showBlogStatusSection({ ProcessStatus: 0 });
                    api.createAgentBlog(params, function (data) {
                        showBlogStatusSection(data.Data.agentBlog, data.Data.Message);
                    });
                }, true);
                showBlogStatusSection(blogData);
                modal.modal("show");
            });
        },
        addUser: function (e) {
            var myTable = $("#myUsers table").DataTable();
            var context = $.extend({}, { title: "Add User",
                groups: api.getPermissionGroupsLookup(),
                changestatus: false,
                changepermission: true,
                resetpassword: true,
                isAdmin: true, action: "Add"
            });

            var modal = UIManager.loadModal('modal-appuser', context, {},
                        function (formData, modalComplete) {
                            var params = $.extend({}, formData);

                            if (modal.find("#txtPassword").length > 0 && $("#txtPassword").val().length > 0 && $("#txtPassword").val().length < 7) {
                                $("#txtPassword").validationEngine('showPrompt', '* Min 7 characters', 'load');
                                return;
                            }
                            if (modal.find("#txtPassword").length > 0 && $("#txtPassword").val().length > 0 && $("#txtPassword").val().length < 7) {
                                $("#txtPassword").validationEngine('showPrompt', '* Min 7 characters', 'load');
                                return;
                            }
                            //                            api.addAppUser(params, function (result) {
                            //                                modalComplete(result);
                            //                                myTable.ajax.reload();
                            //                            });
                        }, true);

            modal.find(".uniform").uniform();
            $.uniform.update();
            modal.modal("show");
        },
        register: function (e) {
            var idrecord = $(e.currentTarget).data("id");
            var myTable = $("#myUsers table").DataTable();
            var nRow = $(e.currentTarget).closest("tr")[0];

            var user = api.getViewCache("appusers").filter(function (user) {
                return user.IdRecord == idrecord;
            })[0];
            var params = $.extend({}, user, { hostname: location.hostname });
            api.registerUser(params, function (result) {
                if (result.success) {
                    Growl.success({ title: "Success", text: "Register user succeeded!" });
                    var aData = myTable.row(nRow).data();
                    aData = $.extend(aData, { IdAppUser: result.id, Active: true });
                    myTable.row(nRow).data(aData).draw(false);
                } else {
                    Growl.error({ title: "Error", text: result.message });
                }
            });

        },
        processAction: function (e) {
            var actionType = $(e.currentTarget).data("action");
            var idAppUser = $(e.currentTarget).closest("ul").data("id");
            //get table row...
            var myTable = $("#myUsers table").DataTable();
            var nRow = $(e.currentTarget).closest("tr")[0];

            var user = api.getViewCache("appusers").filter(function (ele) {
                return ele.IdAppUser == idAppUser;
            });
            console.log(user[0]);
            switch (actionType) {
                case "login":
                    {
                        api.getTempAuthenticationToken({ idAppUser: idAppUser }, function (result) {
                            if (result.Status) {

                                api.resetViewCache();
                                if (window.sessionStorage)
                                    window.sessionStorage.clear();
                                console.log("CACHE IS RESET");
                                UIManager.navigateTo(result.Data.url);
                            } else {
                                //problem show the error message
                                Growl.error({
                                    title: "Login AS Error",
                                    text: "Login AS user failed. Please retry."
                                });
                            }

                        });
                        break;
                    }
                case "update":
                    {
                        var type = $(e.currentTarget).data("type");
                        var context = $.extend({}, { title: "Update User",
                            groups: api.getPermissionGroupsLookup(),
                            changestatus: (type == "changestatus"),
                            changepermission: (type == "changepermission"),
                            resetpassword: (type == "resetpassword"),
                            active: user[0].Active,
                            isAdmin: (user[0].RecordType == 3), action: "Update"
                        }, user[0]);

                        var modal = UIManager.loadModal('modal-appuser', context, user[0],
                        function (formData, modalComplete) {
                            var params = $.extend({}, { IdAppUser: idAppUser, Active: user[0].Active, IdPermissionGroup: user[0].IdPermissionGroup }, formData);

                            if (modal.find("#txtPassword").length > 0 && $("#txtPassword").val().length > 0 && $("#txtPassword").val().length < 4) {
                                $("#txtPassword").validationEngine('showPrompt', '* Min 4 characters', 'load');
                                return;
                            }
                            if (formData.submittype == "deactivate") {
                                params = $.extend({}, { IdAppUser: idAppUser, Active: !user[0].Active }, formData);
                            }
                            if (type == "resetpassword") {
                                params = $.extend({}, { "ShouldNotifyAgentByEmail": $(".notification").prop("checked") ? "Y" : "N"}, params);
                            }
                            console.log(params);
                            api.updateAppUser(params, function (result) {
                                modalComplete(result);
                                var aData = result.Data.appUser;
                                user[0] = $.extend(user[0], aData);
                                console.log(result.Data.appUser);
                                myTable.row(nRow).data(aData).draw(false);
                            });
                        }, true);
                        modal.find(".uniform").uniform();
                        modal.find(".notification").iCheck("check");
                        $.uniform.update();
                        modal.modal("show");
                        break;
                    }

            }
        }


    });
});