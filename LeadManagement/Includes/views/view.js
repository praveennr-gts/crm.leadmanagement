var app = app || {};

var UtilityManager = new function() {
    this.formatView = function(view) {
        view.$(".chzn-select").select2();
        view.$('.icheck').iCheck({
            checkboxClass: 'icheckbox_flat-aero',
            radioClass: 'iradio_flat-aero'
        });
    };
};

var NavigationManager = new function () {
    this.navigateTo = function(view) {
        window.location = "/" + view;
    };
};

app.HomeView = Backbone.View.extend({
    el: "#mainContentView",

    initialization: function () {
        
    },

    render: function () {
        this.$el.html($.fn.getTemplateAjax({ template: "Home" }));

        UtilityManager.formatView(this);

        //get account groups
        api.getAccounts(function (result) {
            for (var i = 0; i < result.length; i++)
                this.$('#account').append(new Option(result[i].Value, result[i].Key));

            this.$("#account").trigger("change");
        });

        //check cookie
        if ($.cookie('cookie')) {
            var cookie = JSON.parse($.cookie("cookie"));
            this.$("form").deserializeJSON(cookie);
            $("input[name='remember']").iCheck("check");
        }

        return this;
    },

    events: {
        "click #btnLogin": "processLogin",
        "keyup #txtPassword": "enterDetect"
    },

    processLogin: function () {
        if ($("#frm_login").validationEngine("validate")) {
            var formData = $("#frm_login").serializeObject();
            api.loginUser(formData, function (result) {
                if (result.success) {
                    //save cookie
                    //possible refactor into localstorage //Add StorageManager Class
                    if ($("input[name='remember']").is(':checked')) {
                        var cookie = this.$("form").serializeObject();
                        $.cookie("cookie", JSON.stringify(cookie));
                    } else {
                        $.removeCookie('cookie');
                    }

                    NavigationManager.navigateTo("Dashboard");
                } else {
                    Growl.error({
                        title: "Login Error",
                        text: "User authentication failed. Please retry."
                    });
                }
            });

        }
    },

    enterDetect: function (e) {
        if (e.which == 13) this.processLogin();
    }
});

app.DashboardView = Backbone.View.extend({
    el: "#mainContentView",

    render: function () {
        this.$el.html($.fn.getTemplateAjax({ template: "Dashboard", data: { LoginUser: app.curUserDisplayName} }));

        //initialize message template
        api.getLeadMessage(function (result) {
            var source = '{{#message}}' +
            '<div class="box-section news with-icons">' +
                '<div class="avatar blue"><i class="icon-user"></i></div>' +
                '<div class="news-time">{{#large}}{{{DateCreated}}}{{/large}}</div>' +
                '<div class="news-content">' +
                '<div class="news-title"><a href="/LeadDetail.aspx?id={{IdLead}}">{{Name}}</a></div>' +
                '<div class="news-text">' +
                    '{{{Message}}}' +
                '</div>' +
                '</div>' +
            '</div>' +
            '{{/message}}';
            //Question for Brian: is there a better to retrive html content from template? something like below:
            //var source = this.$("#latest-messages-template").innerHTML();
            //console.log(source);

            var context = {
                message: result,
                large: function () {
                    return function (text, render) {
                        var date = render(text).split(" ")[0].split("/");
                        var month = ["", "jan", "feb", "mar", "apr", "may", "jun", "jul", "aug", "sep", "oct", "nov", "dec"];
                        var day = (date[1].length == 1) ? "0" + date[1] : date[1];
                        month = month[date[0]];

                        return "<span>" + day + "</span>" + month;
                    }
                }
            };
            $("#latestMessages").html(Mustache.render(source, context));
            $("#mesNum").html(result.length);
        });

        //initialize calendar
        $("#myCalendar").fullCalendar({
            header: {
                left: "prev,next",
                center: "title",
                right: "month"
            },
            height: 400,
            editable: true,
            droppable: true,
            drop: function (date, allDay) {
                var copiedEventObject, originalEventObject;
                originalEventObject = $(this).data('eventObject');
                copiedEventObject = $.extend({}, originalEventObject);
                copiedEventObject.start = date;
                copiedEventObject.allDay = allDay;
                $("#myCalendar").fullCalendar('renderEvent', copiedEventObject, true);
                if ($("#drop-remove").is(":checked")) {
                    return $(this).remove();
                }
            },
            events: [
                {
                    title: "CRM Demo",
                    start: new Date(2014, 0, 14)
                }
            ]
        });

        return this;
    }
});

app.LeadManagerView = Backbone.View.extend({
    el: "#mainContentView",
    myLeads: {},
    checkRes: true,
    
    initialization: function () {

    },
    render: function () {
        this.$el.html($.fn.getTemplateAjax({ template: "LeadManager", data: { LoginUser: app.curUserDisplayName} }));
        //TODO: add all needed code here to initialize controls
        UtilityManager.formatView(this);

        myLeads = $("#myLeads table").dataTable({
            "bJQueryUI": false,
            "bAutoWidth": false,
            "bLengthChange": false,
            "sPaginationType": "full_numbers",
            "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
            "bServerSide": false,
            "sAjaxSource": "ajax/leads.aspx",
            "fnServerData": function (sSource, aoData, fnCallback) {
                $.getJSON(sSource, aoData, function (json) {
                    map = {};
                    map["aaData"] = json;
                    fnCallback(map);
                    $(".area-top .sparkline-box h4.blue").contents().last()[0].textContent = json.length;
                });
            },
            "aoColumns": [
                { "mData": "Name" },
                { "mData": "Phone", "sWidth": "146px" },
                { "mData": "LeadStatus", "sWidth": "78px" },
                { "mData": "LastActive", "sWidth": "103px" },
                { "mData": "ContactNameAgent" },
                { "mData": null, "sWidth": "188px" },
                { "mData": null, "sWidth": "146px" }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [1, 2, 3, 4, 5, 6] },
                { "bSortable": false, "aTargets": [1, 5, 6] },
                { "sClass": "center", "aTargets": [2, 5, 6] }
            ],

            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<a href="LeadDetail/id=' + aData.IdLead + '">' + aData.Name + '</a>');
                if ($('td', nRow).length == 7) {
                    if (aData.ContactNameAgent == null) { $('td:eq(4)', nRow).html('[unassigned]'); }

                    var infoContext = { ContactListingsCount: aData.ContactListingsCount, SavedListingsCount: aData.SavedListingsCount, SavedSearchesCount: aData.SavedSearchesCount };
                    var infohtml = $.fn.getTemplateAjax({ path: "/includes/templates/misc/", template: "portfolio", data: infoContext });
                    $('td:eq(5)', nRow).html(infohtml).find('.tip').tooltip();

                    var actionContext = { row: [{ idlead: aData.IdLead, idagent: aData.ContactIdAgent}] };
                    var actionhtml = $.fn.getTemplateAjax({ path: "/includes/templates/misc/", template: "action", data: actionContext });
                    $('td:eq(6)', nRow).html(actionhtml);
                }
            }
        });

        this.initLeadAction();
        this.GetLatestLeadCounts();

        return this;
    },
    events: {
        "resize": "resizeTables",
        "click #toolBar #btnAdd": "ProcessLead",
        "click #myLeads .activity": "ProcessActivity"
    },
    GetLatestLeadCounts: function () {
        api.getLeadCount(function (result) {
            $(".area-top .sparkline-box div.sparkline").sparkline(result, { type: 'bar', height: '29px', barColor: '#6e97aa', barWidth: '5' });
        });
    },
    initLeadAction: function () {

        api.getAgents(function (result) {
            var context = { "title": "Reassing Leads", "agents": result };
            ModalManager.loadModal('modal-reassign', context);
        });

        ModalManager.loadModal('modal-lead', { "title": "Add Lead" });
    },
    ProcessActivity: function (e) {
        // to pass the parameters we use we must find out the target of the event 
        // only then we will be able to look for the associated with that target object
        // data         
        var me = e.target;
        
        var idlead = $(me).closest(".btn-group").data("idlead");
        var activitytype = $(me).data("type");
        var idagent = $(me).closest(".btn-group").data("idagent");
        
        //TODO: Leaving it for you to play but it's not working !

        //var idlead = $(this).closest(".btn-group").data("idlead");
        //var activitytype = $(this).data("type");
        //var idagent = $(this).closest(".btn-group").data("idagent");

        var context = {};
        var modal = null;

        switch (activitytype) {

            case ActivityTypeEnum.REASSIGNLEAD:
                modal = ModalManager.getModal(
                "modal-reassign",
                { "idagent": idagent },
                function (formData, modalComplete) {
                    api.reassignLead(idlead, formData, function (result) {
                        modalComplete(result);
                        myLeads.fnReloadAjax();
                    });
                });
                break;
            case ActivityTypeEnum.ADDNOTE:
                context = { title: 'Add Notes', commentsLabel: "Notes", showActivityTypeDropdown: false };
                break;
            default:
                context = { title: 'Add Activity', commentsLabel: "Comments", showActivityTypeDropdown: true };
                break;
        }
        modal = modal || ModalManager.loadModal(
                    'modal-activity',
                    context,
                    { "activitytype": activitytype },
                    function (formData, modalComplete) {
                        api.addLeadActivity(idlead, idagent, formData, function (result) {
                            modalComplete(result);
                            myLeads.fnReloadAjax();
                        });
                    });

        modal.modal("show");

    },
    ProcessLead: function () {
        var modal = ModalManager.getModal(
                'modal-lead',
                { "Name": "", "Email": "", "Phone": "", "Comments": "", "LastActive": this.getTodayDate() },
                function (formData, modalComplete) {
                    api.createLead(formData, function (result) {
                        modalComplete(result);
                        myLeads.fnReloadAjax();
                    });
                });

        modal.modal("show");
    },

    resizeTables: function () {
        if ($(window).width() < 767) { checkRes = false; }
        else if ($(window).width() > 767) { checkRes = true; }

        setCol(myLeads, [3, 4, 5, 6], checkRes);
    },
    setCol: function (oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    },
    getTodayDate: function () {
        var today = new Date();
        var dd = today.getDate();
        var mm = today.getMonth() + 1; //January is 0!
        var yyyy = today.getFullYear();
        return mm + '/' + dd + '/' + yyyy;
    }
});