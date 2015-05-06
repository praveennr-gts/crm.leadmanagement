define(["mustache", "uimanager", "api", "star-rating"], function (Mustache, UIManager, api) {
    var serviceManager = {};
    var templatesLoaded = false;


    serviceManager.showAddServiceProviderEditor = function (modalOptions, callback) {
        loadExtraInfoTemplates();

        var modalCallback = function (formData, modalComplete) {
            var newServiceProvider = $("#contactDetails");
            var info = getContactInfo(newServiceProvider);
            formData = $.extend(formData, { "extraInfo": JSON.stringify(info) });
            api.addServiceProvider(formData, function (result) {
                modalComplete(result);
                console.log(result);
                if (callback) callback(formData, result);
            });

        };
        modalLoad(modalOptions, modalCallback, []);

    };

    serviceManager.showEditServiceProviderEditor = function (id, callback, options) {

        loadExtraInfoTemplates();

        api.getServiceProvider({ idServiceProvider: id }, function (response) {
            if (response.Status) {
                var serviceProvider = response.Data.serviceProvider;
                var extraInfo = [];
                try {
                    if (serviceProvider.ExtraInfo)
                        extraInfo = JSON.parse(serviceProvider.ExtraInfo);
                } catch (err) {
                    // potential ExtraInfo serialization bug
                    // ignore all Extrainfo.
                }

                var modalCallback = function (formData, modalComplete) {
                    var contactDetails = $("#contactDetails");
                    var info = getContactInfo(contactDetails);
                    //if (formData.submittype == "delete") {
                    //    api.deleteServiceProvider({ "idServiceProvider": id }, function (result) {
                    //        modalComplete(result);
                    //        if (result.Status)
                    //            if (callback) callback(formData, event);
                    //    });

                    //} else {
                    formData = $.extend(formData, { "idserviceprovider": id, "extraInfo": JSON.stringify(info) });
                    console.log(formData);
                    api.updateServiceProvider(formData, function (result) {
                        if (result.Status) {
                            if (callback) callback(formData, result);
                        }
                        modalComplete(result);
                    });
                    //}
                };

                var modalOptions = {
                    title: "Edit Service Provider",
                    "Name": serviceProvider.Name,
                    "Email": serviceProvider.Email,
                    "Phone": serviceProvider.Phone,
                    "Company": serviceProvider.Company,
                    "IdServiceProviderCategory": serviceProvider.IdServiceProviderCategory
                };

                modalLoad(modalOptions, modalCallback, extraInfo);
            }
        });
    };

    serviceManager.addReview = function (id, callback, options) {
        var modalCallback = function (formData, modalComplete) {
            var contactDetails = $("#reviewDetails");
            var info = getReviewInfo(contactDetails);

            formData = $.extend(formData, { "idserviceprovider": id }, info);
            if (formData["rating"] == "0") {
                $("#rating-label").validationEngine('showPrompt', 'Not Rated - Please select at least one star.', 'load');
                return;
            }
            api.reviewServiceProvider(formData, function (result) {
                if (result.Status) {
                    if (callback) callback(formData, result);
                }
                modalComplete(result);
            });
        };

        var modalOptions = {
            title: "Add Review"
        };

        reviewModalLoad(modalOptions, modalCallback);
    };

    //private 
    function loadExtraInfoTemplates() {
        //load only once
        if (!templatesLoaded) {
            var templates = UIManager.getTemplate({ path: "misc/", template: "extrainfo" });
            $("body").append(templates);
            templatesLoaded = true;
        }
    };

    function reviewModalLoad(modalOptions, modalCallback) {
        var modal = UIManager.loadModal('modal-review', {}, modalOptions, modalCallback, true);
        if (!modal.loaded) {
            modal.on("click.addMode", ".btn-add", function () {
            });
            var el = $('#rating-input');
            el.rating({
                min: 0,
                max: 5,
                step: 1,
                size: 'xs',
                showClear: true
            });
            el.on('rating.change', function () {
                console.log("Number of stars is:" + $(this).val());
            });
        };

        modalInit(modal, {});

        modal.modal("show");
    };

    function modalLoad(modalOptions, modalCallback, extraInfo) {

        modalOptions = $.extend({
            "Name": "",
            "Email": "",
            "Phone": "",
            "IdServiceProviderCategory": 0,
            "Company": "",
            "title": "Add Service Provider"
        }, modalOptions);


        api.getServiceProviderCategories({ forcerefresh: true }, function (data) {
            var modal = UIManager.loadModal('modal-serviceprovider', { "serviceprovidercategory": data }, modalOptions, modalCallback, true);
            if (!modal.loaded) {
                modal.on("click.addMode", ".btn-add", function () {
                    var form = $(this).closest(".form-group");
                    var template = "#tpl_" + $(this).data("field");
                    form.append(Mustache.render($(template).html(), {})).find(".uniform").uniform();
                    if (form.find(".extra").length > 0) form.find(".btn-delete").show();
                    if (form.hasClass("deleting")) {
                        form.find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                    }
                });

                modal.on("click.deleteMode", ".btn-delete", function () {
                    var form = $(this).closest(".form-group");
                    if (!form.hasClass("deleting")) {
                        $(this).removeClass("btn-red").addClass("btn-green").find("i").removeClass("icon-pencil").addClass("icon-ok");
                        form.addClass("deleting").find(".icon-remove-sign").show().end().find(".edit").css("width", "90%");
                    } else {
                        $(this).removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
                        form.removeClass("deleting").find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
                    }
                });

                modal.on("click.deleteCell", ".icon-remove-sign", function () {
                    var form = $(this).closest(".form-group");
                    if (form.find(".extra").length == 1)
                        form.removeClass("deleting").find(".btn-delete").hide().removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");

                    $(this).closest(".extra").remove();
                });
            }

            modalInit(modal, extraInfo);

            modal.modal("show");
        });

    };

    function modalInit(modal, extraInfo) {
        modal.find(".btn-green").removeClass("btn-green").addClass("btn-red").find("i").removeClass("icon-ok").addClass("icon-pencil");
        modal.find(".deleting").removeClass("deleting").end().find(".btn-delete").hide();
        modal.find(".extra").remove();
        try {
            $.each(extraInfo, function (ind, ele) {
                ele.ptSelected = function () {
                    return function (val) {
                        return (ele.phonetype == val) ? "selected" : "";
                    };
                };
                var template = $("#tpl_" + ele.control).text();
                var html = Mustache.render(template, ele);
                modal.find(".btn-add[data-field='" + ele.control + "']").closest(".form-group").append(html).find(".uniform").uniform().end().find(".btn-delete").show();
            });

        }
        catch (err) {
            console.log(err);
        }

        if (modal.find(".address").length === 0) {
            modal.find(".btn-add[data-field='address']").trigger("click");
            modal.find(".btn-add[data-field='address']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
        }

        if (modal.find(".other").length === 0) {
            modal.find(".btn-add[data-field='other']").trigger("click");
            modal.find(".btn-add[data-field='other']").closest(".form-group").find(".btn-delete").hide().end().find(".icon-remove-sign").hide().end().find(".edit").css("width", "100%");
        }
    };

    function getContactInfo(newContact) {
        var info = [];

        newContact.find(".phone").each(function () {
            var control = $.extend($(this).serializeObjectById(), { "control": "phone" });
            if (control.phonenumber)
                info.push(control);
        });

        newContact.find(".email").each(function () {
            var control = $.extend($(this).serializeObjectById(), { "control": "email" });
            if (control.email)
                info.push(control);
        });

        newContact.find(".address").each(function () {
            var address = $.extend($(this).serializeObjectById(), { "control": "address" });

            //Save address only if there is at least one address field set
            if (address.address1 || address.address2 || address.city || address.state || address.zip || address.country) {

                info.push(address);
                info.filter(function (a) {
                    return a;
                });

            }
        });

        /*newContact.find(".other").each(function () {
        var other = $.extend($(this).serializeObjectById(), { "control": "other" });
            
        if (other.review !== '') {
        other.rating = other.rating || "0";
        info.push(other);
        }
        });*/

        return info;
    };

    function getReviewInfo(newContact) {
        var review = newContact.serializeObjectById();
        //do not save any of the empty controls
        review.rating = review.rating || "0";
        review.comments = review.review || "N/A";

        return review;
    };

    return serviceManager;
});
