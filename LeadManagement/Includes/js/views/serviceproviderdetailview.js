define(["mustache", "uimanager", "addonmanager", "api", "modals/serviceprovider-manager", "backbone", "star-rating"], 
    function (Mustache, UIManager,AddonManager, api, serviceProviderManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("contactContext", null);
                api.setViewCache("idServiceProvider", options.id);
                me.render(options);
            });
           
           
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "serviceproviderdetail", data: $.extend({}, { isAdmin: api.getUserType() == "Broker" }, options) }));
            this.loadServiceProviderData();
            UIManager.formatView(this);

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "editServiceProvider",
            "click #toolBar #btn_delete": "deleteServiceProvider",
            "click .js-add-review": "reviewProvider",
            "click .js-more-reviews": "moreReviews"
        },
        deleteServiceProvider: function () {
            var modal = UIManager.loadModal('modal-confirmation', { title: "Confirm", what: 'service provider' }, {}, function (formData, modalComplete) {
                api.deleteServiceProvider({ idServiceProvider: api.getViewCache("idServiceProvider")}, function (response) {
                    UIManager.promptResult(response, "Remove Service Provider");
                    if (response.Status) {
                        window.setTimeout(function () { UIManager.navigateTo("ServiceProviderManager") }, 1000);
                    }

                });
            });
            modal.modal("show");
        },
        loadServiceProviderData: function () {
            var me = this;

            api.getServiceProvider({ idserviceprovider: api.getViewCache("idServiceProvider") }, function (response) {
                if (response.Status) {
                    var result = response.Data.serviceProvider;
                   
                    //we keep the original data for lookup
                    api.setViewCache("serviceProviderContext", result);
                    var extraInfo = [];

                    try {
                        if (result.ExtraInfo)
                            extraInfo = JSON.parse(result.ExtraInfo);
                    } catch (err) {
                        // potential ExtraInfo serialization bug
                        // ignore all Extrainfo.
                    }
                    try {
                        $.each(extraInfo, function (ind, control) {
                            switch (control.control) {
                                case "phone":
                                    {
                                        result.ExtraInfoPhones = $.grep(extraInfo, function (o) {
                                            return o.control == "phone";
                                        });
                                        $.each(result.ExtraInfoPhones, function (i, ele) {
                                            ele.ptDisplay = function () {
                                                return function (val, render) {
                                                    switch (render(val)) {
                                                        case "0":
                                                            {
                                                                return "Mobile";
                                                            }
                                                        case "1":
                                                            {
                                                                return "Home";
                                                            }
                                                        case "2":
                                                            {
                                                                return "Work";
                                                            }
                                                        default:
                                                            return "Phone";
                                                    }
                                                };
                                            };
                                        });
                                    }
                                case "email":
                                    {
                                        result.ExtraInfoEmails = $.grep(extraInfo, function (o) {
                                            return o.control == "email";
                                        });

                                        break;
                                    }
                                case "address":
                                    {
                                        //TODO: add function to render the address nicely 
                                        //if some of the address values are missed 
                                        result.ExtraInfoAddresses = $.grep(extraInfo, function (o) {
                                            return o.control == "address";
                                        });
                                        $.each(result.ExtraInfoAddresses, function (i, ele) {
                                            ele.displayAddress = "";
                                            var temp = [];
                                            temp.push(ele.address1);
                                            temp.push(ele.address2);
                                            temp.push(ele.city);
                                            temp.push(ele.state + " " + ele.zip);
                                            temp.push(ele.country);
                                            //remove empty or undefined
                                            temp = temp.filter(function (e) {
                                                return e.trim();
                                            });
                                            ele.displayAddress = temp.join(", ");
                                        });

                                        break;
                                    }
                                case "other":
                                    {
                                        result.ExtraInfoOther = $.grep(extraInfo, function (o) {
                                            return o.control == "other";
                                        });
                                        break;
                                    }
                                default:
                                    {
                                        //add here user created extra info
                                        break;
                                    }
                            }
                        });
                    } catch (e) {
                        console.log(e);
                        console.log(extraInfo);
                    }

                    result.displayName = function () {
                        return function (val, render) {
                            return render(val) ? render(val) : "[no name]";
                        };
                    };
                    
                    var html = UIManager.getTemplate({ path: "misc/", template: "serviceprovider", data: result });
                    $("#dataProvider").html(html).find(".tip").tooltip();
                }
            });

            api.getServiceProviderReviews({ idserviceprovider: api.getViewCache("idServiceProvider") }, function (response) {
                
                var reviews = response.Data.serviceProviderReviews;
                if (reviews != '') {
                    $(".js-review-box").attr("visible", true);
                    me.buildReviewsHtml(reviews);
                    me.buildAverageRating(reviews);
                    me.limitReviews(reviews);
                }
            });
        },

        editServiceProvider: function (e) {
            var id = api.getViewCache("idServiceProvider");
            var loadServiceProviderData = $.proxy(this.loadServiceProviderData, this);
            serviceProviderManager.showEditServiceProviderEditor(id, loadServiceProviderData);
        },

        buildAverageRating: function (reviews) {
            var counter = 0, sum = 0, average = 0, percent = 0;
            for (i = 0; i < reviews.length; i++) {
                counter += 1;
                sum += Number(reviews[i].Rating);
            }

            //average = Math.round((sum/counter) * 10) / 10;
            average = Math.round((sum / counter) * 2) / 2;
            percent = average * 20;

            $(".js-rating-stars").css("width", percent + '%');
            $(".js-ratings-number").html('(' + counter + ')');
            $(".js-ratings-summary").html(average + ' out of 5 stars');

            var starBreakdownHtml = "";
            
            for (var starCounter = 5; starCounter > 0; starCounter-- ) {
                var starPercent = 0;
                var nStars = reviews.filter(function (r) {
                    return r.Rating == starCounter;
                });
                if (nStars.length) {
                    starPercent = Math.round((nStars.length * 100) / counter);
                }
                //TODO: This bar is a disaster! Radu...
                //var bar = '<div class="progress-bar progress-blue" data-percent="' + starPercent + '" style="width: ' + starPercent + '%"></div>'
                starBreakdownHtml += "<div>" + starCounter + " star -  " + starPercent + " %</div>";
            }
            
            $(".js-ratings-star-breakdown").html(starBreakdownHtml);

        },

        buildReviewsHtml: function (reviews) {
            $(".js-more-container").before(Mustache.render($("#tpl_reviews").html(), { "reviews": reviews }));
        },

        moreReviews: function () {
            $(".js-review-row").attr("visible", true);
            $(".js-more-container").hide();
        },

        limitReviews: function (reviews) {
            var row = $(".js-review-row");
            var n = 4; //maximum visible number of reviews on load
            if (reviews.length > n) {
                $(".js-more-container").show();
                for (i = 0; i < n; i++) {
                    $(row[i]).attr("visible", true);
                };
                for (i = n; i < reviews.length; i++) {
                    $(row[i]).attr("visible", false);
                }
            } else {
                row.attr("visible", true);
            }
        },

        reviewProvider: function () {
            var id = api.getViewCache("idServiceProvider");
            var loadServiceProviderData = $.proxy(this.loadServiceProviderData, this);
            serviceProviderManager.addReview(id, loadServiceProviderData);
            return false;
        }
    });
});