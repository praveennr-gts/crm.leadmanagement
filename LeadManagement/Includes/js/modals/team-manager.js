define(["mustache", "uimanager", "api"], function (Mustache, UIManager, api) {
    var teamManager = {};
    var initAgents = [];
    var agents = [];
    teamManager.showAddTeamEditor = function (callback) {

        api.getAgents(function (response) {
            agents = $.extend([], response);
            if (agents.length > 100) {
                initAgents = agents.slice(0, 100);
            } else {
                initAgents = agents;
            }

            var modal = UIManager.loadModal(
                "modal-team",
                { initagents: initAgents },
                { "Name": "", title: "Add Team" },
                function (formData, modalComplete) {
                    //lets get idAgentList
                    var idAgentList, idTeamLeaders;
                    idAgentList = $.map(modal.find(".agents .tag.agent"), function (ele) {
                        return $(ele).data("id");
                    });
                    idTeamLeaders = $.map(modal.find(".teamleader .tag.agent"), function (ele) {
                        return $(ele).data("id");
                    });

                    var params = $.extend(formData, { "IdAgentList": idAgentList.join(","), "IdAgentTeamLeaderList": idTeamLeaders.join(",") });
                    //console.log(params);
                    //return;
                    api.createTeam(params, function (result) {
                        if (result.Status) {
                            modalComplete(result);
                            callback();
                        }

                    });
                }, true);

            if (!modal.loaded)  //end event bindings
            {
                initModal(modal);



                modal.find(".btn-submit").addClass("disabled");
                modal.find(".modal-dialog").addClass("team-modal");
            }
            modal.modal("show");
        });

    };

    teamManager.showEditTeamEditor = function (idTeam, teamName, callback) {
        api.getAgentsByIdTeam({ idTeam: idTeam }, function (result) {

            api.getAgents(function (response) {
                agents = $.extend([], response);
                if (agents.length > 100) {
                    initAgents = agents.slice(0, 100);
                } else {
                    initAgents = agents;
                }

                var modal = UIManager.loadModal(
                    "modal-team",
                    { initagents: initAgents },
                    { "Name": teamName, title: "Edit Team" },
                    function (formData, modalComplete) {

                        var idAgentList, idTeamLeaders;
                        idAgentList = $.map(modal.find(".agents .tag.agent"), function (ele) {
                            return $(ele).data("id");
                        });
                        idTeamLeaders = $.map(modal.find(".teamleader .tag.agent"), function (ele) {
                            return $(ele).data("id");
                        });
                        var params = $.extend(formData, { "IdAgentList": idAgentList.join(","), "IdAgentTeamLeaderList": idTeamLeaders.join(","), "IdTeam": idTeam });
                        //console.log(params);
                        //return;
                        if (formData.submittype == "delete") {
                            api.deleteTeam(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    callback();
                                }
                            });

                        } else if (formData.submittype == "update") {
                            api.updateTeam(params, function (result) {
                                if (result.Status) {
                                    modalComplete(result);
                                    callback();
                                }

                            });
                        }

                    }, true);

                if (!modal.loaded)  //end event bindings
                {
                    initModal(modal);
                    modal.find(".modal-dialog").addClass("team-modal");
                }
                var preselectContact = function (teamAgents) {
                    // create & append contacts to contact list
                    var rec = agents.filter(function (ele) {
                        for (var i = 0; i < teamAgents.length; i++) {
                            if (ele.Key == teamAgents[i].AgentId && !teamAgents[i].IsTeamLeader) {
                                return true;
                            }
                        }
                        return false;
                    });

                    var teamLeadersRec = agents.filter(function (ele) {
                        for (var i = 0; i < teamAgents.length; i++) {
                            if (ele.Key == teamAgents[i].AgentId && teamAgents[i].IsTeamLeader) {
                                return true;
                            }
                        }
                        return false;
                    });

                    $(addMoreTags(rec)).find(".add").removeClass("add").addClass("remove").find("i").removeClass("icon-move").addClass("icon-remove-sign").end().parent(".tag").appendTo("#agent .agents");
                    $(addMoreTags(teamLeadersRec)).find(".add").removeClass("add").addClass("remove").find("i").removeClass("icon-move").addClass("icon-remove-sign").end().parent(".tag").appendTo("#agent .teamleader");

                    // update array contacts
                    agents = agents.filter(function (ele, ind) {
                        for (var i = 0; i < teamAgents.length; i++) {
                            if (ele.Key == teamAgents[i].AgentId) {
                                return false;
                            }
                        }
                        return true;
                    });

                    // update ui contact list
                    //console.log(teamAgents);
                    modal.find("#idagents > .agent").each(function (ind) {
                        for (var i = 0; i < teamAgents.length; i++) {
                            if ($(this).data("id") == teamAgents[i].AgentId) {
                                $(this).remove();
                            }
                        }
                    });
                };

                if (result.Status) {
                    preselectContact(result.Data.teamAgents);
                }

                modal.modal("show");
            });
        });
    };

    function initModal(modal) {

        modal.find(".source").sortable({
            connectWith: ".team-container",
            dropOnEmpty: true,
            update: function (event, ui) {

            }
        });
        modal.find(".team-container").droppable({
            drop: function (event, ui) {
                agents = $.grep(agents, function (ele, ind) {
                    return ele.Key !== $(ui.draggable).attr("data-id");
                });
                $(ui.draggable).find("a").replaceWith("<a class='remove' title='Removing tag'><i class='icon-remove-sign'></i></a>");
                modal.find(".btn-submit").removeClass("disabled");
            }
           
           
        }).sortable({ items: "> span" });

        modal.find(".tagsinput, .tag").disableSelection();
        //all the event handlers are only bound once


        var txtFilter = modal.find("#filter");
        txtFilter.keydown(function (e) {
            if (e.keyCode == 13) {
                e.preventDefault();
                modal.find("#search").click();
            }
        });
       

        /*modal.on("click", ".add", function () {
        var ele = $(this);
        var id = ele.parent(".tag").data("id");
        var sAgents = $(".agents");

        agents = $.grep(agents, function (ele, ind) {
        return ele.Key !== id;
        });

        if (sAgents.length > 0 && sAgents.find(".tag").attr("class") !== ele.closest(".tag").attr("class"))
        sAgents.find(".remove").trigger("click");
        ele.removeClass("add").addClass("remove").find("i").removeClass("icon-circle-arrow-right").addClass("icon-remove-sign").end().parent(".tag").appendTo(sAgents);
        modal.find(".btn-submit").removeClass("disabled");
        });*/

        modal.find("#search").click(function () {
            if (txtFilter.val() == "") {
                modal.find("#reset").trigger("click");
            } else {

                var filter = " " + $.trim(txtFilter.val().toLowerCase());
                var filteredAgents = $.grep(agents, function (n, i) {
                    n = " " + n.Value.toLowerCase();
                    return n.indexOf(filter) > -1;
                });

                var result;
                if (filteredAgents.length == 0) {
                    result = "No agent found.";
                } else {
                    result = addMoreTags(filteredAgents);
                }
                modal.find(".source").scrollTop(0).empty().append(result);
            }
        });

        modal.find("#reset").click(function () {
            initAgents = agents.slice(0, 100);
            txtFilter.val("");
            modal.find(".source").scrollTop(0).empty().append(addMoreTags(initAgents));
        });

        modal.find(".source").on("scroll", function () {
            var div = $(this);

            if (div[0].scrollHeight - div[0].scrollTop == div[0].clientHeight && txtFilter.val() == "") {
                var index = initAgents.length;
                var sumIndex = agents.length;
                var newAgents;

                if ((sumIndex - index) > 0) {
                    newAgents = agents.slice(index, index + 100);
                    initAgents = initAgents.concat(newAgents);
                } else return;

                div.append(addMoreTags(newAgents));
            }
        });
        //here 


        modal.on("click", ".remove", function (e) {
            var ele = $(this);
            var id = ele.parent(".tag").data("id");
            var name = $.trim(ele.parent(".tag").text());
            var filter = " " + $.trim(txtFilter.val().toLowerCase());

            agents.push({ Key: id, Value: name });

            name = " " + name.toLowerCase();
            //If the deleted tag matches search keyword or the keyword is empty, the tag will be moved back to search result box and display, otherwise it will be removed directly.
            if (txtFilter.val() == "" || name.indexOf(filter) > -1) {
                if ($("#idagents").find(".agent").length == 0) { $("#idagents").empty(); }
                ele.removeClass("remove").addClass("add").find("i").removeClass("icon-remove-sign").addClass("icon-move").end().parent(".tag").appendTo(".source");
            } else ele.parent(".tag").remove();

            var idAgentList, idTeamLeaderList;

            idAgentList = $.map(modal.find(".agents .tag.agent"), function (ele) {
                return $(ele).data("id");
            });

            idTeamLeaderList = $.map(modal.find(".teamleader .tag.agent"), function (ele) {
                return $(ele).data("id");
            });

            if (idAgentList.length == 0 || idTeamLeaderList == 0) {
                modal.find(".btn-submit").addClass("disabled");
            } else {
                modal.find(".btn-submit").removeClass("disabled");
            }

            e.preventDefault();
        });


    }
    function addMoreTags(agentsArr) {
        var ele = "";
        for (var i = 0; i < agentsArr.length; i++) {
            ele += "<span data-id='" + agentsArr[i].Key + "' class='tag agent'><span class='team-agent__name'>" + agentsArr[i].Value + "</span><a class='add' title='Adding tag'><i class='icon-move'></i></a></span>";
        }
        return ele;
    }
    return teamManager;
});
