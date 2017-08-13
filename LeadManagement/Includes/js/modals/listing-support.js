define(["uimanager", "api", "config", "mustache", "modules/multiselect-block", "backbone"], function (UIManager, api, config, Mustache, MultiSelectBlock) {

    //how to pass jsonsections and listing to each model
    var jsonSections = [{ "title": "Book Photography", "id": "bookphotography", "imageUrl": "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=B&ImageURL=http%3A%2F%2Fmedia.istockphoto.com%2Fphotos%2Fyoung-man-using-dslr-camera-picture-id499022574%3Fk%3D6%26m%3D499022574%26s%3D170667a%26w%3D0%26h%3DswlVpKDQhXASjlPJ2YGH2ONPc-pSnAq2xEcCmYD9hpE%3D" },
                { "title": "Request eBlast", "id": "digitaleblast", "imageUrl": "http://media.istockphoto.com/photos/internet-email-picture-id478433886?k=6&m=478433886&s=170667a&w=0&h=fivegc0276LvACl3oDIZ8n8FeQvx_m2bp744dAxAEmU=" },
                { "title": "Request Digital Advertising", "id": "advertising", "imageUrl": "http://media.istockphoto.com/photos/modern-business-workplace-picture-id512115648" },

                { "title": "Book Floorplans", "id": "bookfloorplans", "imageUrl": "http://media.istockphoto.com/photos/black-and-white-drawing-of-a-floor-plan-picture-id139902535" },
                { "title": "Request PostCard", "id": "postcard", "imageUrl": "http://i.istockimg.com/file_thumbview_approve/45451796/6/stock-illustration-45451796-vector-set-of-vintage-style-post-stamps.jpg" },
                { "title": "Request Staging", "id": "staging", "imageUrl": "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=B&ImageURL=http://media.istockphoto.com/photos/apartment-interior-picture-id470012924" },

                { "title": "QuickListing", "id": "quicklisting", "imageUrl": "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=B&ImageURL=http://media.istockphoto.com/photos/person-looking-for-places-to-stay-on-digital-tablet-app-picture-id515968676" },
                { "title": "Request Print Advertising", "id": "printadvertising", "imageUrl": "http://media.istockphoto.com/photos/two-tall-white-rollup-banners-on-a-white-background-picture-id466308172" },
                { "title": "Request Marketing Meeting", "id": "marketingmeeting", "imageUrl": "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=B&ImageURL=http://media.istockphoto.com/photos/business-deal-picture-id486445917" }

    ];


    return Backbone.View.extend({
        el: '#content-listingsupport',
        initialize: function (options) {
            //we will pass listind data
            //should we create sections here or should we pass them? how generic should we go with this sub-view?
            this.data = options;
            this.render();
        },
        events: {
            "click .js-next, .js-back": "moveToStep",
            "click .datetime": "selectDateTime",
            "click .template": "selectTemplate",
            "click .js-save-edit": "save"
        },
        save: function () {
            var data = this.data;
            var allfields = [];
            var selectedAllBlocks = this.arrBlocks.filter(function (ele) {
                return ele.selected;
            });
            for (var i = 0; i < selectedAllBlocks.length; i++) {
                var title = jsonSections.filter(function (section) {
                    return section.id == selectedAllBlocks[i].data["id"];
                })[0].title;
                allfields.push(title);

            }
            var templates = [];
            var selectedTemplates = this.$el.find(".template.selected");
            for (var i = 0; i < selectedTemplates.length; i++) {
                templates.push($(selectedTemplates[i]).data("value"));
            }

            var datetimes = [];
            var dateTimes = this.$el.find(".datetime.selected");
            for (var j = 0; j < dateTimes.length; j++) {
                datetimes.push($(dateTimes[j]).data("value"));
            }

            var formData = this.$el.find("form").serializeObject();

            var advertising = formData["Request Digital Advertising"] ? formData["Request Digital Advertising"] : null;
            if (advertising && typeof (advertising) == "object") advertising = advertising.join(";");


            var quicklisting = formData["QuickListing"] ? formData["QuickListing"] : null;
            if (quicklisting && typeof (quicklisting) == "object") quicklisting = quicklisting.join(";");


            var requestData = $.extend({}, {
                "allselected": allfields.join(", "),
                "advertising": advertising,
                "quicklisting": quicklisting,
                "postcard": formData["Request PostCard"] ? formData["Request PostCard"] : null,
                "templates": templates.length>0 ? templates.join(";"):null,
                "copyforeblast": formData["Copy for EBlast"] || null,
                "bookphotography": datetimes.length>0?datetimes.join(";") : null,
                "IdMLS": data.listing["IdMLS"]
            });
            
            console.log(requestData);
            
            api.requestListingSupport(requestData, function (response) {
                $("body").trigger("listingsupport.requestListingSupportResult", [response]);
            });
        },

        selectDateTime: function (e) {
            var ele = $(e.currentTarget);
            if (ele.hasClass("selected")) {
                ele.removeClass("selected");

            } else {
                ele.addClass("selected");

            }
        },
        selectTemplate: function (e) {
            var ele = $(e.currentTarget);
            if (ele.hasClass("selected")) {
                ele.removeClass("selected");
            } else {
                ele.addClass("selected");
            }
        },
        moveToStep: function (e) {
            var step = e ? $(e.currentTarget).data("step") : 1;
            if (step == 1) {
                this.$el.find(".js-next").attr("disabled", true);
                this.$el.find(".js-save-edit").addClass("js-next").removeClass("js-save-edit").html("Next");
                this.$el.find(".js-back").attr("disabled", true);
                this.$el.find(".wrapper-multiselect-detail > div").hide();
                this.$el.find(".wrapper-multiselect").show();
                $("body").trigger("listingsupport.navigate", [{ StepTitle: "Listing Support - Step 1: Select From Support Menu"}]);

            } else if (step == 2) {

                this.$el.find(".wrapper-multiselect").hide();
                this.$el.find(".js-next").addClass("js-save-edit").removeClass("js-next").html("Submit");
                this.$el.find(".js-back").attr("disabled", false);
                this.$el.find(".template").removeClass("selected");
                this.$el.find(".datetime").removeClass("selected");
                this.$el.find(".icheck").prop('checked', false);
                this.$el.find(".icheck").iCheck('update');
                this.$el.find(".wrapper-multiselect-detail > div").hide();

                for (var i = 0; i < this.arrBlocks.length; i++) {
                    if (this.arrBlocks[i].selected) {

                        this.$el.find(".wrapper-multiselect-detail #" + this.arrBlocks[i].id).show();
                    }
                }
                $("body").trigger("listingsupport.navigate", [{ StepTitle: "Listing Support - Step 2: Request Different Items!"}]);
            }
        },
        render: function () {
            this.$el.html(UIManager.getTemplate({ path: "misc/", template: "listingsupport", data: this.data }));
            
            this.arrBlocks = [];
            var wrapper = this.$el.find(".wrapper-multiselect");
            var wrapperDetail = this.$el.find(".wrapper-multiselect-detail");

            for (var i = 0; i < jsonSections.length; i++) {
                var block = new MultiSelectBlock(jsonSections[i]);
                wrapper.append(block.$el);
                this.arrBlocks.push(block);
            }

            this.moveToStep();

            wrapperDetail.find('.icheck').iCheck({
                checkboxClass: 'icheckbox_flat-aero',
                radioClass: 'iradio_flat-aero'
            });
            var me = this;
            $("body").on("listingsupport.selectBlock", function (e, id) {
                var selectedBlocks = me.arrBlocks.filter(function (ele) {
                    return ele.selected;
                });

                if (selectedBlocks.length > 0)
                    me.$el.find(".js-next").attr("disabled", false);
                else
                    me.$el.find(".js-next").attr("disabled", true);
            });
            return this;
        }
    });

});