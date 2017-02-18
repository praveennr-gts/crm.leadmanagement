var templateStudio = {
	config: { 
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
        'placeholderText': ''
    },

	getThemeFont: function(fontsArray, currentFont){
	    for (i=0; i<fontsArray.length; i++){
	        var font = (fontsArray[i] != undefined) ? fontsArray[i] : currentFont;
	    };
	    return font;
	},

	//we are getting only the thumbnail image, description etc, not the theme body
	getThemes: function (IdWebsite, page, callback) {
	    console.log(page);
		var themes = [],
			affiliates = [180, 288, 225, 401, 479, 286, 295, 395, 243, 453, 222, 467, 452, 397, 279, 242, 280, 469, 258, 223, 375, 499, 274, 198, 478, 328, 272, 310, 338, 391, 398, 352, 451, 436, 458, 470, 449, 487, 488, 346, 537, 556, 531, 553, 474, 204],
			type = (affiliates.indexOf(IdWebsite) != -1) ? 'sir' : undefined; //check to see if we have a SIR affiliate 

	    $.getJSON("/includes/templates/themes/components/themes.json?v=" + APP_VERSION, function (data) {
	        console.log(data.length);
	        data.filter(function (object) { //filter themes based on privateGroup, privateID; we have themes that are available only for privateIDs
	            
	        	switch (page){
	        		case 'leads':
						if (object.lead == true && (object.privateID == void 0 || object.privateID == IdWebsite)) { 
	        				themes.push(object); 
	        			}; 
						break;
	        	    case 'xcelerate':
	        	        (object.themeGroup == "Xcelerate Library") && themes.push(object)
	        	        break;
	        	    case 'company':
	        	        (object.themeGroup != "Xcelerate Library" && object.privateGroup == type && (object.privateID == IdWebsite || object.privateID == void 0) && object.unavailable != IdWebsite && object.templateManager != false) && themes.push(object) 
	        			break;	        	    
	        		case 'general':
	        			//sir
		        		if (type == "sir" && object.unavailable != IdWebsite){
		        			if (object.privateGroup == "sir" ){
								themes.push(object);
							};
		        			if (object.privateGroup != "sir" && object.privateID == undefined){
								themes.push(object);
							};
						//other
		        		} else {
		        			if (object.privateGroup == undefined && object.unavailable != IdWebsite){
			        			if (object.privateID == undefined){
		        					themes.push(object);
		        				};
			        			if (object.privateID == IdWebsite){
		        					themes.push(object);
		        				};
	        				}
		        		}
						//(object.privateGroup == type && (object.privateID == IdWebsite || object.privateID == void 0) && object.unavailable != IdWebsite) && themes.push(object);
	        		break;
	        	}
	            /*(object.privateGroup == type || object.privateID == IdWebsite || void 0 == object.privateID && void 0 == object.privateGroup && 
	             object.unavailable != IdWebsite && object.templateManager != false) && themes.push(object);*/
	        });
	        console.log(themes.filter(function (object) { return object.themeGroup == "Xcelerate Library" && object.privateGroup == type && (object.privateID == IdWebsite || object.privateID == void 0) && object.unavailable != IdWebsite && object.templateManager != false }));

	        callback(themes);
	    }).fail(function (jqXHR, textStatus, errorThrown) {
	        //console.log(errorThrown);
	        Growl.error({ title: 'Error', text: 'Failed to load themes' });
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
    }
}