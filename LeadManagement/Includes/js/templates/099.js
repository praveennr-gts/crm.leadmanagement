var template = {
  "version": 2.1,               
  "documenttype":"flyer",
  "templayouts": { 
    "agent": 0,
    "text": 0 
  },
  "imageasbackground": true,
  "multipleagents": true,
  "pdfsettings": {
    "page-height" : "5.50in",
    "page-width" : "8.50in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'HNBdCn', file: 'HelveticaNeueLTPro-BdCn.otf'},
            {name: 'HNCn',   file: 'HelveticaNeueLTPro-Cn.otf'},
            {name: 'HNLt', file: 'HelveticaNeueLTPro-Lt.otf'},
            {name: 'HNLtCn',   file: 'HelveticaNeueLTPro-LtCn.otf'},
            {name: 'HNMdCn', file: 'HelveticaNeueLTPro-MdCn.otf'},
            {name: 'Sentinel-Book',   file: 'Sentinel-Book.otf'}],
  "menu": {
      "header":false,
      "image":false,
      "text":false,
      "agent": {
        "active":true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            { "id":0, "active":true, "name":"1 agent"},
            { "id":1, "active":false, "name":"2 agents"},
            { "id":2, "active":false, "name":"3 agents"}
          ]
        },
        "content":{
          "options":[
            {"id":0, "active":true , "name":"Headshot"},
            {"id":1, "active":false, "name":"Text-only"}
          ]
        }
      },
      "footer":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header": 'content1',
    "text":   'content2',
    "agent":  'content3',
    "image":  'content4'
    
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme=[0,0,0];

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURLWhite': me.new_companyLogo(AD, 'white'),
      'LogoURLDark': me.new_companyLogo(AD, 'black'),
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

     var date1="", date2="", time1="", p = me.currentTemplateParams, OpenHouse;
       
    if(p.Listing.OpenHouseTime != '' && p.Listing.OpenHouseTime != null)
    {
      time1 = ""+p.Listing.OpenHouseTime;
    }
    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    if(p.Listing.OpenHouseDate != '' && p.Listing.OpenHouseDate != null)
      {
        date1 = p.Listing.OpenHouseDate;
        var date1_split = date1.split("/");
        date1 = monthNames[parseInt(date1_split[0])-1]+" "+date1_split[1]+", "+date1_split[2];
      }
    if(date1 != '' && time1 != '')   
      OpenHouse ='Open House: '+ date1 +', '+ time1;

    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'height':'95px',
      'width': 800,
      'text' : "JUST LISTED",
      'type': "single-row",
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': me.listingData.Bedroom + " BEDS  / " + me.listingData.BathsCombined + " BATH " ,
       'width' : "130px",
      'type': "single-row"
    },{
      'id': 4,
      'text': me.listingData.SqFeetInteriorDisplay +' ' + "APPROX INT SF",
      'type': "single-row"
     },{
      'id': 5,
      'height':'80px',
      'width':330,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#A5A6A9"
     },{
      'id': 6,
      'text': "CC: "+me.listingData.MonthlyCCMaintainence+" / MO",
      'type': "single-row"
    },{
      'id': 7,
      'text':'RET: '+ me.listingData.RealEstateTaxMonthly+" / MO",
      'type': "single-row"
    },{
      'id': 8,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 9,
      'text': me.listingData.SqFeetExteriorDisplay,
      'type': "single-row"
    },{
      'id': 10,
      'text': "0,000 APPROX EXT SF",
      'type': "single-row"
    },{
      'id': 11,
      'text': "TYPE",
      'type': "single-row"
    }];
   console.log(me.listingData.MonthlyCCMaintainence);
    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true); 
    me.template.changeAgentLayout("0", me, true, "layout"); 
    me.template.changeImageLayout("0", me, true); 
    //me.template.customTextLayout(me);
  },
  //-------------sections--------------
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'text3': me.textEditorCollection[3],
      'logo': { 'url': p.LogoURLDark}
    };
    me.renderSection(section, "#headerlayout1", options, "header");
  },
  changeTextLayout : function(layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    var p = me.currentTemplateParams;
    var options = {
      "logo": { "url": p.LogoURLDark},
      'text2': me.textEditorCollection[2],
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'text6': me.textEditorCollection[6],
      'text7': me.textEditorCollection[7],
      'text8': me.textEditorCollection[8],
      'text9': me.textEditorCollection[9],
      'text10': me.textEditorCollection[10],
      'text11': me.textEditorCollection[11]
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) { //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout);

      if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
      if (action=="content") me.selectedAgentContent = layout;

      var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
      switch (parseInt(me.selectedAgentLayout)) {
          case 0:
            options = { 
              "agent": me.template.agentOptions(me, agentData[0], showImage, 0, 165, 135) 
            };
            me.renderSection(section, "#agentlayout1", options, "agent");
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
            me.bindEditButtonEvent();
            console.log(options)
          break;
          case 1:
            options = {
                top: { 
                  "agent": me.template.agentOptions(me, agentData[1], showImage, 0, 165, 135) 
                },
                bottom: { 
                  "agent": me.template.agentOptions(me, agentData[0], showImage, 0, 165, 135) 
                }
            }; 
            me.renderSection(section, "#agentlayout2", options, "agent");
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
            me.bindEditButtonEvent();
            console.log(options)
          break;
          case 2:
            options = {
              top: { 
                  "agent": me.template.agentOptions(me, agentData[2], showImage, 0, 130, 75) 
                },
               middle: { 
                  "agent": me.template.agentOptions(me, agentData[1], showImage, 0, 130, 75) 
                },
                bottom: { 
                  "agent": me.template.agentOptions(me, agentData[0], showImage, 0, 130, 75) 
                }
            }; 
            me.renderSection(section, "#agentlayout3", options, "agent");
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
            me.bindEditButtonEvent();
          break;
      }
  },

  changeImageLayout: function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-images:visible"),
      p = me.currentTemplateParams;

    //          H  , W   
    var size = [585, 1074];
    var images = me.renderImage(size);
    var options = {
      'image': {
        'height': size[0],
        width: size[1],
        url: images[0],
        urlO: me.cachedImages[0]
      }
    };
    me.renderSection(section, "#imagelayout1", options, "image");
  },
  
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

  agentOptions: function(me, agent, image, id, imageWidth, imageHeight) {
    // var imageWidth = 110,
    //   imageHeight = 100;
    // console.log(image)
    modifier = function(agent) {
      return (agent == false) ? false : {
        'id': id,
        'AgentName': agent.AgentName,
        'AgentPhonePrimary': agent.AgentPhonePrimary,
        'AgentPhoneMobile': agent.AgentPhoneMobile,
        'AgentTitle': agent.AgentTitle,
        'Agentdesignation' : agent.AgentDesignation,
        'AgentEmail': agent.AgentEmail,
        'websiteURL': me.listingData.SeoURL,
        'image': image != false ? me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, false) : false,
        'width': imageWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    };
    return modifier(agent);
  },
  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;

    var clssName = "."+el.data("value");
    console.log(clssName)
    var x = [],
      y = ["Name", "AgentDesignation", "Phone", "email", "title"],
      i;

    // $.each($(".js-agent-details tr"), function(index, value) {

    //   y[index] = $(value).find("td:first-child").find("div").first().text();
    // });

    var count = 0;
    $.each($(clssName+" tr"), function(index, value) {
     $(value).find("td").each(function(index1, value1) {
        $(value1).find("div").each(function(index2, value2) {          
          x[count] = $(value2).text();
          //alert(count +"- "+ $(value2).text())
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
          x[index] = $(value).find('input').val();
      });
      $(".js-edit-box").remove();
      
      content = "<tr>"+
                  "<td align=left valign=top>"+  
                    "<div style='word-break: break-word;font-size:18px;color:#717073;font-weight:bold;font-family: HNCn;text-transform: uppercase;'>"+x[0]+"</div>"+
                    "<div style='word-break: break-word;font-size:13px;color:#A1A1A4;font-family: HNCn;margin-top:5px;'>"+x[1]+"</div>"+
                   " <div style='word-break: break-word;font-size:13px;color:#A1A1A4;font-family: HNCn;margin-top:5px;'>"+x[2]+"</div>"+
                    "<div style='word-break: break-word;font-size:13px;color:#A1A1A4;font-family: HNCn;margin-top:5px;'>"+x[3]+"</div>"+
                    "<div style='word-break: break-word;font-size:13px;color:#A1A1A4;font-family: HNCn;margin-top:5px;'>"+x[4]+"</div>"+
                  "</td>"+
                "</tr>";
      $(clssName+" tbody").empty().html(content);
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}
