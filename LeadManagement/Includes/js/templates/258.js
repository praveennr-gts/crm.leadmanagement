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
  "menu": {
    "header": {
      "active":true,
      "content":{
        "options":[
            {"id":0, "active":true , "name":"Featured Listing"},
            {"id":1, "active":false, "name":"Open House"}
          ]
      }
    },
    "image": false, 
    "text":false,
    "agent": {
      "active":false,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      },
      "content":{
        "options":[
           {"id":0, "active":true , "name":"Headshot"},
          {"id":1, "active":false, "name":"Text-Only"}
        ]
      },
      "source":{
        "options":[
          {"id":0, "active":true , "name":"listing agent"},
          {"id":1, "active":false, "name":"current agent"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false,
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text": 'content5',
    "footer": 'content3',
    "agent": 'content4',
    "textonepageone": 'content2',
    "image": 'content6'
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
      OpenHouseDate, LotSizeDisplay;
    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
        days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    if (l.OpenHouseDate != '' && l.OpenHouseDate != null) {
      date1 = l.OpenHouseDate;
      var date1_split = date1.split("/");
      date1 = monthNames[parseInt(date1_split[0]) - 1] + " " + date1_split[1];
    }
    if (l.OpenHouseDate2 != '' && l.OpenHouseDate2 != null) {
      date2 = l.OpenHouseDate2;
      var date2_split = date2.split("/");
      date2 = "- " + date2_split[1];
    }
    if (l.OpenHouseTime != '' && l.OpenHouseTime != null) {
      time1 = " | " + l.OpenHouseTime;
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
      'amenities': (l.Inclusions != '') ? l.Inclusions.split(",") : '',
      'bedroom': (l.Bedroom != '') ? l.Bedroom : ' - ',
      'fullbath': (l.BathsFull != '') ? l.BathsFull : ' - ',
      'halfbath': (l.BathsPartial != '') ? l.BathsPartial : ' - ',
      'interior': (l.SqFeetInteriorDisplay != '') ? l.SqFeetInteriorDisplay.replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' Sq.Ft. ' : '-',
      'exterior': LotSizeDisplay.toLocaleString(),
      'builtYear': l.BuiltYear,
      'bedroomText': ((l.Bedroom) > 1) ? 'BEDS' : 'BED',
      // 'bedRoomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull))>1) ? 'ROOMS' : 'ROOM',
      'fullBathText': ((l.BathsFull) > 1) ? 'BATHS' : 'BATH',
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
      'text': l.AddressFormatted,
      'type': 'single-row'
    }, {
      'id': 8,
      'text': l.AddrCity + ' | ' + l.AddrState,
      'type': 'single-row'
    }];
    
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
    me.template.changeTextLayout("0", me, true);
    me.template.changeImageLayout("0", me, true);
    me.template.textOnePageOne(me);
  },

  changeHeaderLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    var p = me.currentTemplateParams;

    var options = {
      'title': (layout == "0") ? "Featured Listing" : "Open House",
      'logo': p.LogoURL
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

    var size = [, , 180, 298];
    var images = me.renderImage(size);
    var options = {
      "text0": me.textEditorCollection[0],
      "text5": me.textEditorCollection[5],
      "text4": me.textEditorCollection[4],
      "text3": me.textEditorCollection[3],
      small: {
        'images': [{
            height: size[2],
            width: size[3],
            url: images[1],
            urlO: me.cachedImages[1],
            containerwidth: size[3]+2,
            padding: '0px 2px 0 0'
          },
          {
            height: size[2],
            width: size[3],
            url: images[2],
            urlO: me.cachedImages[2],
            containerwidth: size[3]+2,
            padding: '0px 0 0 2px'
          }
        ]
      },
      SeoURL: me.listingData.SeoURL
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  textOnePageOne: function(me) {
    var options = {
      text7: me.textEditorCollection[7],
      text8: me.textEditorCollection[8]
    };
    me.renderSection(true, null, options, "textonepageone");
  },

  changeAgentLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible");
    var p = me.currentTemplateParams;

    switch (action) {
      //layout 
      case "layout":
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        var image = me.agentScheme[1] == 1 ? false : true;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, false, image),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, image),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
        //CONTENT
      case "content":
        me.agentScheme[2] == 0 ? (A1 = (p.Agent1 == false) ? p.DefaultAgent : p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A2 = (me.agentScheme[0] == 1) ? A2 : false;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, true),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, false),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[1] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
        // SOURCE
      case "source":
        me.agentScheme[0] == 1 ? (A1 = (p.Agent1 == true) ? p.DefaultAgent : p.Agent1, A2 = (me.agentScheme[0] == 1) ? p.Agent2 : false) : (A1 = p.Agent1, A2 = false);
        var image = me.agentScheme[1] == 1 ? false : true;
        switch (layout) {
          case "0":
            var options = {
              "agent": me.template.agentOptions(me, A1, A2, image),
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
          case "1":
            // if (p.DefaultAgent.AgentTitle == void 0) { me.agentScheme[1]=1 }
            // me.agentScheme[2] = 1;
            
            var photo = (me.agentScheme[1] == 1) ? false : true;
            var options = {
              "agent": me.template.agentOptions(me, p.DefaultAgent, false, image)
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            break;
        };
        me.agentScheme[2] = parseInt(layout);
        me.template.updateAgentMenu(me);
        break;
    }
  },

  changeImageLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
      p = me.currentTemplateParams;
    me.storeImages();
    switch (layout) {
      case "0":
        //          H  , W   , h  , w 
        var size = [400, 598, '', ''];
        var images = me.renderImage(size);
        var options = {
          IMAGE: {
            'height': size[0],
            width: size[1],
            url: images[0],
            urlO: me.cachedImages[0]
          },
          SeoURL: me.listingData.SeoURL
        };
        me.renderSection(section, "#imagelayout1", options, "image");
        break;
      case "1":
        var size = [400, 598, 180, 297];
        var images = me.renderImage(size);
        var options = {
          IMAGE: {
            'height': size[0],
            width: size[1],
            url: images[0],
            urlO: me.cachedImages[0]
          },
          small: {
            'images': [{
                height: size[2],
                width: size[3],
                url: images[1],
                urlO: me.cachedImages[1],
                containerwidth: size[3] + 2,
                padding: '4px 2px 0 0'
              },
              {
                height: size[2],
                width: size[3],
                url: images[2],
                urlO: me.cachedImages[2],
                containerwidth: size[3] + 2,
                padding: '4px 0   0 2px'
              }
            ]
          },
          SeoURL: me.listingData.SeoURL
        };
        me.renderSection(section, "#imagelayout1", options, "image");
        break;
    }
  },

  //-------------helpers--------------
  updateAgentMenu: function(me) {
    modifier = function(action, layout, attribute, state) {
      me.modal.find('.js-activate-suboption[action="' + action + '"][layout="' + layout + '"]').attr(attribute, state)
    };
    switch (JSON.stringify(me.agentScheme)) {
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source', 1, 'active', false);
        me.updateMenuSettings('agent', 0, 'source');
        break;
      case '[1,0,0]':
        modifier('layout', 0, 'available', true),
          modifier('content', 0, 'available', true),
          modifier('source', 1, 'available', true),
          modifier('content', 0, 'active', true),
          modifier('content', 1, 'active', false);
        me.updateMenuSettings('agent', 0, 'content');
        break;
      case '[1,0,1]':
        modifier('layout', 0, 'active', false);
        me.updateMenuSettings('agent', 1, 'layout');
        break;
      case '[1,1,0]':
        modifier('layout', 0, 'available', true),
          modifier('content', 0, 'available', true),
          modifier('source', 1, 'available', true);
        break;
      case '[1,1,1]':
        modifier('layout', 0, 'available', false),
          modifier('layout', 0, 'active', false),
          modifier('layout', 1, 'active', true),
          modifier('content', 0, 'available', false),
          modifier('content', 0, 'active', false),
          modifier('content', 1, 'active', true);
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('agent', 1, 'content');
        break;
    }
  },

  agentOptions: function(me, A1, A2, image) {
    var imageWidth = 100,
      imageHeight = 100;

    modifier = function(a) {
      return (a == false) ? false : {
        'AgentName': a.AgentName,
        'AgentTitle': a.AgentTitle,
        'AgentEmail': a.AgentEmail,
        'AgentUrl': a.AgentUrl,
        'AgentId': a.AgentId,
        'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
        // 'AgentPhoneOffice': a.AgentPhoneOffice.replace(/\+1/g,""),
        'AgentFax': a.AgentFax,
        'AgentAddressHTML': a.AgentAddressHTML,
        'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return {
      'Agent1': modifier(A1),
      'Agent2': modifier(A2)
    }
  }
}