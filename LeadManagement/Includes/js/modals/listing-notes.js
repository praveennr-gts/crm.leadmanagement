define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var notesManager = {};

    notesManager.render = function (parentNode, options) {
        notesManager.IdListing = options.idListing;
        notesManager.Permissions = options.permissions;
        notesManager.renderNotes(parentNode.find("#Notes"));        
    };

    notesManager.showAddEditNotes = function (defaults, callback) {
        var modal = UIManager.loadModal('modal-listing-notes',{ "title": defaults.title }, defaults, callback);
        modal.modal("show");
    };

    notesManager.showAddNote = function () {
        var defaults = { "title": "Add Listing Note", "note": "" };
        var callback = function (formData, modalComplete) {
            formData = $.extend(formData, { idListing: notesManager.IdListing });

            api.addListingNote(formData, function (result) {
                modalComplete(result);
                notesManager.renderNotes($("#Notes"));
            });
        };

        notesManager.showAddEditNotes(defaults, callback);
    };

    notesManager.deleteNote = function (id) {
        var data = $.grep(api.getViewCache("notesContext"), function (ele) {
            return ele.IdNote == id;
        });        
        var modal = UIManager.loadModal('modal-confirmation', { title: "Delete Note", what: 'note' }, {}, function (formData, modalComplete) {
            formData = $.extend(formData, { idNote: id });
            api.deleteListingNote(formData, function (result) {
                modalComplete($.extend(result,{title:"Delete note!"}));
                notesManager.renderNotes($("#Notes"));
            });
        });
        modal.modal("show");
       
    };

    notesManager.editNote = function (id) {
        var data = $.grep(api.getViewCache("notesContext"), function (ele) {
            return ele.IdNote == id;
        });
        var defaults = { "title": "Edit Note", "note": data[0].Note };

        var callback = function (formData, modalComplete) {

            
                formData = $.extend(formData, { idNote: id });
                api.updateListingNote(formData, function (result) {
                    modalComplete(result);
                    notesManager.renderNotes($("#Notes"));
                });
            

        };
        notesManager.showAddEditNotes(defaults, callback);
    };

    notesManager.renderNotes = function (currentNode) {

        if (notesManager.Permissions != PermissionsEnum.FULL) {
            currentNode.html("");
        } else {
            api.getAgentsAllFields(function (agents) {
                api.getListingNotes({ idlisting: notesManager.IdListing }, function (response) {
                    //console.log(response);
                    if (response.Status) {
                        var result = response.Data.listingNotes;
                        $.each(result, function (ind, note) {
                            var createdBy = agents.filter(function (agent) {
                                return agent.IdAgent == note.IdAgent;
                            });
                            if (createdBy.length > 0) {
                                note["CreatedBy"] = createdBy[0].AgentNameFirst + ' ' + createdBy[0].AgentNameLast;
                                note["AgentPhoto"] = createdBy[0].AgentPhoto;

                            }else {
                                note["CreatedBy"] = "Admin";
                                note["AgentPhoto"] = '';
                                
                            }

                            note["IsNoteAuthor"] = (api.getIdUser() == note.IdAgent);
                            console.log(note["IsNoteAuthor"]);
                            console.log(api.getIdUser());
                            console.log(note.IdAgent);
                        })
                        api.setViewCache("notesContext", result);
                        //var eof = response.Data.eof;
                        var context = {
                            notes: result
                        };
                        currentNode.html((UIManager.getTemplate({ path: "misc/", template: "notes", data: context })));
                    }

                });
            });
        }

    };

    return notesManager;
});