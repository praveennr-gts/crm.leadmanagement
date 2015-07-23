var template = {
   "documenttype":"newsletter",
   "templayouts": { 
      "agent": 0,
      "text": 0 
   },
   "imageasbackground": false,
   "multipleagents": false,
   "layouts":[
      {
         "name":"header",
         "layouts":[
            {
               "id":0,
               "name":"logo left"
            },
            {
               "id":1,
               "name":"logo right"
            }
         ]
      },{
         "name":"image",
         "layouts":''
      },{
         "name":"text",
         "layouts":[
            {
               "id":0,
               "name":"right"
            },
            {
               "id":1,
               "name":"left"
            }
         ]
      },{
         "name":"agent",
         "layouts":[
            {
               "id":0,
               "name":"default"
            },
            {
               "id":1,
               "name":"custom"
            }
         ],
         "content":[
            {
               "id":0,
               "name":"standard a"
            },
            {
               "id":1,
               "name":"standard b"
            }
         ]
      },{
         "name":"footer",
         "layouts":[
            {
               "id":0,
               "name":"centered"
            },
            {
               "id":1,
               "name":"left aligned"
            }
         ]
      },{
         "name":"theme",
         "layouts":''
      }
   ],
   "html": '<table class="js-main-table main-table" bgcolor="#FFFFFF" style="background-color:#FFF" border="0" cellpadding="0" cellspacing="0" width="100%">' + 
    '<tr>' + 
        '<td>' +
            '<table align="center" border="0" cellpadding="0" cellspacing="0" width="600" bgcolor="#E6F0EF" style="background-color:#E6F0EF; margin:auto;">' +
                '<tr>' +
                    '<td>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%" bgcolor="#002349" style="background-color:#002349">' +
                            '<tr width="100%">' +
                                '<td class="js-header-logo" style="border:none;margin: 0; padding: 10px; width:280px">' +
                                '</td>' +
                                '<td class="js-header-title" align="center" style="border:none;margin:0; padding:10px; width:280px; font-family: times new roman,times,serif; font-size: 20px; color:#FFF;">' +
                                    'Debuting to the Market' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td class="js-drop-zone js-big-image" height="400" width="600" bgcolor="#DDD" align="center" style="color:#FFFFFF; font-size:12px;">' +
                        'Drop image here' + 
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td>' +
                        '<table border="0" cellpadding="0" cellspacing="0" width="100%">' +
                            '<tr>' +
                                '<td style="padding:10px">' +
                                    '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFFFFF" style=" background-color: #FFF">' +
                                        '<tr>' +
                                            '<td class="js-small-image" width="160" style="padding: 10px;" valign="top">' +
                                                '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#DDD" height="120" width="160">' +
                                                    '<tr>' +
                                                        '<td class="js-drop-zone" align="center" bgcolor="#DDD" height="100%" width="100%" style="color:#FFFFFF; font-size:12px;">Drop image here</td>' +
                                                    '</tr>' +
                                                '</table>' +
                                            '</td>' +
                                            '<td class="js-text-content" style="padding:5px 10px" width="420">' +
                                                '<table border="0" cellspacing="0" cellpadding="5">' +
                                                    '<tr>' +
                                                        '<td class="js-short-address" style="color:#4AB4C4; font-size:18px; font-weight:bold; font-family: times new roman,times,serif; padding:5px 0"></td>' +
                                                    '</tr>' +
                                                    '<tr>' +
                                                        '<td class="js-property-description" style="font-size:14px; color:#666; font-family: times new roman,times,serif; padding:0 10px 10px 0;"></td>' +
                                                    '</tr>' +
                                                    '<tr>' +
                                                        '<td>' +
                                                            '<table border="0" cellpadding="0" cellspacing="0" align="right">' +
                                                                '<tr>' +
                                                                    '<td align="right">' +
                                                                        '<table bgcolor="#4AB4C4" border="0" cellpadding="0" cellspacing="0" style="border-radius:5px; background-color: #4AB4C4 !important">' +
                                                                            '<tr>' + 
                                                                                '<td style="padding:5px 10px 5px 10px;">' +
                                                                                    '<a class="js-property-details" href="" style="color:#FFF; text-decoration:none; text-shadow:0px 2px 2px #3a5606; font-size:14px; margin-right:5px; font-family: times new roman,times,serif;">Complete Details</a>' +
                                                                                '</td>' +
                                                                            '</tr>' +
                                                                        '</table>' +
                                                                    '</td>' +
                                                                    '<td align="right" style="padding:0 0 0 3px">' +
                                                                        '<table bgcolor="#4AB4C4" border="0" cellpadding="0" cellspacing="0" style="border-radius:5px; background-color: #4AB4C4 !important">' +
                                                                            '<tr>' + 
                                                                                '<td style="padding:5px 10px 5px 10px;">' +
                                                                                    '<a href="#" style="color:#FFF; text-decoration:none; text-shadow:0px 2px 2px #3a5606; font-size:14px; font-family: times new roman,times,serif;">Search More Homes</a>' +
                                                                                '</td>' +
                                                                            '</tr>' +
                                                                        '</table>' +
                                                                    '</td>' +
                                                                '</tr>' +
                                                            '</table>' +
                                                        '</td>' +
                                                    '</tr>' +
                                                '</table>' +
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
                '<tr>' +
                    '<td style="padding:0 10px">' +
                        '<table border="0" cellpadding="0" cellspacing="0" bgcolor="#FFF" width="100%" style="color:#FFF; color:#666; background-color: #FFF">' +
                            '<tr>' +
                                '<td class="js-agent-details" width="480" align="left" valign="top" style="padding:10px;">' +
                                    '<table style="font-family: times new roman,times,serif;" border="0" cellpadding="0" cellspacing="0">' +
                                        '<tr>' +
                                            '<td>' + 
                                                '<div style="color:#333; font-size:15px; padding:0 0 3px 3px; font-weight:bold; border-bottom:1px solid #333;">' +
                                                    '<a style="color:#333; text-decoration:none;" class="js-agent-name" target="_blank"></a>' +
                                                '</div>' +
                                                '<div class="js-agent-title js-hidden-empty" style="padding-top:5px; padding-left:3px; font-size:13px; color:#333; display: none;"></div>' +
                                                '<div class="js-agent-email" style="padding-top:2px; padding-left:3px; font-size:13px; color:#333;"></div>' +
                                                '<div class="js-agent-phoneM" style="padding-top:2px; padding-left:3px; font-size:13px; color:#333;"></div>' +
                                            '</td>' +
                                        '</tr>' +
                                    '</table>' +
                                '</td>' +
                                '<td class="js-agent-photo" width="80" align="right" height="102" valign="top" style="padding:10px"></td>' +
                            '</tr>' +
                        '</table>' +
                    '</td>' +
                '</tr>' +
                '<tr bgcolor="#002349" style="color:#FFFFFF;">' +
                    '<td class="js-footer" valign="top" style="padding: 10px; font-size:13px; text-align:center; font-family: times new roman,times,serif;"></td>' +
                '</tr>' +
            '</table>' +
        '</td>' +
    '</tr>' +
'</table>'
}