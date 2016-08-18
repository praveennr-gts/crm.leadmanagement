define(["uimanager", "api", "config", "mustache", "backbone"], function (UIManager, api, config, Mustache) {
    return Backbone.View.extend({
        initialize: function (options) {
            this.data = options;
            this.selected = true;
            this.render();
        },

        render: function () {
            var template =
                '<div class="col-md-4">' +
                    '<a class="thumbnail" style="position: relative; background-image: url(\'{{{imageUrl}}}\'); background-size: cover; background-repeat: no-repeat; height: 190px;">' +
                        '<div style="text-align:center; margin: 35% auto 0"><h4 style="color:#C03331;line-height: 1.4em; font-weight: bolder;">{{title}}</h4></div>' +                        
                        '<div style="position:absolute;top: 5px;right: 5px;z-index: 100;">' +
                            '<i class="js-icon" style="font-size: 32px; color:#1E7074; "></i>' +
                        '</div>' +
                    '</a>' +
                '</div>';
            
            this.$el.html(
                Mustache.render(template, this.data)
            );

            this.toggleSelect();

            return this;
        },

        events: {
            "click .thumbnail": "toggleSelect"
        },

        toggleSelect: function (e) {
            
            this.selected = !this.selected;
            if (this.selected)
                this.$el.find(".js-icon").removeClass("icon-plus-sign").addClass("icon-ok-sign");
            else
                this.$el.find(".js-icon").removeClass("icon-ok-sign").addClass("icon-plus-sign");

            $("body").trigger("listingsupport.selectBlock", [{ item:this.id}]);
        }

    });
});