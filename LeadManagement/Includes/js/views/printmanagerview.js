define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/serviceprovider-manager", "backbone"],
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
                "click .resend": "updatePrintOrderStatus",
                "click .viewproof": "viewProof"
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "printmanager", data: data }));
                UIManager.formatView(this);

                var loadRowData = $.proxy(this.loadRowData, this);

                var oTable = this.$("#myPrintOrders table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\">t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getPrintOrders({}, function (result) {
                            if (result.Status) {
                                //here we can see if we parse javascript meta data ?
                                api.setViewCache("printOrders", result.Data.printOrders);
                                callback({ "data": result.Data.printOrders });
                            }
                        });
                    },
                    "columns": [
                    { "data": "IdPrintOrderDisplay", "width": "180px" },
                    { "data": "TransactionAmount", "width": "100px" },
                    { "data": "Date", "width": "130px" },
                    { "data": "DocumentName" },
                    { "data": null, "width": "120px" }
                    ],
                    "columnDefs": [
                    { "orderable": false, "targets": [4] },
                    { "className": "center", "targets": [4] }
                    ],
                    "order":[[2, "desc"]],
                    "rowCallback": function (nRow, aData) {
                        loadRowData(nRow, aData);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });

                $("#myPrintOrders .table-header").append('<div id="tableFilter" class="clearfix"><input type="text" placeholder="Search Document" /></div>');
                $("#tableFilter").on('keyup', 'input', function () {
                    oTable.column(3).search(this.value).draw();
                });
            },

            loadRowData: function (nRow, aData) {

                var displayStatus = "Processed";
                var cssclass = "label label-green";
                switch (aData.ProcessStatus) {

                    case 0:
                        {
                            displayStatus = "Queued";
                            cssclass = "label label-cyan";
                            break;
                        }
                    case 1:
                        {
                            displayStatus = "Processed";
                            cssclass = "label label-green";
                            break;
                        }
                    case 2:
                        {
                            displayStatus = "In Process";
                            cssclass = "label label-blue";
                            break;
                        }
                    case -1:
                        {
                            displayStatus = "Error";
                            cssclass = "label label-red";
                            break;
                        }

                }
                $('td:eq(0)', nRow).html(aData.IdPrintOrderDisplay + " <span class='"+ cssclass +"'>" + displayStatus + "</span>");
                $('td:eq(1)', nRow).html(formatMoney(aData.TransactionAmount, 2, ".", ",", "$"));
                $('td:eq(3)', nRow).html(aData.DocumentName);

                var actionhtml = "<button class='tip btn btn-blue viewproof' title='View' data-id='" + aData.IdPrintOrder + "'><i class='icon-eye-open'></i></button>";
                  // + " <button class='tip btn btn-blue resend' title='Resend' data-id='" + aData.IdPrintOrder + "'><i class=' icon-retweet'></i></button>";
                $('td:eq(4)', nRow).html(actionhtml);
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            },
            updatePrintOrderStatus: function (e) {
                var idprintorder = $(e.currentTarget).data("id");
                api.updatePrintOrderStatus({ "idprintorder": idprintorder }, function (result) {
                    if (result.Status) {
                        //reload the data in the row...
                        Growl.success({
                            title: "Resend Success",
                            text: "Successfully resend the print order"
                        });
                        $("#myPrintOrders table").DataTable().ajax.reload();
                    } else {
                        Growl.error({
                            title: "Resend Error",
                            text: "Resend Error. Please retry later."
                        });
                    }
                });
            },
            viewProof: function (e) {
                var idprintorder = $(e.currentTarget).data("id");
                var printorders = api.getViewCache("printOrders");
                var order = printorders.filter(function (ele) {
                    return ele.IdPrintOrder == idprintorder;
                });

                if (order.length > 0) {
                    var w = window.open("", 'printFlyer', "width=800, height=500, scrollbars=yes");
                    w.document.write(order[0].DocumentContent);
                }

            }

        });
    });



