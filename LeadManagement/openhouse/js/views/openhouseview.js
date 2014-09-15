define(["uimanager", "api", "backbone"], function (UIManager, api) {

    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
            api.setViewCache("selectedListingIds", []);
        },
        events: {
            "click .icheck": "toggleCheck",
            "click .registerLead": "register",
            "click #btn_register": "registerForOpenHouseListings"
        },
        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "openhouse", data: options }));
            UIManager.formatView(this);

            api.getOpenHouseListings({}, function (result) {
                api.setViewCache("listingsLookup", result);
                var listinghtml = UIManager.getTemplate({ path: "misc/", template: "listing", data: { Listings: result} });
                $("#dataListing").html(listinghtml);
                //TODO: wuestion - do we need leads? or we can prevent creating duplicates by looking up? will we prevent from 
                //TODO: what if the user is a lead already?...
                api.getLeads({}, function (leads) {
                    api.setViewCache("leads", leads);
                    UIManager.loadModal('modal-register-lead', { "title": "Open House Registragion Form", leads: leads });
                    UIManager.loadModal('modal-lead', { "title": "Open House Registragion Form", leads: leads });
                });
                //UIManager.loadModal('modal-lead', { "title": "Register"});
                //make sure to remove the leads dropdown if we will not select from existings
                return this;
            });


        },
        updateCount: function () {
            $(".sel-counter").html(api.getViewCache("selectedListingIds").length);
            if (api.getViewCache("selectedListingIds").length > 0) {
                $(".action-nav-button").removeClass("btn-disabled");
                $(".sel-counter").removeClass("label-default").addClass("label-success");
            } else {
                $(".action-nav-button").addClass("btn-disabled");
                $(".sel-counter").addClass("label-default").removeClass("label-success");
            }
        },
        registerForOpenHouseListings: function () {
            var listingsInfo = $.grep(api.getViewCache("listingsLookup"), function (listing) {
                return $.inArray(listing.IdListing, api.getViewCache("selectedListingIds")) > -1;
            });
            if (listingsInfo.length > 0) {


                var idRecords = $.map(listingsInfo, function (listing) {
                    return listing.IdListing;
                });
                var propThumbnails = $.map(listingsInfo, function (listing) {
                    return listing.PropertyThumbnail;
                });
                var seoUrls = $.map(listingsInfo, function (listing) {
                    return listing.SeoURL;
                });
                var titles = $.map(listingsInfo, function (listing) {
                    return listing.AddressDisplay;
                });
                console.log(idRecords.join(","));
                console.log(propThumbnails.join(","));
                console.log(seoUrls.join(","));
                console.log(titles.join(","));

                //TODO: can we rely on the order of each mapped result -  should we pass all the extra data from listings
                //TODO: or should we query endeca to get listings for thumbnail, title, seourl data?
                var modal = UIManager.getModal(
                        'modal-lead',
                        { "Name": "", "Email": "", "Phone": "", "Comments": "", idLead: "" },
                        function (formData, modalComplete) {
                            var params = $.extend({}, formData, { idrecords: idRecords.join(","),
                                propertythumbnails: propThumbnails.join(","),
                                titles: titles.join(","),
                                seoUrls: seoUrls.join(",")
                            });
                            console.log(params);
                            api.createOpenHouseLeadListings(params, function (data) {
                                modalComplete(data);
                            });
                        });
                modal.modal("show");
                modal.find(".uniform").uniform();


                modal.on("change", "select[name='IdLead']", function () {
                    var idlead = $(this).val();
                    var leadInfo = $.grep(api.getViewCache("leads"), function (lead) {
                        return lead.IdLead == idlead;
                    });
                    modal.find("input[name='Name']:first").val(leadInfo[0].Name);
                    modal.find("input[name='Email']:first").val(leadInfo[0].Email);
                    modal.find("input[name='Phone']:first").val(leadInfo[0].Phone);
                });

            }
        },
        register: function (e) {
            var idlisting = $(e.currentTarget).data("id");
            var listingInfo = $.grep(api.getViewCache("listingsLookup"), function (listing) {
                return listing.IdListing == idlisting;
            });

            var modal = UIManager.getModal(
                        'modal-register-lead',
                        { "Name": "", "Email": "", "Phone": "", "Comments": "", IdLead: "", lookup: "" },
                        function (formData, modalComplete) {
                            var params = $.extend({}, formData, { idrecord: idlisting,
                                propertythumbnail: listingInfo[0].PropertyThumbnail,
                                title: listingInfo[0].AddressDisplay,
                                seourl: listingInfo[0].SeoURL
                            });
                            console.log(params);
                            api.createOpenHouseLead(params, function (data) {
                                modalComplete(data);
                            });
                        });

            modal.find(".uniform").uniform();

            modal.on("click", ".btn-lookup", function () {
                modal.find("input[name='IdLead']:first").val("");
                modal.find("input[name='Name']:first").val("");
                modal.find("input[name='Email']:first").val("");
                modal.find("input[name='Phone']:first").val("");
                var lookupBy = $(this).data("by");
                var value = modal.find("input[name='lookup']:first").val();
                if (value) {
                    var leadInfo = $.grep(api.getViewCache("leads"), function (lead) {
                        switch (lookupBy) {
                            case "email":
                                return lead.Email.toLowerCase().indexOf(value.toLowerCase()) > -1 || lead.Email.toLowerCase() == value.toLowerCase();
                            case "phone":
                                //remove all spaces and non-digits and see if the phones are the same
                                return lead.Phone.replace(/[^\d]/g, '') == value.replace(/[^\d]/g, '') && lead.Phone != null && lead.Phone.replace(/[^\d]/g, '')!='';
                            case "name":
                                //lets assume we have one word only provided
                                return lead.Name.toLowerCase() == value.toLowerCase() || $.inArray(value.toLowerCase(), lead.Name.toLowerCase().split(/\s+/)) > -1;

                        }

                    });
                    if (leadInfo.length == 0) {

                        $(".search-lead").find(".form-group").html("<p>No registered clients found.</p>").end().show();
                    }
                    else {
                        var listingdata = "";
                        $.each(leadInfo, function (ind, lead) {
                            listingdata += ("<li class='lead' data-idlead='" + lead.IdLead + "'><a>" + lead.Name + "</a></li>");
                        });
                        if (listingdata.length > 0) {
                            //$(".add-lead").find("input").val("").end().hide();
                            $(".search-lead").find(".form-group").html("<ul>" + listingdata + "</ul>").end().show();
                        }
                    }

                }
            });

            modal.on("click", ".lead", function () {
                //TODO: we can actually pass all the leadINfo through data attribute...
                var idlead = $(this).data("idlead");
                var leadInfo = $.grep(api.getViewCache("leads"), function (lead) {
                    return lead.IdLead == idlead;
                });
                modal.find("input[name='IdLead']:first").val(idlead);
                modal.find("input[name='Name']:first").val(leadInfo[0].Name);
                modal.find("input[name='Email']:first").val(leadInfo[0].Email);
                modal.find("input[name='Phone']:first").val(leadInfo[0].Phone);
            });

            modal.on("click", ".btn-new", function () {
                modal.find("input[name='IdLead']:first").val("");
                modal.find("input[name='lookup']:first").val("");
                modal.find("input[name='Name']:first").val("");
                modal.find("input[name='Email']:first").val("");
                modal.find("input[name='Phone']:first").val("");
                $(".search-lead").find(".form-group").empty().end().hide();

            });
            $(".search-lead").find(".form-group").empty().end().hide();
            modal.modal("show");

        },
        toggleCheck: function (e) {
            var eleCheck = e.currentTarget;
            var id = eleCheck.id;

            eleCheck.checked ? api.getViewCache("selectedListingIds").push(id) :
                api.setViewCache("selectedListingIds", $.grep(api.getViewCache("selectedListingIds"), function (value) {
                    return value != id;
                }));

            this.updateCount();
            e.stopPropagation();
        }
    });
});