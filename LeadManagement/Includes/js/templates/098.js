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
    "page-height" : "5.50in",     //(5.5+.13)*130= 732
    "page-width" : "8.50in",      //(8.5+.13)*130= 1122
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "supportForAgentCustomization": true,
  "fonts": [{name: 'HNBdCn', file: 'HelveticaNeueLTPro-BdCn.otf'},
            {name: 'HNCn',   file: 'HelveticaNeueLTPro-Cn.otf'},
            {name: 'HNLt', file: 'HelveticaNeueLTPro-Lt.otf'},
            {name: 'HNLtCn', file: 'HelveticaNeueLTPro-LtCn.otf'},
            {name: 'HNMdCn', file: 'HelveticaNeueLTPro-MdCn.otf'},
            {name: 'Sentinel-Book', file: 'Sentinel-Book.otf'},
            {name: 'Sentinel-Bold', file: 'Sentinel-Bold.otf'}],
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
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    }; 

    var p = me.currentTemplateParams;
       
    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 1,
      'text': "JUST SOLD",
      'type': "single-row",
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description"
    },{
      'id': 3,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
    },{
      'id': 4,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 5,
      'height':'50px',
      'width':795,
      'text': me.buildString([me.listingData.Address]),
      'type': "single-row",
      'color':"#A5A6A9"
     }];

    //load each section
    me.template.changeHeaderLayout("0", me, true);
    me.template.changeTextLayout("0", me, true);
    me.template.changeAgentLayout("0", me, true, "layout");
  },

  //-------------sections--------------
  
  changeHeaderLayout : function(layout, me, add){
    var section = add,
        p = me.currentTemplateParams;
  
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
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
    };
    me.renderSection(section, "#textlayout1", options, "text");
  },
  
  changeAgentLayout : function (layout, me, add, action, selectedAgentData, id, showShowingAgentText) {  //selectedAgentData comes from the 'modal' used to edit agent data
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout);

      if (action=="layout") me.selectedAgentLayout = layout; //move this inside changeAgentLayout after each template is update to v2
      if (action=="content") me.selectedAgentContent = layout;
    
    var showImage = (parseInt(me.selectedAgentContent) == 0) ? true : false;
    switch (parseInt(me.selectedAgentLayout)) {
      case 0:
        options = {
          bottom: {
            "agent": me.template.agentOptions(me, agentData[0], showImage, 0, 165, 130)
          }
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
      break;
      case 1:
        options = {
          top: {
            "agent": me.template.agentOptions(me, agentData[1], showImage, 0, 165, 130)
          },
          bottom: {
            "agent": me.template.agentOptions(me, agentData[0], showImage, 1, 165, 130)
          }
        }; 
        me.renderSection(section, "#agentlayout1", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
      break;
      case 2:
        options = {
          top: {
            "agent": me.template.agentOptions(me, agentData[2], showImage, 0, 130, 75)
          },
          middle: {
            "agent": me.template.agentOptions(me, agentData[1], showImage, 1, 130, 75)
          },
          bottom: {
            "agent": me.template.agentOptions(me, agentData[0], showImage, 2, 130, 75)
          }
        }; 
        me.renderSection(section, "#agentlayout1", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
      break;
    }
  },

  agentOptions: function(me, agent, image, id, imageWidth, imageHeight) {
    // var imageWidth = 165,
    //   imageHeight = 135;
    // console.log(image)
    modifier = function(agent) {
      return (agent == false) ? false : {
        'id': id,
        'AgentName': agent.AgentName,
        'AgentPhonePrimary': agent.AgentPhonePrimary,
        'AgentPhoneMobile': agent.AgentPhoneMobile,
        'AgentPhoneOffice': "212-612-9609",
        'AgentDesignation': agent.AgentDesignation,
        'AgentTitle': agent.AgentTitle,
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
    var x = [],
        y = ["Name", "Designation", "Phone", "Email", "Title"],
        i;

    var count = 0;
    $.each($(clssName+" tr"), function(index, value) {
     $(value).find("td").each(function(index1, value1) {
        $(value1).find("div").each(function(index2, value2) {          
          x[count] = $(value2).text();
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
      '</div>' +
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
                    "<div style='word-break:break-word; font-size:14px; color:#717073; font-family: HNCn; font-weight:bold; text-transform:uppercase;'>"+x[0]+"</div>"+
                    "<div style='word-break:break-word; font-size:12px; color:#9C9DA1; font-family: HNCn; margin-top:5px;'>"+x[1]+"</div>"+
                    "<div style='word-break:break-word; font-size:12px; color:#9C9DA1; font-family: HNCn; margin-top:5px;'>"+x[2]+"</div>"+
                    "<div style='word-break:break-word; font-size:12px; color:#9C9DA1; font-family: HNCn; margin-top:5px;'>"+x[3]+"</div>"+
                    "<div style='word-break:break-word; font-size:12px; color:#9C9DA1; font-family: HNCn; margin-top:5px;'>"+x[4]+"</div>"+
                  "</td>"+
                "</tr>";
      $(clssName+" tbody").empty().html(content);
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}