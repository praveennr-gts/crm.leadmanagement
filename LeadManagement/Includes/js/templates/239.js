var template = {
  "version": 2.1, //version 2.1; 
  "documenttype": "newsletter", //specify document type (value: flyer or newsletter)
  "templayouts": {
    "agent": 0, //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0 //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "imageasbackground": false,
  "multipleagents": true, //for layouts with multiple agents(value: true or false)
  "logocolor": 'black',
  "hasLayoutsInComponentsFolder": true,
  "menu": {
    "header": false,
    "image": {
        "active":true,
        "layouts":[
          {"id":0, "active":true , "name":"1 image"},
          {"id":1, "active":false, "name":"3 images"}
        ]
    },
    "text":false,
    "agent": {
      "active":false,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"one agent"},
          {"id":1, "active":false, "name":"two agents"},
          {"id":2, "active":false, "name":"three agents"}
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
    "text": 'content2',
    "footer": 'content3',
    "agent": 'content4',
    "textonepageone": 'content5',
    "image": 'content6'
  },
  //-------------render--------------
  render: function(me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: One Agent, Complex, Listing Agent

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
      OpenHouseDate;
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
    // console.log(date1,date2,time1);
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
      'text': l.Price,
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
      'interior': (l.SqFeetInteriorDisplay != '') ? l.SqFeetInteriorDisplay.replace(/\B(?=(\d{3})+(?!\d))/g, ",") + ' Sq.Ft. ' : '',
      'exterior': (l.LotSizeDisplay != '') ? parseFloat(l.LotSizeDisplay) + ' Acres' : '',
      'builtYear': l.BuiltYear,
      'bedroomText': ((l.Bedroom) > 1) ? 'BEDROOMS' : 'BEDROOM',
      // 'bedRoomText': ((parseInt(l.Bedroom) + parseInt(l.BathsFull))>1) ? 'ROOMS' : 'ROOM',
      'fullBathText': ((l.BathsFull) > 1) ? 'FULL BATHS' : 'FULL BATH',
      'halfBathText': ((l.BathsPartial) > 1) ? 'HALF BATHS' : 'HALF BATH'
    }, {
      'id': 5,
      'mls': 'WEB #' + l.IdMLS,
      'mapAddress': l.AddressFormatted + ', ' + l.AddrCity
    }, {
      'id': 6,
      'text': date1 + time1,
      'type': 'single-row'
    }, {
      'id': 7,
      'text': l.AddressFormatted + ', ' + l.AddrCity,
      'type': 'single-row'
    }, {
      'id': 8,
      'text': 'Additional Text Goes Here',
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
    // var p = me.currentTemplateParams;

    var options = {
      text6: me.textEditorCollection[6],
      text7: me.textEditorCollection[7],
      text8: me.textEditorCollection[8]
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeTextLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var p = me.currentTemplateParams;

    var options = {
      text0: me.textEditorCollection[0],
      text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      text3: me.textEditorCollection[3],
      text4: me.textEditorCollection[4]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  textOnePageOne: function(me) {
    var options = {
      "text0": me.textEditorCollection[0],
      "text5": me.textEditorCollection[5]
    };
    me.renderSection(true, null, options, "textonepageone");
  },

  changeAgentLayout: function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
      conditions, conditions1;

    switch (action) {
      case "layout":
        conditions = [me.agentScheme[2] == 1, layout == 1 && me.agentScheme[2] == 0, me.agentScheme[1] == 0, layout == 0, layout == 2 && me.agentScheme[2] == 0];
        me.template.changeData(me, 0, layout, section, conditions);
        break;
      case "content":
        conditions = [me.agentScheme[2] == 1, me.agentScheme[0] == 1 && me.agentScheme[2] == 0, layout == 0, me.agentScheme[0] == 0, me.agentScheme[0] == 2 && me.agentScheme[2] == 0];
        me.template.changeData(me, 1, layout, section, conditions);
        break;
      case "source":
        conditions = [layout == 1, me.agentScheme[0] == 1 && me.agentScheme[1] == 0, me.agentScheme[1] == 0, me.agentScheme[0] == 0 || layout == 1, me.agentScheme[0] == 2];
        me.template.changeData(me, 2, layout, section, conditions);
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
        modifier('layout', 1, 'available', true),
          modifier('layout', 2, 'available', true);
        break;
      case '[0,0,1]':
      case '[1,0,1]':
      case '[2,0,1]':
      case '[0,1,1]':
      case '[1,1,1]':
      case '[2,1,1]':
        modifier('layout', 1, 'active', false),
          modifier('layout', 1, 'available', false),
          modifier('layout', 2, 'active', false),
          modifier('layout', 2, 'available', false),
          modifier('layout', 0, 'active', true);
        break;
      case '[1,0,0]':
        modifier('layout', 1, 'available', true),
          modifier('layout', 1, 'active', true),
          modifier('layout', 2, 'available', true),
          modifier('layout', 0, 'active', false);
        break;
      case '[2,0,0]':
      case '[2,1,0]':
        modifier('layout', 1, 'available', true),
          modifier('layout', 2, 'active', true),
          modifier('layout', 2, 'available', true),
          modifier('layout', 0, 'active', false);
        break;
      case '[1,1,0]':
        modifier('layout', 1, 'available', true),
          modifier('layout', 1, 'active', true),
          modifier('layout', 2, 'available', true),
          modifier('layout', 0, 'available', true);
        modifier('layout', 0, 'active', false);
        break;
    }
    // console.log(me.agentScheme);
  },

  agentOptions: function(me, A1, A2, A3, image) {
    var imageWidth = 290,
      imageHeight = 190;

    modifier = function(a) {
      return (a == false) ? false : {
        'AgentName': a.AgentName,
        'AgentTitle': a.AgentTitle,
        'AgentEmail': a.AgentEmail,
        'AgentUrl': a.AgentUrl,
        'AgentId': a.AgentId,
        // 'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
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
      'Agent2': modifier(A2),
      'Agent3': modifier(A3)
    }
  },

  changeData: function(me, schemeNumber, layout, section, conditions) {
    p = me.currentTemplateParams,

    A1 = conditions[0] ? p.DefaultAgent : (p.Agent1 != false) ? p.Agent1 : p.DefaultAgent;
    A2 = conditions[1] ? p.Agent2 : conditions[4] ? p.Agent2 : false;
    A3 = conditions[4] ? p.Agent3 : false;
    img = conditions[2] ? true : false;
    name = conditions[3] ? "#agentlayout1" : conditions[4] ? "#agentlayout3" : "#agentlayout2"; //layout1 for single agent (image on the left and text on the right); layout2 - two agents (image on top and text below)
    console.log(conditions);
    options = me.template.agentOptions(me, A1, A2, A3, img); //generated JSON for the mustache template
    console.log(options);
    me.renderSection(section, name, options, "agent"); //generate the HTML
    me.agentScheme[schemeNumber] = parseInt(layout); //update scheme
    me.template.updateAgentMenu(me); //update UI
  },

  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;
    var x = [],
      y = [],
      i;

    $.each($(".js-property-details tr"), function(index, value) {
      x[index] = $(value).find("td:first-child").text();
      y[index] = $(value).find("td:last-child").text();
    });

    for (i = 0; i < x.length; i++) {
      content += '<div><i class="icon-move"></i><label>' + x[i] + '</label><input type="text" value="' + y[i] + '"/><i class="js-remove-item icon-minus-sign"></i></div>';
    };

    var html = '' +
      '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
      '<div class="js-add-info add-info">Add new</div>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
      '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
      '</div>' +
      '<div class="js-info-overlay info-overlay">' +
      '<div><input name="name" type="text" placeholder="Name"></div>' +
      '<div><input name="value" type="text" placeholder="Value"></div>' +
      '<div>' +
      '<button style="margin-right: 4px;" type="button" class="js-cancel-adding btn btn-default">Cancel</button>' +
      '<button type="button" class="js-add-input btn btn-blue">Add</button>' +
      '</div>' +
      '</div>'
    '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
      $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function() {
      $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function() {
      $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function() {
      var content = '',
        i = 0,
        j = 0,
        x = [],
        y = [],
        color;
      $.each($(".js-editing-textarea > div"), function(index, value) {
        if ($(value).find('input').val() != '') {
          x[index] = $(value).find('input').val();
          y[index] = $(value).find('label').text().toUpperCase();
        };
      });
      $(".js-edit-box").remove();
      for (i = 0; i < x.length; i++) {
        color = (i % 2 === 0) ? '#796F6E' : '#958A88';
        //if(y[i].toLowerCase().trim() == "amenities") 
        x[i] = x[i].split(";").join(";<br>");

        content += (x[i] != '' && x[i] != null) ? '<tr align="left" bgcolor="' + color + '"><td height="20" width="173" align="left" style="padding:12px 15px; letter-spacing: 1pt;">' + y[i] + '</td><td height="20" width="175" align="left" style="padding:12px 15px; border-left:2px solid #FFF; font-family:FreigTexProBook; font-size: 18px;">' + x[i] + '</td></tr>' : '';
      };
      $(".js-property-details tbody").empty().html(content);
    });

    $('.js-add-info').on('click', function() {
      if ($(".js-editing-textarea input").length < 10) {
        $(".js-info-overlay").show();
      }
    });

    $('.js-add-input').on('click', function() {
      var overlay = $(".js-info-overlay");
      var name = overlay.find("input[name='name']").val();
      var value = overlay.find("input[name='value']").val();
      if (name != '') {
        $(".js-editing-textarea").append('<div><i class="icon-move"></i><label style="text-transform: uppercase;">' + name + '</label><input type="text" value="' + value + '"/><i class="js-remove-item icon-minus-sign"></i></div>')
      };
      overlay.find("input").val('');
      overlay.hide();
    });

    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}