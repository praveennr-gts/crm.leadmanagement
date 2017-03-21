define(["uimanager", "addonmanager", "api", "backbone", "ckeditor-jquery"], function (UIManager, AddonManager, api) {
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
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "massemailmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "initComplete": function (settings) {
                    $(".iButton-icons").iButton("toggle");
                },
            "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };
            var width = api.getUserType()=="Broker"? "150px": "120px";
            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.MASSEMAIL }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;

                            callback({ "data": result });
                        }
                    });

                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated" },
                    { "data": "EmailSent", "width": "100px" },
                    { "data": "Id", "width": width },
                    { "data": "Active" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3] },
                    { "className": "center", "targets": [2] }

                ],
                "order": [[1, 'desc']],
                "rowCallback": function (nRow, aData) {
                    //aData.PublicAccessToken
                    var displayStatus = [];
                    var csscls = [];
                    var status = (aData.ProcessStatus == 100 && aData.ScheduledDateTime != "") ? 110 : aData.ProcessStatus;
                    if (aData.Active == 'N') {
                        displayStatus.push("Archived");
                        csscls.push("red");
                    }
                    switch (status) {
                        case 0:
                            displayStatus.push("Queued");
                            csscls.push("default");
                            break;
                        case 1:
                            displayStatus.push("Completed");
                            csscls.push("default");
                            break;
                        case 2:
                            displayStatus.push("Processing");
                            csscls.push("default");
                            break;
                        case 10:
                            displayStatus.push("Scheduled");
                            csscls.push("blue");
                            break;
                        case 100:
                            displayStatus.push("Pending Review");
                            csscls.push("warning");
                            break;
                        case 110:
                            displayStatus.push("Scheduled");
                            csscls.push("blue");
                            displayStatus.push("Pending Review");
                            csscls.push("warning");
                            break;
                    }
                   
                    var statusDisplay = "";
                    for (var i = 0; i < displayStatus.length; i++) {
                        statusDisplay += " <div class='pull-right' style='margin-left: 1px;'><span  class='label label-" + csscls[i] + "'>" + displayStatus[i] + "</span></div> ";
                    }
                    $('td:eq(0)', nRow).html(aData.Name + statusDisplay);
                    //$('td:eq(0)', nRow).html(aData.Name + '<span class="pull-right label label-blue">' + aData.ScheduleStatus + '</span> ' + ' <span class="pull-right label label-warning">' + aData.PendingStatus + '</span>');

                    var openedratio = ((aData.EmailOpened / aData.EmailSent) * 100).toFixed();
                    var clickedratio = ((aData.EmailClicked / aData.EmailSent) * 100).toFixed();

                    $('td:eq(2)', nRow).html('<div class="progress tip" title="' + aData.EmailOpened + ' Opened, ' + aData.EmailClicked + ' Clicked"><div class="progress-bar progress-blue" data-percent="' + openedratio + '" style="width: ' + openedratio + '%"></div><div class="progress-bar progress-orange" data-percent="' + clickedratio + '" style="width: ' + clickedratio + '%"></div></div><div class="stats-label">' + (aData.EmailSent) + ' Sent</div>');

                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "'><i class='icon-book'></i></button>";
                    actionhtml += " <button class='tip btn btn-red archive' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    if (aData.PublicAccessToken != "") {
                        actionhtml += " <button class='tip btn btn-green share' title='Share' data-id='" + aData.PublicAccessToken + "'><i class='icon-share-alt'></i></button>";
                    }
                    
                    if (status >= 100 && api.getUserType()=="Broker") {
                        
                        actionhtml += " <button class='tip btn btn-massemail-edit btn-warning' title='Edit' data-id='" + aData.Id + "'><i class='icon-pencil'></i></button>";
                    }

                    $('td:eq(3)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var massEmailTable = $("#myMassEmail table").DataTable(listTableConfig);
            massEmailTable.column(4).visible(false); //hide Active column
            $("#myMassEmail .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myMassEmail .table-header").append("<div id='activeStatus' class='clearfix'><label>Show Active Only:</label><input class='iButton-icons' type='checkbox' /></div>").addClass("clearfix");

            $("#tableFilter").on('keyup', 'input', function () {
                massEmailTable.column(0).search(this.value).draw();
            });
            UIManager.formatView(this);

            $(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "Y" : "";
                    massEmailTable.columns(4).search(checked).draw();
                }
            });
            
        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "massemailmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.MASSEMAIL }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated" },
                    { "data": "Id", "width": "65px" },
                    { "data": "Active" },

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2] }

                ],
                "order": [[1, 'desc']],
                "rowCallback": function (nRow, aData) {
                    //$('td:eq(0)', nRow).html(aData.Name + '<span class="pull-right label label-blue">' + aData.ScheduleStatus + '</span>');
                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "'><i class='icon-book'></i></button><button class='tip btn btn-red archive' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    $('td:eq(2)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var massEmailTable = $("#myMassEmail table").DataTable(listTableConfig);

            massEmailTable.column(3).visible(false); //hide active column

            $("#myMassEmail .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
            $("#myMassEmail .table-header").append("<div id='activeStatus' class='clearfix'><label>Show Active Only:</label><input class='iButton-icons' type='checkbox' /></div>").addClass("clearfix");

            $("#tableFilter").on('keyup', 'input', function () {
                massEmailTable.column(0).search(this.value).draw();
            });
            UIManager.formatView(this);

            $(".iButton-icons").iButton({
                labelOn: "<i class='icon-ok'></i>",
                labelOff: "<i class='icon-remove'></i>",
                handleWidth: 30,
                change: function ($input) {
                    var checked = $input.is(":checked") ? "Y" : "";
                    massEmailTable.columns(3).search(checked).draw();
                }
            });
        },

        events: {
            "click .btn-massemail-detail": "navigateToDetail",
            "click .btn-massemail-edit":"editPendingMassEmailCampaign",
            "click .archive": "archiveMassEmailCampaign",
            "click .share": "shareCampaign"
        },
        shareCampaign: function (e) {
            var publicAccessToken = $(e.currentTarget).closest("button").data("id");
            api.getUtilityServiceContext({}, function (result) {
                var url = result.EmailServiceUrl + "/viewInBrowser?accesstoken=" + publicAccessToken;
                window.open(url, 'Share Campaign');
            });

        },
        editPendingMassEmailCampaign:function(e){
            var id = $(e.currentTarget).closest("button").data("id");

            var callback = function (formData, modalComplete) {
                console.log(formData);
                var body = CKEDITOR.instances["textarea-edit"].getData();
                var subject = formData["Subject"];
                var iddripemail = formData["IdDripEmail"];
                var params = $.extend({}, { body: body, IdDripEmail: iddripemail, subject:subject });
                api.updateQueueDripEmail(params, function (result) {
                    modalComplete(result);
                    if (result.Status) {
                        var oTable = $("#myMassEmail table").DataTable();
                        oTable.ajax.reload();
                    }
                });
            };
            var modal = UIManager.loadModal('modal-edit-drip', { }, {}, callback, true);

            api.getQueueDripEmailPending({ "idcampaign": id }, function (response) {
                if (response.Status) {
                    modal.find("[name='Subject']").val(response.Data.queueDripEmail.Subject);
                    modal.find("[name='IdDripEmail']").val(response.Data.queueDripEmail.IdDripEmail);
                    var myEditor = CKEDITOR.replace("textarea-edit", {
                        customConfig: '../ckeditor/config_full.js'
                    });
                    myEditor.setData(response.Data.queueDripEmail.Body);                    
                    myEditor.updateElement();
                    modal.modal("show");
                }
            });   
            
        },
        navigateToDetail: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            UIManager.navigateTo("MassEmailDetail", { id: id });
        },
        archiveMassEmailCampaign: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            var modal = UIManager.loadModal('modal-delete', { "title": "Archive Mass Email Campaign", "btnCaption":"Archive", "prompt": "Are you sure you want to archive mass email campaign?" }, {},
                function (formData, modalComplete) {
                    var params = $.extend({}, { idcampaign: id, status: false, campaigntype: CampaignTypeEnum.MASSEMAIL });
                    api.updateCampaignStatus(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            var oTable = $("#myMassEmail table").DataTable();
                            oTable.ajax.reload();
                        }
                    });
                });
            modal.modal("show");
        }
    });
});