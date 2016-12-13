var templateStudio = {
	config: { 
        'agentData': '',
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
        'clientsFont': [{'id': 533, 'font':'Georgia, serif'}]
    },

	getThemeFont: function(fontsArray, currentFont){
	    for (i=0; i<fontsArray.length; i++){
	        var font = (fontsArray[i] != undefined) ? fontsArray[i] : currentFont;
	    };
	    return font;
	},

	//we are getting only the thumbnail image, description etc, not the theme html body
	getThemes: function(IdWebsite, page, callback){
		var themes = [],
			affiliates = [180, 288, 225, 401, 479, 286, 295, 395, 243, 453, 222, 467, 452, 397, 279, 242, 280, 469, 258, 223, 375, 499, 274, 198, 478, 328, 272, 310, 338, 391, 398, 352, 451, 436, 458, 470, 449, 487, 488],
			type = (affiliates.indexOf(IdWebsite) != -1) ? 'sir' : undefined; //check to see if we have a SIR affiliate 

	    $.getJSON("/includes/templates/themes/components/themes.json", function (data) { 
	        data.filter(function (object) { //filter themes based on privateGroup, privateID; we have themes that are available only for privateIDs
	        	switch (page){
	        		case 'leads':
						if (object.lead == true && (object.privateID == void 0 || object.privateID == IdWebsite)) { 
	        				themes.push(object); 
	        			}; 
	        		break;
	        		case 'company':
	        			(object.privateGroup == type && (object.privateID == IdWebsite || object.privateID == void 0) && object.unavailable != IdWebsite && object.templateManager != false) && themes.push(object) 
	        		break;
	        		case 'general':
	        			//sir
		        		if (type == "sir"){
		        			if (object.privateGroup == "sir" ){
								themes.push(object);
							};
		        			if (object.privateGroup != "sir" && object.privateID == undefined){
								themes.push(object);
							};
						//other
		        		} else {
		        			if (object.privateGroup == undefined){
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
	        callback(themes);
	    }).fail(function () { 
	        Growl.error({ title: 'Error', text: 'Failed to load themes' });
	    });
	}
}