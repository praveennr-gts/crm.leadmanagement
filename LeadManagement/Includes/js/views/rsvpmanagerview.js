define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, serviceProviderManager) {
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
                this.renderBrowser(options);

                return this;
            },

            events: {
                "click #toolBar #btnAdd": "addRsvpEvent",
                "click .btn-rsvp-detail": "navigateToDetail"
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "rsvpmanager", data: data }));
                UIManager.formatView(this);


                var oTable = this.$("#myRSVP table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\">t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getRSVPEvents({}, function (result) {
                            if (result.Status) {
                                callback({ "data": result.Data.rsvpEvents });
                            }
                        });
                    },
                    "columns": [
                    { "data": "Name", "width": "160px" },
                    { "data": "Description", "width": "260px" },
                    { "data": "StartDate", "width": "140px" },
                    { "data": "EndDate", "width": "140px" },
                    //{ "data": "IsAllDay", "width": "100px" },
                    {"data": "ParticipantLimit", "width": "130px" },
                    { "data": "DateCreated", "width": "140px" },
                    { "data": null, "width": "70px" }
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [2, 3, 4, 5, 6] },
                    { "className": "center", "targets": [6] }
                ],
                    "rowCallback": function (nRow, aData) {
                        $('td:eq(3)', nRow).html((aData.IsAllDay == "Y") ? "All Day" : aData.EndDate);
                        if (aData.ConfirmedParticipantCount > -1) {
                            var confirmed = aData.ConfirmedParticipantCount;
                            if (aData.ParticipantLimit > 0) {
                                confirmed +=" out of " + aData.ParticipantLimit;
                            }
                            $('td:eq(4)', nRow).html(confirmed);
                        }
                        $('td:eq(6)', nRow).html("<button class='tip btn btn-blue btn-rsvp-detail' title='Details' data-id='" + aData.IdRSVPEvent + "'><i class='icon-book'></i></button>");
                        $(nRow).find(".tip").tooltip("destroy").tooltip();
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });


                $("#myRSVP .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
                $("#tableFilter").on('keyup', 'input', function () {
                    oTable.search(this.value).draw();
                });



            },

            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                UIManager.navigateTo("RSVPDetail", { id: id }, e.ctrlKey);
            },


            addRsvpEvent: function () {
                var callback = function () {
                    $("#myRSVP table").DataTable().ajax.reload();
                };
                var timeArr = ["12:00 AM", "12:30 AM", "1:00 AM", "1:30 AM", "2:00 AM", "2:30 AM", "3:00 AM", "3:30 AM", "4:00 AM", "4:30 AM", "5:00 AM", "5:30 AM", "6:00 AM", "6:30 AM", "7:00 AM", "7:30 AM", "8:00 AM", "8:30 AM", "9:00 AM", "9:30 AM", "10:00 AM", "10:30 AM", "11:00 AM", "11:30 AM", "12:00 PM", "12:30 PM", "1:00 PM", "1:30 PM", "2:00 PM", "2:30 PM", "3:00 PM", "3:30 PM", "4:00 PM", "4:30 PM", "5:00 PM", "5:30 PM", "6:00 PM", "6:30 PM", "7:00 PM", "7:30 PM", "8:00 PM", "8:30 PM", "9:00 PM", "9:30 PM", "10:00 PM", "10:30 PM", "11:00 PM", "11:30 PM"];
                var validateTime = function (value, autoSetEndTime) {
                    var index = timeArr.indexOf(value);
                    $("#End option").removeAttr("disabled");
                    for (var i = 0; i < index + 1; i++) {
                        $("#End option").eq(i).attr("disabled", "disabled");
                    }
                    if (autoSetEndTime != false)
                        $("#End").val(timeArr[index + 1]);

                    $.uniform.update(".uniform");
                };
                var modal = UIManager.loadModal('modal-add-rsvpevent',
                { "title": "Add RSVP Event" },
                {},
                function (formData, modalComplete) {
                    var params = $.extend({}, formData, {
                        "startDate": formData.date + " " + formData.startTime,
                        "endDate": formData.date + " " + formData.endTime
                    });
                    api.createRsvpEvent(params, function (response) {
                        modalComplete(response);
                        if (response.Status) {
                            callback();
                        }
                    });
                }, true);
                var showAll = true;
                modal.on("click", ".js-allday-checkbox", function () {
                    $(".js-check-all").iCheck("toggle");
                });
                modal.on("ifChanged", ".js-check-all", function () {
                    if (showAll) {
                        $(this).iCheck("check");
                        modal.find(".ev-time").hide().find("#Start").val("9:00 AM").end().find("#End").val("9:30 AM");
                        $.uniform.update(".uniform");
                        showAll = false;
                    } else {
                        $(this).iCheck("uncheck");
                        modal.find(".ev-time").show();
                        showAll = true;
                    }
                });
                modal.on("change", "#Start", function () {
                    validateTime(this.value);
                });

                modal.on("change", ".js-start-date", function () {
                    var minDate = $(this).val();
                    modal.find(".js-end-date").datetimepicker('setStartDate', $.fullCalendar.formatDate(new Date(minDate), "M/d/yyyy"));
                });
                modal.find(".js-uncheck").iCheck("uncheck");
                modal.modal("show");
            }

        });
    });



