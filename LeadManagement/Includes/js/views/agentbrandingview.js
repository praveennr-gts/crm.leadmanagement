define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/agent-print", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config, agentPrint) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("IdAppUser", options.UserDetail.IdAppUser);
                api.setViewCache("enableAgentContactGroup", (api.getUserType() == "Broker" || config.enableAgentContactGroup) );
                api.setViewCache("selectedContacts", []);
                me.render(options);
            });
            api.setViewCache("adminMode", options.AdminMode);
            api.setViewCache("idWebsite", options.UserDetail.IdWebsite);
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
            "click .js-agent-print": "openAgentPrintModal",
            "click .js-delete-document": "deleteDocument",
            "click .js-edit-document": "openAgentPrintModal"
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "agentbranding"}));
            UIManager.formatView(this);

            this.showAgentDocuments();

            var callback = function (result) {
                var agents = $.extend(true, [], result);
                var data = [];

                for (var i = 0; i < agents.length; i++) {
                    data.push({ id: agents[i].IdAgent, text: agents[i].AgentNameFirst + ' ' + agents[i].AgentNameLast });
                };
                api.setViewCache("agentsDataArray", agents);
                api.setViewCache("agentsNameArray", data);
            };
            api.getAgentsAllFields(callback);

            api.getAgentContactInfo({}, function (response) {
                if (response.Status) {
                    api.setViewCache("currentAgentData", response.Data.agentContactInfo);
                }
            });
        },

        showAgentDocuments: function () {
            var documentData = UIManager.getTemplate({ path: "misc/", template: "agentdocuments", data: '' });
            $(".js-agent-documents").html(documentData);

            $(".js-agent-documents").find("table").DataTable({
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No agent documents found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "t<\"table-footer\"ip>",
                "bPaginate": false,
                "pageLength": 5,
                "ajax": function (data, callback) {
                    api.getAgentDocuments({}, function(response){
                        var result = [];
                        if (response.Status) {
                            for (i=0; i<response.Data.listingDocuments.length; i++){
                                if (api.getViewCache("IdAppUser") == response.Data.listingDocuments[i].IdAppUser){
                                    result.push(response.Data.listingDocuments[i]);
                                }
                            };
                            api.setViewCache("agentDocuments", result);
                            callback({ "data": result });
                        }
                 });
                },
                "columns": [
                    { "data": "DocumentName" },
                    { "data": "IdDocumentType" },
                    { "data": "DateCreated"},
                    { "data": null,  }
                ],
                "columnDefs": [
                    { "className": "actions-wrap", "orderable": false, "targets": [3] }
                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(0)', nRow).html(aData.DocumentName);
                    var html = '<button class="tip btn btn-green js-edit-document" title="Edit" data-id="' + aData.IdDocument + '"><i class="icon-edit"/></button>' +
                               '<button class="tip btn btn-red js-delete-document" title="Delete" data-id="' + aData.IdDocument + '"><i class="icon-trash"></i></button>';
                                         
                    var type = 'Print';
                   
                    $('td:eq(1)', nRow).html(type);
                    $('td:eq(3)', nRow).html(html);
                },
                "footerCallback": function (thead, data, start, end, display) {
                    $(".js-document-count").html(display.length);
                }
            });
        },

        getDocumentData: function (e) {
            var id = $(e.currentTarget).data("id"), obj;
            obj = void 0 != id ? api.getViewCache("agentDocuments").filter(function (i) {
                return i.IdDocument == $(e.currentTarget).data("id") ? i : void 0
            })[0] : void 0;
            return obj;
        },

        openAgentPrintModal: function(e){
            var documentData = $.proxy(this.getDocumentData, this);
            agentPrint.render(($(e.currentTarget).attr("title") == "Edit"), documentData(e));
            return false;
        },

        deleteDocument: function (e) {
            api.deleteAgentDocument({ iddocument: $(e.currentTarget).data('id') }, function (data) {
                if (data.Status) {
                    Growl.success({ title: "Success", text: data.Message });
                } else {
                    Growl.error({ title: "Error", text: data.Message });
                };
                //update listing documents table
                var oTable = $(".js-agent-documents table").DataTable();
                oTable.ajax.reload();
            });
            
        }
    });
});



