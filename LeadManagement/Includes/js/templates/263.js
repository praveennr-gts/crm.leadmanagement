var template = {
  "version": 2.1, //version 2.1; 
  "documenttype": "newsletter", //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0, //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0 //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true, //for layouts with multiple agents(value: true or false)
  "logocolor": 'white',
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'}],
  "menu": {
    "header": {
      "active":true,
      "content":{
        "options":[
            {"id":0, "active":true ,  "name":"JUST LISTED"},
            {"id":1, "active":false,  "name":"NEW PRICE"},
            {"id":2, "active":false,  "name":"JUST LISTED & OPEN HOUSE"},
            {"id":3, "active":false,  "name":"JUST LISTED & BROKER OPEN"}
          ]
      }
    },
    "image": false, 
    "text":false,
    "agent": false,
    "footer":false,
    "theme": false,
    "page": false,
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content4',
    "agent": 'content5',
    "textonepageone": 'content3',
    "image": 'content2',
    "footer": 'content6',
  },
  //-------------render--------------
  render: function(me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent

    var AD = me.newAgentData[0],
      A1 = (me.newAgentData[1] != undefined) ? me.newAgentData[1] : false,
      A2 = (me.newAgentData[2] != undefined) ? me.newAgentData[2] : false,
      A3 = (me.newAgentData[3] != undefined) ? me.newAgentData[3] : false;
    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
      'broker': me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    };

    var l = me.currentTemplateParams.Listing,
      date1 = "",
      date2 = "",
      time1 = "",
      OpenHouseDate, LotSizeDisplay, BrokerOpen;
      
    if (l.OpenHouseTime != '' && l.OpenHouseTime != null) {
      time1 = "" + l.OpenHouseTime;
      time1 = time1.replace(/PM/g, "p.m.");
      time1 = time1.replace(/AM/g, "a.m.");
    }

    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    var days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    if (l.OpenHouseDate != '' && l.OpenHouseDate != null) {
      date1 = l.OpenHouseDate;
      var d = new Date(date1);
      var date1_split = date1.split("/");
      date1 = days[d.getDay()] + ", " + monthNames[d.getMonth()] + " " + date1_split[1];
    }
  
    if (date1 != '' && time1 != ''){
      OpenHouse = "Open House / "+ time1 + ' / ' + date1;
      BrokerOpen = "Broker Open / " + time1 + ' / ' + date1 + ' / Catered Lunch!';
    }else{
      OpenHouse="";
      BrokerOpen=""
    }

    LotSizeDisplay = (l.LotSizeDisplay != '') ? parseInt(l.LotSizeDisplay) : '-';

    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(l.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 1,
      'text': l.AddrDisplay,
      'width': 450,
      'type': "single-row"
    }, {
      'id': 2,
      'text': l.AddressFormatted + ', ' + l.AddrCity + ', ' + l.AddrState,
      'type': "single-row"
    }, {
      'id': 3,
      'text': 'FOR SALE '+ l.Price.replace(" ", ""),
      'type': "single-row"
    }, {
      'id': 4,
      'price': l.Price.replace(" ", ""),
      'ListingDescriptionType': l.DecodeListingDescriptionType,
      'charges': l.MonthlyCCMaintainence,
      'type': l.DecodePropertyType,
      'mls': l.IdMLS,
      'amenities': (l.Inclusions != '') ? l.Inclusions.split(","): '',
      'bedroom': l.Bedroom,
      'fullbath': l.BathsFull,
      'halfbath': l.BathsPartial,
      'interior': (l.SqFeetInteriorDisplay != '') ? l.SqFeetInteriorDisplay.replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' Sq.Ft. ' : '-',
      'exterior': LotSizeDisplay.toLocaleString(),
      'builtYear': l.BuiltYear,
      'bedroomText': ((l.Bedroom) > 1) ? 'BEDROOMS' : 'BEROOMD',
      // 'bedRoomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull))>1) ? 'ROOMS' : 'ROOM',
      'fullBathText': ((l.BathsFull) > 1) ? 'BATHROOMS' : 'BATHROOM',
      'halfBathText': ((l.BathsPartial) > 1) ? 'BATHS' : 'BATH'
    }, {
      'id': 5,
      'mls': 'MLS#: ' + l.IdMLS,
      'mapAddress': l.AddressFormatted + ', ' + l.AddrCity
    }, {
      'id': 6,
      'text': date1 + time1,
      'type': 'single-row'
    }, {
      'id': 7,
      'text': l.AddrDisplay,
      'type': 'single-row'
    }, {
      'id': 8,
      'text': l.AddrCity + ', ' + l.AddrState + ' ' + l.AddrZip,
      'type': 'single-row'
    }, {
      'id': 9,
      'text': OpenHouse,
      'type': 'single-row'
    }, {
      'id': 10,
      'text': BrokerOpen,
      'type': 'single-row'
    }];

    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.changeTextLayout("0", me, true);
    me.template.changeFooterLayout("0", me, true);
  },

  changeHeaderLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    var p = me.currentTemplateParams, layout = parseInt(layout);
    me.storeImages();
    var size = [400, 600, 180, 197];
    var images = me.renderImage(size);

    var options = {
      'title': (layout == 0 || layout == 2 || layout == 3) ? "JUST LISTED" : "NEW PRICE",
      'logo': p.LogoURL,
      IMAGE: {
            'height': size[0],
            width: size[1],
            url: images[0],
            urlO: me.cachedImages[0],
            SeoURL: p.Listing.SeoURL
          },
      small: { 'images': [{height: size[2], width: size[3], url: images[1], urlO: me.cachedImages[1], containerwidth: size[3]+2,  padding: '4px 2px 0 0', SeoURL: p.Listing.SeoURL},
              {height: size[2], width: size[3], url: images[2], urlO: me.cachedImages[2], containerwidth: size[3]+4, padding: '4px 2px 0 2px', SeoURL: p.Listing.SeoURL},
              {height: size[2], width: size[3], url: images[3], urlO: me.cachedImages[3], containerwidth: size[3]+2, padding: '4px 0 0 2px', SeoURL: p.Listing.SeoURL}]
              },
      text7: me.textEditorCollection[7],
      text8: me.textEditorCollection[8],
      text9: (layout == 2) ? me.textEditorCollection[9] : ((layout == 3) ? me.textEditorCollection[10] : '')
    };s
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

    var size = [, , 180, 300];
    var images = me.renderImage(size);
    var options = {
      "text0": me.textEditorCollection[0],
      "text5": me.textEditorCollection[5],
      "text4": me.textEditorCollection[4],
      "text3": me.textEditorCollection[3]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout: function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
    agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;

    var options = me.template.agentOptions(me, agentData[0], false); //generated JSON for the mustache template
    me.renderSection(section, "#agentlayout1", options, "agent"); //generate the HTML
  },

  changeFooterLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-footer:visible");
    var p = me.currentTemplateParams;

    var options = {
      'logo': 'https://xcelerate-us.s3.amazonaws.com/logos/custom/AtlantaFineHomes/atlantaSIR1.png'
    };
    me.renderSection(section, "#footerlayout1", options, "footer");
  },

  agentOptions: function(me, A1, image) {
    var imageWidth = 100,
      imageHeight = 120;

    modifier = function(a) {
      return (a == false) ? false : {
        'AgentName': a.AgentName,
        'AgentTitle': a.AgentTitle,
        'AgentEmail': a.AgentEmail,
        'AgentUrl': a.AgentUrl,
        'AgentId': a.AgentId,
        'AgentPhone': 'c. ' + a.AgentPhonePrimary.replace(/\+1/g,"") + ' | o. ' + a.AgentPhoneOffice.replace(/\+1/g,""),
        // 'AgentPhoneOffice': a.AgentPhoneOffice.replace(/\+1/g,""),
        'AgentFax': a.AgentFax,
        'AgentAddressHTML': a.AgentAddressHTML,
        'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return {
      'Agent1': modifier(A1)
    }
  }
}