var templateStudio = {
	config: { 
        'affiliates': [180, 288, 225, 401, 479, 286, 295, 395, 243, 453, 222, 467, 452, 397, 279, 242, 280, 469, 258, 223, 375, 499, 274, 198, 478, 328, 272, 310, 338, 391, 398, 352, 451, 436, 458, 470, 449, 487, 488, 346, 537, 556, 531, 553, 474, 204], 
        'agentData': '',
        'imageAspectRatio': '',
        'imageSection': { width: '', height: '', href: '', src: '', padding: '', color:'' },
        'editSectionActive': false,
        'imageFitWidth': false,
        'currentImage': { oldHeight: 0, oldWidth: 0, oldPadding:0, currentHeight: '', currentWidth: '', currentPadding: ''},
        'CKEeditor': '',
        'dragType': '',
        'dragEl': undefined,
        'preview': false,
        'themeId': '',
        'ln': 0, //listings number per section
        'lastListing': '',
        'font': 'Helvetica, Arial, sans-serif',
        'sectionPosition': false, //false above, true under
		'settings': { name: '', subject: '', group: '', shared: ''},
        'listingSettings': [{width: 173, height: 115, containerWidth: 183, padding: 5}, 
                            {width: 260, height: 152, containerWidth: 275, padding: 7.5},
                            {width: 520, height: 303, containerWidth: 550, padding: 15}],
        'listingsNumber': 3, //3 is the number of listings shown by default
        'clientsFont': [{'id': 533, 'font':'Georgia, serif, FreigDisProMed'}],
        'showOfficeInformation': true,
        'autoPopulatedAgentInformation': false,
        'placeholderText': '',
	    'strictClientIDs': [288],
        'draggableSplitInstances': [],
        'sectionHasMultipleImages': false,
        'multipleImagesInformation': []
    },

	getThemeFont: function(fontsArray, currentFont){
	    for (i=0; i<fontsArray.length; i++){
	        var font = (fontsArray[i] != undefined && fontsArray[i] != '') ? fontsArray[i] : currentFont;
	    };
	    return font;
	},

    getTemplates: function(fileName, IdWebsite, adminMode, callback){
        var templates = [],
            strictClient = (this.config.strictClientIDs.indexOf(IdWebsite) != -1) ? true : false, //for strict clients we show only templates with privateID == IdWebsite
            type = (this.config.affiliates.indexOf(IdWebsite) != -1) ? 'sir' : undefined; //check to see if we have a SIR affiliate 

        $.getJSON("/includes/js/templates/helpers/"+ fileName +".json", function (data) { 
            data.filter(function (object) { //filter templates based on private IDs
                var notavailable = false,
                    privateID = false;
                if (object.notavailable != undefined){
                    var notavailable = object.notavailable.indexOf(IdWebsite) != -1 ? true : false;
                };
                if (object.privateID != undefined){
                    var privateID = object.privateID.indexOf(IdWebsite) != -1 ? true : false;
                };
                if (!notavailable){
                    if (privateID || (type == 'sir' && object.privateID == undefined && strictClient == false)){
                        if (object.adminMode){
                            if (adminMode){
                                templates.push(object);
                            };
                        } else {
                            templates.push(object); 
                        }
                    };
                }
            });
            callback(templates);
        }).fail(function () { 
            Growl.error({ title: 'Error', text: 'Failed to load templates' });
        });
    },

    paddingProcessor: function(padding){
        var paddingArray = (padding != undefined) ? padding.split(' ') : ["0px"];
        switch (paddingArray.length) {
            case 1: //e.g. padding: 20px; ==> 20*2
                padding = parseInt(paddingArray[0]) * 2;
                break;
            case 2: //e.g. padding: 20px 10px; ==> 10*2
                padding = parseInt(paddingArray[1]) * 2;
                break;
            case 3: //e.g. padding: 20px 10px 15px; ==> 10*2
                padding = parseInt(paddingArray[1]) * 2;
                break;
            case 4: //e.g. padding: 20px 10px 15px 18px; ==> 10+18
                padding = parseInt(paddingArray[1]) + parseInt(paddingArray[3]);
                break;
        }
        return padding;
    },

    imageResizeInputEvents: function(event, modal, iframe){
        var el = event.currentTarget,
            isThisWidth = (el.name === "width") ? true : false,  //when isThisWidth === true we handle the width change; when isThisWidth === false the height
            error = modal.find(".js-edit-error"),
            maxWidth = iframe.find(".js-editable-section.active img").closest('table').width(),
            image = this.config.currentImage;

        switch (event.type) {

            case 'change':
                var el = iframe.find(".js-editable-section.active img").closest('td');
                var alignVal = $('input[name=align]:checked').val();
                el.attr({"align" :alignVal});
                iframe.find(".js-editable-section.active img").attr({"align" :alignVal});
            break;

            /*CASE 1 when this event occurs we need to store the default image size and padding 
            in order to be able to calculate aspect ratio or to restore the original values*/ 
            case 'focus':
                image.oldWidth = image.currentWidth;
                image.oldHeight = image.currentHeight;
                this.config.imageAspectRatio = (this.config.imageAspectRatio == '') ? image.currentWidth / image.currentHeight : this.config.imageAspectRatio;
            break;

            /*CASE 2 when this event occurs we calculate the aspect ratio and we find out the 
            new height or width */ 
            case 'keyup':
                if (el.name == "padding") {
                    image.currentPadding = el.value;
                    var maxImageWidth = maxWidth - templateStudio.paddingProcessor(image.currentPadding);
                    image.maxWidth = maxImageWidth;
                    if (image.currentWidth > maxImageWidth) {
                        error.show().text("Padding is too big!");
                    } else {
                        error.hide();
                        iframe.find(".js-editable-section.active img").closest('td')[0].style.padding = image.currentPadding;
                    };
                } else {
                    var maxImageWidth = maxWidth - templateStudio.paddingProcessor(image.currentPadding);
                    if (el.value > maxImageWidth) {
                    	var measure = isThisWidth ? "Width" : "Height"
                        error.show().text(measure + " is too big!");
                    } else {
                        error.hide();
                        var inputValue = el.value,
                            size = Math.ceil(isThisWidth ? inputValue / this.config.imageAspectRatio : inputValue * this.config.imageAspectRatio);
                            size = (isNaN(size)) ? 0 : size;

                        modal.find(isThisWidth ? '.js-image-size[name="height"]' : '.js-image-size[name="width"]').val(size);

                        //add values to our main object
                        image.currentWidth = isThisWidth ? inputValue : size;
                        image.currentHeight = isThisWidth ? size : inputValue;
                        image.maxWidth = maxImageWidth;

                        //change the size of the image
                        this.imageChangeSize(image, iframe);
                    }
                }
            break;

            /*CASE 3 when this event occurs we set back the old values if the value of inputs are
            left empty or are equal to 0*/ 
            case 'blur':
                var currentMeasurement = isThisWidth ? image.currentWidth : image.currentHeight;
                if (currentMeasurement == 0 || currentMeasurement == "") {
                    image.currentWidth = image.oldWidth;
                    image.currentHeight = image.oldHeight;

                    //change the size of the image
                    this.imageChangeSize(image, iframe);
                };
                //update width and height size on the right panel
                this.imageUpdatePanelValues(image.currentWidth, image.currentHeight, modal);
            break;
        }
    },

    imageChangeSize: function (image, iframe) {
    	var el = iframe.find(".js-editable-section.active img");

    	//change image attributes
        el.attr({
            "width": image.currentWidth,
            "height": image.currentHeight
        }).css({
        	"max-width": image.maxWidth
        });
		//change parent td padding
        el.closest('td').css({
        	"padding": image.currentPadding
        });
    },

    imageUpdatePanelValues: function (width, height, modal) {
        modal.find('.js-image-size[name="width"]').val(width);
        modal.find('.js-image-size[name="height"]').val(height);
    },

    imageGetNaturalWidth: function (image) {
        var img = new Image();
        img.src = image.attr("src");
        var imageWidth = img.width;

        return imageWidth;
    },

    getSections: function(id){
        var sections;
        $.ajax({
            url: "/includes/templates/themes/components/sections-" + id + ".txt?v=2.0.1",
            dataType: "text",
            async: false,
            success: function (data) {
                sections = data;
            },
            statusCode: {
                404: function () {
                    console.log('No template sections available.');
                    sections = null;
                }
            }
        });
        return sections;
    },

    initializeDraggableSplit: function(i){
        const params = {
            sizes: [70, 30],
            minSize: 400
        };

        this.destroyDraggableSplit(i);
        this.config.draggableSplitInstances[i] = (i === 1) ? 
            Split(['.js-left-splitone', '.js-right-splitone'], params) : 
            Split(['.js-left-splittwo', '.js-right-splittwo'], params);
    },

    destroyDraggableSplit: function(i){
        if (!$.isEmptyObject(this.config.draggableSplitInstances[i])) { 
            this.config.draggableSplitInstances[i].destroy();
            this.config.draggableSplitInstances[i] = {};
        };
    },

    insertIframeContent: function(targetIframe, html){
        var document = targetIframe.contentWindow.document;

        document.open();
        document.write(html);
        document.close();
    }
}