define(["mustache", "uimanager", "api", "modals/serviceprovider-manager", "backbone", "star-rating"], function (Mustache, UIManager, api, serviceProviderManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            api.setViewCache("contactContext", null);
            api.setViewCache("idServiceProvider", options.id);
            this.render(options);
        },

        render: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "serviceproviderdetail", data: options }));
            this.loadServiceProviderData();
            UIManager.formatView(this);

            return this;
        },

        events: {
            "click #toolBar #btn_edit": "editServiceProvider",
            "click .js-add-review": "reviewProvider",
            "click .js-more-reviews": "moreReviews"
        },
        
        loadServiceProviderData: function () {
            var me = this;
            
            api.getServiceProvider({ idserviceprovider: api.getViewCache("idServiceProvider") }, function (response) {
                if (response.Status) {
                    var result = response.Data.serviceProvider;
                    console.log(result);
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
                    console.log(result);
                    var html = UIManager.getTemplate({ path: "misc/", template: "serviceprovider", data: result });
                    $("#dataProvider").html(html).find(".tip").tooltip();
                }
            });

            api.getServiceProviderReviews({ idserviceprovider: api.getViewCache("idServiceProvider") }, function (response) {
                console.log(response);
                var reviews = response.Data.serviceProviderReviews;
                if (reviews != ''){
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

        buildAverageRating: function(reviews){
            var counter = 0, sum = 0, average = 0, percent = 0;
            for (i=0; i<reviews.length; i++){
                counter += 1;
                sum += Number(reviews[i].Rating);
            }

            //average = Math.round((sum/counter) * 10) / 10;
            //average = Math.round(sum/counter);
            average = Math.round((sum/counter) * 2)/2;
            percent = average * 20;

            $(".js-rating-stars").css("width", percent + '%');
            $(".js-ratings-number").html('('+ counter +')');
            $(".js-ratings-summary").html(average + ' out of 5 stars');
        },

        //TODO:rdumitrescu move html to a template
        buildReviewsHtml: function(reviews){
            var html = '';
            for (i=0; i<reviews.length; i++){
                var date = reviews[i].DateCreated.substr(0,reviews[i].DateCreated.indexOf(' '));
                html += '<tr class="review-row js-review-row" visible="false">' +
                    '<td>' + 
                        '<div>'+ reviews[i].Comments +'</div>' +
                        '<div class="review-date">By John Doe on '+ date +'</div>' + 
                        //TODO:rdumitrescu add real name
                    '</td>' +
                    '<td class="star-td">' +
                        '<div class="star-rating rating-xss rating-active average-rating">' +
                            '<div class="rating-container rating-gly-star" data-content="">' +
                                '<div class="rating-stars blue rating-star__custom" data-content="" value="'+ reviews[i].Rating +'"></div>'  +
                            '</div>' +
                        '</div>' +
                    '</td>' +
                '</tr>';
            }
            $(".js-more-container").before(html);
        },

        moreReviews: function(){
            $(".js-review-row").attr("visible", true);
            $(".js-more-container").hide();
        },

        limitReviews: function(reviews){
            var row = $(".js-review-row");
            var n = 4; //maximum visible number of reviews on load
            if (reviews.length > n){
                $(".js-more-container").show();
                for (i=0; i<n; i++){
                    $(row[i]).attr("visible", true);
                };
                for (i=n; i<reviews.length; i++){
                    $(row[i]).attr("visible", false);
                }
            } else {
                row.attr("visible", true);
            }
        },

        reviewProvider: function (){
            var id = api.getViewCache("idServiceProvider");
            var loadServiceProviderData = $.proxy(this.loadServiceProviderData, this);
            serviceProviderManager.addReview(id, loadServiceProviderData);
            return false;
        }
    });
});