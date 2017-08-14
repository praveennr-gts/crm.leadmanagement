var template = {
  "version": 2.1,    
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  }, 
  "imageasbackground": false,
  "multipleagents": true,
  "pdfsettings": {
    "page-height" : "8.63in",    //1028px  120dpi 
    "page-width" : "11.13in",     //1335px
    "page-count" : 2              
  },
  "logocolor": "white",
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'HNBdCn', file: 'HelveticaNeueLTPro-BdCn.otf'},
            {name: 'HNCn',   file: 'HelveticaNeueLTPro-Cn.otf'},
            {name: 'HNLt', file: 'HelveticaNeueLTPro-Lt.otf'},
            {name: 'HNLtCn',   file: 'HelveticaNeueLTPro-LtCn.otf'},
            {name: 'HNMdCn', file: 'HelveticaNeueLTPro-MdCn.otf'},
            {name: 'Sentinel-Book',   file: 'Sentinel-Book.otf'}],
  "menu": {
    "header": false,
    "image": false,
    "text":false,
    "agent": {
      "active":true,
      "availableOnPage": 2,
      "layout":{
        "options":[
          {"id":0, "active":true , "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"},
          {"id":2, "active":false, "name":"3 agents"}
        ]
      },
      "content":{
        "options":[
           {"id":0, "active":true , "name":"Headshot"},
           {"id":1, "active":false, "name":"Text-Only"}
        ]
      }
    },
    "footer":false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position, in this case 'content'
    "header": 'content1',
    "agent":  'content2',
    "text":   'content3',
  },

  //-------------render--------------
  render : function (me) {
    me.agentScheme = [0, 0, 0]; //default agent scheme; this means: 1 Agent, Complex, Listing Agent
    // me.headerScheme = [0];
    // console.log(me);
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    var bedroomText =  (me.listingData.Bedroom>1) ? ' BEDS / ' : ' BED / ',
        bathText = (me.listingData.BathsFull>1) ? ' BATHS' : ' BATH',
        SqFeetInteriorDisplay = (me.listingData.SqFeetInteriorDisplay != '') ? Math.round(me.listingData.SqFeetInteriorDisplay) + ' APPROX SF' : '- SF',
        tax = (me.listingData.RealEstateTaxMonthly != '') ? 'RET: ' + me.listingData.RealEstateTaxMonthly + '/ MO' : 'RET: -/ MO',
        charges = (me.listingData.MonthlyCCMaintainence != '') ? 'CC: ' + me.listingData.MonthlyCCMaintainence.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") : 'CC: -';

    me.textEditorCollection = [{
      'id': 0,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    }, {
      'id': 1,
      'height':'60px',
      'width': 1065,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#CECED0",
      'mandatory': false
    }, {
      'id': 2,
      'height':'94px',
      'width': 1065,
      'text':  me.listingData.Neighborhood,
      'type': "single-row",
      'color':"#CECED0",
      'mandatory': false
    }, {
      'id': 3, 
    }, {
      'id': 4,
      'text': me.listingData.Address + '<br />' + me.listingData.AddrCity + ', ' + me.listingData.AddrStateAbbr + ' ' + me.listingData.AddrZip,
      'type': "property-description",
      'mandatory': false,
      'width': 425
    }, {
      'id': 5,
      'text': 'offered at: ' + me.listingData.Price,
      'type': 'single-row',
      'mandatory': false
    }, {
      'id': 6,
      'text': me.listingData.DecodePropertyType + '<br />' + me.listingData.Bedroom + bedroomText + me.listingData.BathsFull + bathText + '<br />' + SqFeetInteriorDisplay.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",") + '<br/>' + tax + '<br/>' + charges,
      'type': 'property-description'
    }];

    // console.log(me.textEditorCollection[6])
    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout"); 
  },

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible"),
        p = me.currentTemplateParams,
        size = [718, 1225],
        images = me.renderImage(size);
    var options = {
      text1: me.textEditorCollection[1],
      text2: me.textEditorCollection[2],
      logo : {'url': p.LogoURL},
      IMAGE: { height: size[0], width: size[1], url: images[0], urlO: me.cachedImages[0] }
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },

  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id) {
    var section = (add == true) ? true : me.modal.find(".js-agent:visible"),
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout); 

    if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
    if (action=="content") me.selectedAgentContent = layout;

    if (id != undefined){
      if (selectedAgentData != undefined) {
        $.extend(selectedAgentData, { 'AgentName': selectedAgentData.AgentNameFirst +' '+ selectedAgentData.AgentNameLast });
        agentData[id] = selectedAgentData;
      };
    };

    var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = me.template.agentOptions(me, agentData[0], false, false, showImage, 130, 100);
        me.renderSection(section, "#agentlayout1", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
      case 1:
        options = me.template.agentOptions(me, agentData[0], agentData[1], false, showImage, 130, 100);
        me.renderSection(section, "#agentlayout1", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
      case 2:
        options = me.template.agentOptions(me, agentData[0], agentData[1], agentData[2], showImage, 130, 100);
        me.renderSection(section, "#agentlayout2", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
    }
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");
    var options = {
      text0: me.textEditorCollection[0],
      text3: me.textEditorCollection[3],
      text4: me.textEditorCollection[4],
      text5: me.textEditorCollection[5],
      text6: me.textEditorCollection[6]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  agentOptions: function(me, A1, A2, A3, image, imageWidth, imageHeight){
    modifier = function(a, id){
      return (a == false) ? false : {
        'id': id,
        'AgentName': a.AgentName,
        'AgentTitle': a.AgentTitle,
        'AgentEmail': a.AgentEmail,
        'AgentPhonePrimary': a.AgentPhonePrimary.replace(/\+1/g,""),
        'AgentPhoto': image ? me.generateImage(imageWidth, imageHeight, a.AgentPhoto, true) : false,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight
      }
    };
    return { 'Agent1': modifier(A1, 0), 'Agent2': modifier(A2, 1), 'Agent3': modifier(A3, 2)  }
  },
  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;

    var clssName = "."+el.data("value"),
    x = [],
    y = ["Name", "Title", "Phone", "Email"],
    i;

    var count = 0;
    $.each($(clssName+" tr"), function(index, value) {
     $(value).find("td").each(function(index1, value1) {
        $(value1).find("div").each(function(index2, value2) {
          x[count] = $(value2).html();
          count++;
        });
      });
    });

    for (i = 0; i < y.length; i++) {
      content += '<div width="100%"><input style="width:100%;" placeholder="' + y[i] + '" type="text" value="' + x[i] + '"/></div>';
    };

    var html = '' +
      '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
      '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
      '</div>' 
    '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
      $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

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
        x[index] = $(value).find('input').val();
      });
      $(".js-edit-box").remove();
      
     content =  
        "<tr>"+
          "<td align=left valign=bottom>"+
            "<div style='word-break: break-word; color: #717073; font-size: 16px; line-height: 18px; font-family: HNCn; text-transform: uppercase;'>"+x[0]+"</div>"+
            "<div style='word-break: break-word; color: #A1A1A4; font-size: 13px;line-height: 18px;font-family: HNCn;'>"+x[1]+"</div>"+
            "<div style='word-break: break-word; color: #A1A1A4; font-size: 14x;line-height: 18px;font-family: HNCn;'>"+x[2]+"</div>"+
            "<div style='word-break: break-word; color: #A1A1A4; font-size: 14px;line-height: 18px;font-family: HNCn;'>"+x[3]+"</div>"+
          "</td>"+
        "</tr>";
      $(clssName+" tbody").empty().html(content);
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}