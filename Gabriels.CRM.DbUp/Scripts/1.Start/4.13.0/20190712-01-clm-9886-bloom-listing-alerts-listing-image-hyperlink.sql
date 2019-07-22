
IF (DB_NAME() = 'CRM')
BEGIN

		-- 5
		UPDATE EmailTemplate 
		SET Body = 
		'<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
			<ul>
				<li>{{#Listings}}</li>
				<li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
				<li>{{/Listings}}</li>
			</ul>
			</div>
			<div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
				<center>
					<table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
						<tbody>
							<tr>
								<td align="center" style="border-collapse:collapse" valign="top">
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#6c405b;" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="left" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" style="color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
																		<tbody>
																			<tr>
																				<td align="left" width="77"><img alt="For Sale" height="74" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/logo-just-listed.png" width="67" /></td>
																				<td valign="top">
																					<p style="margin-top:3px; margin-bottom:0px;">Check our latest listings just listed! Shop for single-family homes, condos, townhomes &ndash; even homes not yet on the market, such as pre-foreclosures.</p>
																				</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="center" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" width="500">
																		<tbody>
																			<tr>
																				<td align="left" style="border-collapse:collapse">{{#Listings}}
																					<table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
																						<tbody>
																							<tr>
																								<td colspan="2"><img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/dot-just-listed.png" width="11" />
																									<a href="{{{SeoURL}}}" target="_blank"> <span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a>
																								</td>
																							</tr>
																							<tr height="10"> </tr>
																							<tr>
																								<td align="left" width="110">
																									{{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
																										<img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="100" />
																									{{#SeoURL}}</a>{{/SeoURL}}
																								</td>
																									<td valign="top" width="390">{{#Bedroom}}
																										<p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
																										<p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
																										<p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
																										<p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
																											<a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
																										</p>
																								  </td>
																							</tr>
																							<tr>
																								<td colspan="2">
																									<p style="margin-top:10px; margin-bottom:0px;">{{{CommentsLong}}}</p>
																								</td>
																							</tr>
																							<tr height="20"> </tr>
																						</tbody>
																					</table> {{/Listings}}</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#dfdfdf;" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="left" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" style="color:#646464;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
																		<tbody>
																			<tr>
																				<td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" /></td>
																				<td style="line-height:1.0em" valign="top">
																					<p>Name: {{AgentName}}</p>
																					<p>{{AgentTitle}}</p>
																					<p>Phone: {{AgentPhonePrimary}}</p>
																					<p>Office: {{AgentPhoneOffice}}</p>
																					<p>Email: {{AgentEmail}}</p>
																					<p>Website: <a href="{{AgentUrl}}" target="_blank">Link</a></p>
																				</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
								</td>
							</tr>
						</tbody>
					</table>
				</center>
			</div>'
		WHERE IdEmailTemplate = 5
	
	    -- 40
		UPDATE EmailTemplate set Body = 
			'<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
        <ul>
            <li>{{#Listings}}</li>
            <li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
            <li>{{/Listings}}</li>
        </ul>
    </div>
    <div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
        <center>
            <table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
                <tbody>
                    <tr>
                        <td align="center" style="border-collapse:collapse" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#002349" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="width:100%;color:#fff;font-size:12px;line-height:160%;font-weight:600">
                                                                <tbody>
                                                                    <tr>
                                                                        <td width="10"></td>
                                                                        <td align="left" width="300"><img alt="Holiday greeting" height="31" src="http://npgimages.gabriels.net/CRM/logos/soleilsir.png" width="200" /></td>
                                                                        <td valign="top">
                                                                            <p style="margin-bottom:0px;margin-top:5px;font-size:1.4em">Just Listed</p>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="center" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" style="border-collapse:collapse">{{#Listings}}
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td colspan="2"><a href="{{{SeoURL}}}" target="_blank"><span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a></td>
                                                                                    </tr>
                                                                                    <tr height="10"> </tr>
                                                                                    <tr>
                                                                                        <td align="left" width="110">
                                                                                            {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                                <img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="100" />
                                                                                            {{#SeoURL}}</a>{{/SeoURL}}
                                                                                        </td>
                                                                                        <td valign="top" width="390">{{#Bedroom}}
                                                                                            <p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
                                                                                                <a href="https://maps.google.com/?q={{Latitude}},{{Longitude}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
                                                                                            </p>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <p style="margin-top:10px; margin-bottom:0px;">{{{CommentsLong}}}</p> {{#PostedDaysAgo}}
                                                                                            <p style="margin-top:10px; margin-bottom:0px;">Posted {{PostedDaysAgo}}</p> {{/PostedDaysAgo}}</td>
                                                                                    </tr>
                                                                                    <tr height="20"> </tr>
                                                                                </tbody>
                                                                            </table> {{/Listings}}</td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color: rgb(223, 223, 223);" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse: collapse;" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse: collapse;">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color: rgb(100, 100, 100); line-height: 160%; font-family: Helvetica,Arial,sans-serif; font-size: 12px; font-weight: 600;" width="100%">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" width="140">
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="color: rgb(100, 100, 100); line-height: 16.2px; font-family: Helvetica, Arial, sans-serif; font-size: 12px; font-weight: 600; background-color: rgb(223, 223, 223);">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=0&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="120" /></td>
                                                                                        <td style="padding: 0in;">
                                                                                            <p style="font-family:; font-size: 10pt;"><b>{{AgentName}}</b>
                                                                                                <br /> {{AgentDesignation}}</p> <span style="font-family:; font-size: 9pt;">Soleil Sotheby&#39;s International Realty<br />                8502 Ventnor Ave<br />                Margate City, NJ 08402<br />                c. {{AgentPhonePrimary}}</span>
                                                                                            <p>{{AgentPhoneOffice}}
                                                                                                <br /> {{AgentEmail}}
                                                                                                <br /> <a href="{{AgentUrl}}" target="_blank">SOLEILSIR.COM</a></p>
                                                                                        </td>
                                                                                    </tr>
                                                                                </tbody>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </center>
    </div>'	
	WHERE IdEmailTemplate = 40
	
		-- 57
		UPDATE EmailTemplate set Body = 
		'<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
			<ul>
				<li>{{#Listings}}</li>
				<li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
				<li>{{/Listings}}</li>
			</ul>
		</div>
		<div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
			<center>
				<table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
					<tbody>
						<tr>
							<td align="center" style="border-collapse:collapse" valign="top">
								<table align="center" border="0" cellpadding="10" cellspacing="0" height="165" style="background-color: rgb(0, 35, 73);" width="595">
									<tbody>
										<tr>
											<td align="center" style="border-collapse:collapse" valign="top"><img height="161" src="http://npgimages.gabriels.net/crm/misc/DU.jpg" title="Your Daily Property Update" width="562" /></td>
										</tr>
									</tbody>
								</table>
								<table border="0" cellpadding="0" cellspacing="0" height="456" style="background-color: rgb(255, 255, 255);" width="598">
									<tbody>
										<tr>
											<td align="center" style="border-collapse:collapse" valign="top">
												<table border="0" cellpadding="20" cellspacing="0" width="100%">
													<tbody>
														<tr>
															<td align="center" style="border-collapse:collapse">
																<table border="0" cellpadding="0" cellspacing="0" height="399" width="500">
																	<tbody>
																		<tr>
																			<td align="left" style="border-collapse:collapse">{{#Listings}}
																				<table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
																					<tbody>
																						<tr>
																							<td colspan="2"><img height="11" src="http://npgimages.gabriels.net/crm/misc/blue-dot.png" title="blue-dot.png" width="11" />&nbsp;<a href="{{{SeoURL}}}" target="_blank"><span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a></td>
																						</tr>
																						<tr height="10"> </tr>
																						<tr>
																							<td align="left" width="110">
																								{{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
																									<img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="100" />
																								{{#SeoURL}}</a>{{/SeoURL}}
																							</td>
																							<td valign="top" width="390">{{#Bedroom}}
																								<p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
																								<p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
																								<p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
																								<p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
																									<a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
																								</p>
																							</td>
																						</tr>
																						<tr>
																							<td colspan="2">
																								<p style="margin-top:10px; margin-bottom:0px;">{{{CommentsLong}}}</p> {{#PostedDaysAgo}}
																								<p style="margin-top:10px; margin-bottom:0px;">Posted {{PostedDaysAgo}}</p> {{/PostedDaysAgo}}</td>
																						</tr>
																						<tr height="10"> </tr>
																					</tbody>
																				</table> {{/Listings}}</td>
																		</tr>
																	</tbody>
																</table>
															</td>
														</tr>
													</tbody>
												</table>
											</td>
										</tr>
									</tbody>
								</table>
								<table border="0" cellpadding="0" cellspacing="0" height="153" style="background-color: rgb(0, 35, 73);" width="601">
									<tbody>
										<tr>
											<td align="center" style="border-collapse:collapse;border:1px solid #cdcdcd" valign="top">
												<table border="0" cellpadding="10" cellspacing="0" height="147" style="background-color: rgb(0, 35, 73);" width="597">
													<tbody>
														<tr>
															<td style="border-collapse:collapse">
																<table border="0" cellpadding="5" cellspacing="0" height="91" style="font-family: &quot;Helvetica Neue&quot;,Helvetica,Arial,sans-serif; line-height: 13px; color: rgb(100, 100, 100); font-size: 12px; background-color: rgb(0, 35, 73);" width="573">
																	<tbody>
																		<tr>
																			<td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" /></td>
																			<td style="line-height:1.0em" valign="top">
																				<p>Name: {{AgentName}}</p>
																				<p>Phone: {{AgentPhonePrimary}}</p>
																				<p>Office: {{AgentPhoneOffice}}</p>
																				<p>Email: {{AgentEmail}}</p>
																				<p>Website: <a href="{{AgentUrl}}" style="color:#CCC" target="_blank">Link</a></p>
																			</td>
																		</tr>
																	</tbody>
																</table>
															</td>
														</tr>
													</tbody>
												</table>
											</td>
										</tr>
									</tbody>
								</table>
							</td>
						</tr>
					</tbody>
				</table>
			</center>
		</div>'	
	WHERE IdEmailTemplate = 57
	
	    -- 4083
		UPDATE EmailTemplate set Body = '<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
        <ul>
            <li>{{#Listings}}</li>
            <li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
            <li>{{/Listings}}</li>
        </ul>
    </div>
    <div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
        <center>
            <table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
                <tbody>
                    <tr>
                        <td align="center" style="border-collapse:collapse" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse;background-color:#ffffff" valign="top">
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left"><img src="https://s3.amazonaws.com/xcelerate.media/[2b751701-08db-4e74-aeb9-2584444542ce]Just-Listed1.jpg" title="Just-Listed1.jpg" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="center" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" style="border-collapse:collapse">{{#Listings}}
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td colspan="2"><img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/dot-just-listed.png" width="11" />
                                                                                            <a href="{{{SeoURL}}}" target="_blank"> <span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr height="10"> </tr>
                                                                                    <tr>
                                                                                        <td align="left" width="110">
                                                                                            {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                                <img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="150" />
                                                                                            {{#SeoURL}}</a>{{/SeoURL}}
                                                                                        </td>
                                                                                        <td style="padding-left:10px" valign="top" width="390">{{#Bedroom}}
                                                                                            <p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
                                                                                                <a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
                                                                                            </p>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <p style="margin-top:10px; margin-bottom:0px;min-height:50px;text-overflow: ellipsis;">{{{CommentsShort}}}</p> {{#PostedDaysAgo}}
                                                                                            <p style="margin-top:10px; margin-bottom:0px;">Posted {{PostedDaysAgo}}</p> {{/PostedDaysAgo}}</td>
                                                                                    </tr>
                                                                                    <tr height="20"> </tr>
                                                                                </tbody>
                                                                            </table> {{/Listings}}</td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#dfdfdf;" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#646464;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" width="50"><img alt="profile" src="https://s3.amazonaws.com/xcelerate.media/[45df1982-7d1d-473a-af94-7bd32f70f946]lenihensir-logo.png" title="lenihensir-logo.png" /></td>
                                                                        <td style="line-height:1.0em;padding-left:10px" valign="top">
                                                                            <p>Lenihan Sotheby&#39;s International Realty</p>
                                                                            <p>Phone: 502-371-9074</p>
                                                                            <p>Email: <a href="mailto:hello@lsir.com" target="_blank">hello@lsir.com </a></p>
                                                                            <p>Web: <a href="http://www.lsir.com" target="_blank">lsir.com</a></p>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </center>
    </div>' WHERE IdEmailTemplate = 4083
	
	    -- 4090
		UPDATE EmailTemplate set Body = '<div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
        <center>
            <table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
                <tbody>
                    <tr>
                        <td align="center" style="border-collapse:collapse" valign="top">
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#FFF;" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="10" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="center" style="border-right:2px solid #000" width="350"><img alt="Just Listed" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/hgchristie/hgchristie-logo_1.png" width="200" /></td>
                                                                        <td align="center" width="300"><img alt="logo" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/hgchristie/hgchristie-logo_2.png" width="150" /></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <hr />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="center" style="padding-right:5px" width="30">
                                                                            <a href="https://www.facebook.com/HGChristie"><img alt="facebook" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_facebook.png" width="30" /></a>
                                                                        </td>
                                                                        <td align="center" style="padding-right:5px" width="30">
                                                                            <a href="https://twitter.com/hgchristie"><img alt="twitter" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_twitter_hg.png" width="30" /></a>
                                                                        </td>
                                                                        <td align="center" style="padding-right:5px" width="30">
                                                                            <a href="https://www.youtube.com/user/hgchristie"><img alt="youtube" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_youtube_hg.png" width="30" /></a>
                                                                        </td>
                                                                        <td align="center" style="padding-right:5px" width="30">
                                                                            <a href="https://instagram.com/hgchristie/"><img alt="instagram" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_instagram_hg.png" width="30" /></a>
                                                                        </td>
                                                                        <td align="center" style="padding-right:5px" width="30">
                                                                            <a href="https://www.pinterest.com/hgchristie/"><img alt="pinterest" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_pinterest_hg.jpg" width="30" /></a>
                                                                        </td>
                                                                        <td align="center" style="padding-right:0px" width="30">
                                                                            <a href="mailto:{{AgentEmail}}"><img alt="email" height="auto" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/hgchristie/icon_mail_hg.png" width="30" /></a>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <hr />
                                                        </td>
                                                    </tr>
                                                    <tr style="background-color:#636466;color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;font-weight:600;">
                                                        <td align="center">Just Listed</td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <hr />
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="center" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" style="border-collapse:collapse">{{#Listings}}
                                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
                                                                                <tbody>
                                                                                    <tr>
                                                                                        <td colspan="2"><img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/dot-for-sale.png" width="11" /> <span style="font-size: 13px; color: rgb(28, 102, 199); margin-left: 3px; font-weight: bold;"><a href="{{{SeoURL}}}" style="font-size:13px;color:#1c66c7;margin-left:3px;" target="_blank">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</a></span></td>
                                                                                    </tr>
                                                                                    <tr height="10"> </tr>
                                                                                    <tr>
                                                                                        <td align="left" width="160">
                                                                                            {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                                <img alt="Property Thumnail" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="155" />
                                                                                            {{#SeoURL}}</a>{{/SeoURL}}
                                                                                        </td>
                                                                                        <td valign="top" width="340">{{#Bedroom}}
                                                                                            <p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
                                                                                            <p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
                                                                                                <a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
                                                                                            </p>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <p style="margin-top:10px; margin-bottom:0px;">{{{CommentsShort}}}</p>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr>
                                                                                        <td colspan="2">
                                                                                            <p style="margin-top:3px; margin-bottom:0px;">{{#CBSAName}}*Courtesy of: The Bahamas MLS{{/CBSAName}}</p>
                                                                                        </td>
                                                                                    </tr>
                                                                                    <tr height="20"> </tr>
                                                                                </tbody>
                                                                            </table> {{/Listings}}</td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="background-color:#dfdfdf;" width="550">
                                <tbody>
                                    <tr>
                                        <td align="center" style="border-collapse:collapse" valign="top">
                                            <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td align="left" style="border-collapse:collapse">
                                                            <table border="0" cellpadding="0" cellspacing="0" style="color:#646464;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                                <tbody>
                                                                    <tr>
                                                                        <td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" /></td>
                                                                        <td style="line-height:1.0em" valign="top">
                                                                            <p>Name: {{AgentName}}</p> {{#AgentTitle}}
                                                                            <p>{{AgentTitle}}</p> {{/AgentTitle}} {{#AgentPhoneMobile}}
                                                                            <p>Phone: {{AgentPhoneMobile}}</p> {{/AgentPhoneMobile}} {{#AgentPhoneOffice}}
                                                                            <p>Office: {{AgentPhoneOffice}}</p> {{/AgentPhoneOffice}}
                                                                            <p>Email: {{AgentEmail}}</p>
                                                                            <p>Website: <a href="{{AgentUrl}}" target="_blank">Link</a></p>
                                                                        </td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <table border="0" cellpadding="0" cellspacing="0" style="font-size:7.5pt; font-family:''Arial'',''sans-serif''; color:#666666;background-color:#FFF;text-align: left;" width="550">
                                <tbody>
                                    <tr>
                                        <td>
                                            <div>*The data relating to Bahamas real estate for sale/lease in this email comes in part from a cooperative data exchange program of the Bahamas Multiple Listing Service (MLS) in which these Brokers participate in the Bahamas Real Estate Association (BREA). The properties displayed may not be all of the properties in the Bahamas MLS database, or all of the properties listed with Brokers participating in the cooperative data exchange program. Properties listed by Brokers other than this Broker/Agent are marked with the IDX Symbol, indicating an agreement to exchange property information. Detailed information about such properties are noted as Courtesy of: The Bahamas MLS. Information provided is thought to be reliable but is not guaranteed to be accurate. You are advised to verify facts that are important to you. No warranties, expressed or implied, are provided for the data herein or for their use or interpretation by the user. This information is protected from unlawful duplication by copyright.</div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
        </center>
    </div>' WHERE IdEmailTemplate = 4090

		-- 8001
		UPDATE EmailTemplate set Body = '<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
    <ul>
        <li>{{#Listings}}</li>
        <li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
        <li>{{/Listings}}</li>
    </ul>
</div>
<div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
    <center>
        <table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
            <tbody>
                <tr>
                    <td align="center" style="border-collapse:collapse" valign="top">
                        <table border="0" cellpadding="0" cellspacing="0" style="background-color: #253F8E;" width="550">
                            <tbody>
                                <tr>
                                    <td align="center" style="border-collapse: collapse;" valign="top">
                                        <table border="0" cellpadding="30" cellspacing="0" width="100%">
                                            <tbody>
                                                <tr>
                                                    <td align="left" style="border-collapse: collapse;">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="line-height: 19.2px; font-size: 12px; font-weight: 600;">
                                                            <tbody>
                                                                <tr>
                                                                    <td width="10"></td>
                                                                    <td align="left" width="200"><img height="42" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/bright/Artisan_Logo.png" /></td>
                                                                    <td width="65"></td>
                                                                    <td style="font-size:14px; font-weight:normal; color:#ffffff;" width="200">Listing Just Listed</td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
                            <tbody>
                                <tr>
                                    <td align="center" style="border-collapse:collapse" valign="top">
                                        <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                            <tbody>
                                                <tr>
                                                    <td align="center" style="border-collapse:collapse">
                                                        <table border="0" cellpadding="0" cellspacing="0" width="500">
                                                            <tbody>
                                                                <tr>
                                                                    <td align="left" style="border-collapse:collapse">
                                                                        {{#Listings}}
                                                                        <table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
                                                                            <tbody>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                        <img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/dot-just-listed.png" width="11" />
                                                                                        <a href="{{{SeoURL}}}" target="_blank"> <span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr height="10"> </tr>
                                                                                <tr>
                                                                                    <td align="left" width="110">
                                                                                        {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                            <img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="100" />
                                                                                        {{#SeoURL}}</a>{{/SeoURL}}
                                                                                    </td>
                                                                                    <td valign="top" width="390">
                                                                                        {{#Bedroom}}
                                                                                        <p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
                                                                                        <p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
                                                                                        <p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
                                                                                        <p style="margin-bottom:3px;margin-top:0px;">
                                                                                            <span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span>
                                                                                            <a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"> <span style="font-weight:bold;color:#707070;">Map it</span> </a>
                                                                                        </p>
                                                                                    </td>
                                                                                </tr>
                                                                                <tr>
                                                                                    <td colspan="2">
                                                                                        <p style="margin-top:10px; margin-bottom:0px;">{{{CommentsLong}}}</p> {{#PostedDaysAgo}}
                                                                                        <p style="margin-top:10px; margin-bottom:0px;">Posted {{PostedDaysAgo}}</p> {{/PostedDaysAgo}}
                                                                                    </td>
                                                                                </tr>
                                                                                <tr height="20"> </tr>
                                                                            </tbody>
                                                                        </table> {{/Listings}}
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <table border="0" cellpadding="0" cellspacing="0" style="background-color:#dfdfdf;" width="550">
                            <tbody>
                                <tr>
                                    <td align="center" style="border-collapse:collapse" valign="top">
                                        <table border="0" cellpadding="20" cellspacing="0" width="100%">
                                            <tbody>
                                                <tr>
                                                    <td align="left" style="border-collapse:collapse">
                                                        <table border="0" cellpadding="0" cellspacing="0" style="color:#646464;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
                                                            <tbody>
                                                                <tr>
                                                                    <td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" /></td>
                                                                    <td style="line-height:1.0em" valign="top">
                                                                        <p>Name: {{AgentName}}</p>
                                                                        <p>{{AgentTitle}}</p>
                                                                        <p>Phone: {{AgentPhonePrimary}}</p>
                                                                        <p>Office: {{AgentPhoneOffice}}</p>
                                                                        <p>Email: {{AgentEmail}}</p>
                                                                        <p>Website: <a href="{{AgentUrl}}" target="_blank">Link</a></p>
                                                                    </td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </tbody>
        </table>
    </center>
</div>' WHERE IdEmailTemplate = 8001
	
		-- 9228
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" style="font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif;" width="600">
    <tbody>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr style="background-color:rgb(0, 35, 73)">
                            <td align="center" style="padding:27px 0px"><img src="{{TemplateHeaderLogo}}" /></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td style="color:#000;padding-left:15px;font-size:13px;padding:22px 30px 0px 30px;">
                                <div>
                                    Hey {{ContactFirstName}}
                                    <div style="text-indent: 30px;line-height: 22px;">Great news! A new listing that fits what you are looking for just came on the market.&nbsp;Please let me know if this property is of interest and we can schedule a time for you to see it in person.</div>
                                    <br /> Thanks,
                                    <br /> {{AgentName}}
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td>
                                <p style="border-top:1px solid #DDD"><span>&nbsp;</span></p>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                {{#Listings}}
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td align="center" style="color:#000817;font-weight:bold;font-size:16px;">{{Address}}., {{AddrCity}}, {{AddrStateAbbr}} {{AddrZip}} USA</td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="color:#1385C1;font-size:12px;">
                                {{#Bedroom}}{{/Bedroom}} {{#BathsFull}}{{/BathsFull}} {{#BathsPartial}}{{/BathsPartial}}
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="color:#1385C1;font-size:12px;">
                                    <tbody>
                                        <tr>
                                            <td style="border-right:1px solid #1385C1">{{Bedroom}}Bd&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsFull}}FBa&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsPartial}}HBa&nbsp;&nbsp;</td>
                                            <td>&nbsp;&nbsp;{{Price}}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table align="center" cellspacing="0" width="21%">
                                    <tbody>
                                        <tr>
                                            <td style="padding:5px 10px 5px 10px;background-color: #002349;text-align:center"><a href="{{{SeoURL}}}" style="text-decoration:none; font-family:''Segoe UI'',''sans-serif'';color:#FFF;font-size:13px" target="_blank"><span style="color:FFFFFE;font-size:13px">View more details</span></a></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <div>
                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                        <img alt="Property Thumnail" height="340" src="{{#PropertyThumbnail}}{{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" style="display:block" width="510" />
                                                    {{#SeoURL}}</a>{{/SeoURL}}                                                    
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:5px">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td width="255">
                                                                <div>{{#Photos.1}} <img alt="Photos" border="0" height="165" src="{{#Value}}{{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.1}}</div>
                                                            </td>
                                                            <td style="padding-left: 5px;" width="255">
                                                                <div>{{#Photos.2}} <img alt="Photos" border="0" height="165" src="{{#Value}}{{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.2}}</div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="color:#C80800">
                                                                <div style="font-size:14px;">{{#OpenHouseDate}}OpenHouse-{{OpenHouseDate}} {{OpenHouseTime}}{{/OpenHouseDate}}</div>
                                                            </td>
                                                            <td align="right">
                                                                <div style="margin-bottom:3px;margin-top:0px;"><a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="vertical-align:bottom;"><img src="https://s3.amazonaws.com/xcelerate.media/[b85c1bf0-8e7e-49c8-a844-856756c11afc]map_arrow.png" width="19" /> </span></a></div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr> </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="600">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div><span>&nbsp;</span></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="600">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <p style="border-top:1px solid #DDD">
                                                    <span><span>&nbsp;</span></span>
                                                </p>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table> {{/Listings}}
            </td>
        </tr>
        <tr style=" background-color: rgb(223, 223, 223);">
            <td style="padding:0px 30px;">
                <table border="0" cellpadding="0" cellspacing="0" style="font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif; font-size: 12px; font-weight: 600;" width="100%">
                    <tbody>
                        <tr>
                            <td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=130&amp;H=0&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="130" /></td>
                            <td style="padding-left:10px" valign="middle">
                                <div style="font-family:; font-size: 12px;color:#000;">
                                    {{AgentName}}
                                    <br /> {{AgentPhonePrimary}}
                                    <br /> <a href="mailto:{{AgentEmail}}" style="text-decoration:none;color:#000;" target="_blank"><span style="color:#000">{{AgentEmail}}</span></a>
                                    <br /> <a href="{{AgentUrl}}" style="text-decoration:none;color:#000;" target="_blank"><span style="color:#000">{{AgentUrl}}</span></a>
                                </div>
                            </td>
                            <td align="right"><img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/custom/PeaceSir/peaceSIRLogo_vert.png" style="display:block" width="180" /></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 9228
	
		-- 12704
		UPDATE EmailTemplate 
		set Body = '<table align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" width="100%">
    <tbody>
        <tr>
            <td align="center">
                <table align="center" bgcolor="#FFFFFF" border="0" cellpadding="0" cellspacing="0" class="js-drop-zone" width="650">
                    <tbody>
                        <tr class="js-drop-item" draggable="true">
                            <td align="center" style="padding: 30px 0px 30px 0px;">
                                <div class="js-editable-section editable-section" type="image">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tbody>
                                            <tr class="js-image-section">
                                                <td align="center">
                                                    <a href="javascript:void(0);" target="_blank"><img border="0" height="50" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/logos/dark/ttr.png" width="250" /> </a>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td style="border-top: 1px solid #002248;" valign="top">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top"></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr class="js-drop-item" draggable="true">
                            <td style="padding:30px 0;" valign="top">
                                <div class="js-editable-section editable-section" type="text">
                                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tbody>
                                            <tr class="js-text-section">
                                                <td align="center" valign="top"><span style="font-size:16px; font-family:Georgia,serif; color:#002248; line-height:18px; font-weight: normal;text-align:center;">Your best life begins with a home that inspires you</span></td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                {{#Listings}}
                                <table border="0" cellpadding="0" cellspacing="0" class="listings" width="100%">
                                    <tbody>
                                        <tr class="js-drop-item" draggable="true">
                                            <td valign="top">
                                                <div class="js-editable-section editable-section" type="image-text">
                                                    <table border="0" cellpadding="0" cellspacing="0" class="listings" width="100%">
                                                        <tbody>
                                                            <tr height="350">
                                                                <td valign="top">
                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                        <tbody>
                                                                            <tr class="js-image-section">
                                                                                <td align="center" style="padding:0px;" valign="top">
                                                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                        <img alt="Property Thumbnail" border="0" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="600" />
                                                                                    {{#SeoURL}}</a>{{/SeoURL}}                                                                                    
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top">
                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                        <tbody>
                                                                            <tr class="js-text-section">
                                                                                <td style="padding: 50px 40px 0px 30px;" valign="top">
                                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                        <tbody>
                                                                                            <tr>
                                                                                                <td height="25" style="padding-bottom:20px;" valign="top">
                                                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td align="left" style="font-size:20px; font-family:Georgia, serif; color:#002248; line-height:24px; font-weight: normal;text-align:center;" valign="top" width="100%">{{{Address}}}, {{AddrCity}}, {{AddrStateAbbr}}</td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td align="center" valign="top">
                                                                                                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td style="border-top: 1px solid #002248;" valign="top">
                                                                                                                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100">
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td valign="top"></td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="padding-bottom: 20px;padding-top:20px;" valign="top">
                                                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td align="left" style="font-size:14px; font-family:Arial,Helvetica,sans-serif; color:#002248; line-height:18px; font-weight: normal;text-align:center;" valign="top" width="100%">{{Price}} | {{Bedroom}} Bedroom | {{BathsFull}} Bathroom</td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="padding-bottom: 55px;" valign="top">
                                                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td align="left" style="font-size:14px; font-family:Arial,Helvetica,sans-serif; color:#002248; line-height:18px; font-weight: normal;text-align:center;" valign="top" width="100%">{{{CommentsShort}}}</td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td style="padding-bottom: 50px;" valign="middle">
                                                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                                                        <tbody>
                                                                                                            <tr>
                                                                                                                <td width="200"></td>
                                                                                                                <td align="center" width="200">
                                                                                                                    <table border="0" cellpadding="0" cellspacing="0" style="background-color: #002248; text-align: center; color: #FFFFFF; font-family: Arial, Helvetica, sans-serif;padding:17px;" valign="middle" width="200">
                                                                                                                        <tbody>
                                                                                                                            <tr>
                                                                                                                                <td align="center" width="200"><a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank"><span style="color: #FFFFFF; font-size: 14px; font-weight: bold;">Learn More</span> </a></td>
                                                                                                                            </tr>
                                                                                                                        </tbody>
                                                                                                                    </table>
                                                                                                                </td>
                                                                                                                <td width="200"></td>
                                                                                                            </tr>
                                                                                                        </tbody>
                                                                                                    </table>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </tbody>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table> {{/Listings}}
                            </td>
                        </tr>
                        <tr class="js-drop-item" draggable="true">
                            <td valign="top">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tbody>
                                        <tr>
                                            <td style="border-bottom: 1px solid #002248;" valign="top">
                                                <div class="js-editable-section editable-section" type="image">
                                                    <table align="center" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                        <tbody>
                                                            <tr class="js-image-section">
                                                                <td align="center" valign="top">
                                                                    <a href="http://www.ttrsir.com/eng/market-report" target="_blank"><img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/MarketReport_2018_new.jpg" style="display:block;" width="650" /></a>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <!-- agent -->
                        <tr class="js-drop-item" draggable="true">
                            <td style="padding: 50px 0 50px 40px;" valign="top" width="600">
                                <div class="js-editable-section editable-section" type="agent">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tbody>
                                            <tr>
                                                <td align="left" valign="top" width="107">
                                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                        <tbody>
                                                            <tr class="js-image-section">
                                                                <td align="left" height="80" style="padding-right: 15px; text-align: left;"><img alt="profile" src="https://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;W=240&amp;H=260&amp;ImageUrl={{AgentPhoto}}&amp;BestFit=true" width="120" /></td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                                <td align="left" valign="top" width="353">
                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                        <tbody>
                                                            <tr class="js-text-section">
                                                                <td align="left" style="font-family: Arial, Helvetica, sans-serif; font-size: 12px; line-height: 16px;" valign="top">
                                                                    <table align="left" border="0" cellpadding="0" cellspacing="0" width="100%">
                                                                        <tbody>
                                                                            <tr>
                                                                                <td style="padding-bottom: 15px; text-align: left;" valign="top"><span style="font-size: 18px; font-family: Georgia, serif; color: #002248; font-weight: bold;">{{AgentName}}</span></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="padding-bottom: 3px; text-align: left;" valign="top"><span style="font-size: 12px; font-family: Arial, Helvetica, sans-serif; color: #002248;">{{AgentTitle}}</span></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="padding-bottom: 3px; text-align: left;" valign="top"><span style="font-size: 12px; font-family: Arial, Helvetica, sans-serif; color: #002248;">{{{AgentAddress}}}</span></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="padding-bottom: 2px; text-align: left;" valign="top"><span style="font-size: 12px; font-family: Arial, Helvetica, sans-serif; color: #002248;">{{AgentPhonePrimary}}</span></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="padding-bottom: 3px; text-align: left;" valign="top"><a href="mailto: {{AgentEmail}}" style="text-decoration: none;" target="_blank"><span style="font-size: 12px; font-family: Arial, Helvetica, sans-serif; color: #002248;">{{AgentEmail}}</span> </a></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td style="padding-bottom: 21px; text-align: left;" valign="top"><a href="{{AgentUrl}}" style="text-decoration: none;" target="_blank"><span style="font-size: 12px; font-family: Arial, Helvetica, sans-serif; color: #002248;">{{AgentUrl}}</span> </a></td>
                                                                            </tr>
                                                                            <tr>
                                                                                <td align="left" valign="bottom">
                                                                                    <table border="0" cellpadding="0" cellspacing="0" width="150">
                                                                                        <tbody>
                                                                                            <tr>
                                                                                                <td align="left" style="padding-right: 5px;" valign="bottom">
                                                                                                    <a href="https://www.facebook.com/TTRSIR" style="display:inline-block;" target="_blank"><img alt="Facebook" border="0" height="18" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/facebook_blue.png" width="18" /> </a>
                                                                                                </td>
                                                                                                <td align="left" style="padding-left: 5px; padding-right: 5px;" valign="bottom">
                                                                                                    <a href="https://twitter.com/TTRSIR" style="display:inline-block;" target="_blank"><img alt="Twitter" border="0" height="18" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/twitter-bird_blue.png" width="18" /> </a>
                                                                                                </td>
                                                                                                <td align="left" style="padding-left: 5px; padding-right: 5px;" valign="bottom">
                                                                                                    <a href="https://www.instagram.com/ttrsir/" style="display:inline-block;" target="_blank"><img alt="Instagram" border="0" height="18" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/instagram_blue.png" width="18" /> </a>
                                                                                                </td>
                                                                                                <td align="left" style="padding-left: 5px; padding-right: 5px;" valign="bottom">
                                                                                                    <a href="https://www.linkedin.com/company/ttrsir" style="display:inline-block;" target="_blank"><img alt="LinkedIn" border="0" height="18" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/linkedin-blue.png" width="18" /> </a>
                                                                                                </td>
                                                                                                <td align="left" style="padding-left: 5px;" valign="bottom">
                                                                                                    <a href="https://www.youtube.com/channel/UCFDCbhW_lZKQBNkTR9O6cEA" style="display:inline-block;" target="_blank"><img alt="You Tube" border="0" height="18" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/youtube_blue.png" width="45" /> </a>
                                                                                                </td>
                                                                                            </tr>
                                                                                        </tbody>
                                                                                    </table>
                                                                                </td>
                                                                            </tr>
                                                                        </tbody>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </tbody>
                                                    </table>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="left" valign="top" width="600">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tbody>
                                        <tr>
                                            <td align="left" style="background-color:#002248; padding: 60px 70px 60px 60px;" valign="top" width="100%">
                                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td style="padding-bottom: 5px; padding-right: 10px; font-size: 10px; font-family: Arial, Helvetica, sans-serif; color: #FFFFFF; text-align: left;" valign="top">
                                                                <div>&copy; 2019 TTR Sotheby&#39;s International Realty. Sotheby&#39;s International Realty and the Sotheby&#39;s International Realty logo are registered service marks used with permission. Each office is independently owned and operated. If your property is listed with a real estate broker, please disregard. It is not our intention to solicit the offerings of other real estate brokers, we are happy to collaborate and cooperate fully. TTR Sotheby&#39;s International Realty is a real estate brokerage licensed in Washington, D.C., Maryland, and Virginia.</div>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td align="right" style="padding-top:30px;" valign="top" width="30%">
                                                                <table border="0" cellpadding="0" cellspacing="0" width="60">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td align="right" valign="top">
                                                                                <a href="" style="display:inline-block;" target="_blank"> <img alt="Facebook" border="0" height="20" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/realtor_blue.png" width="18" /> </a>
                                                                            </td>
                                                                            <td align="right" valign="top">
                                                                                <a href="" style="display:inline-block;" target="_blank"> <img alt="Twitter" border="0" height="20" src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/TTRSir/equal_house_blue.png" width="20" /> </a>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 12704
	
		-- 4511
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" style="padding-top:20px; font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif;" width="750">
    <tbody>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><img src="http://s3.amazonaws.com/xcelerate.xcelerate-us/assets/GGSIR/listing-alert-1500.png" width="750" /></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td width="140">
                                <div><img height="170" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&amp;H=170&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="140" /></div>
                            </td>
                            <td style="color:#6D6D6D;line-height: 22px;padding-left:15px;font-size:13px;" valign="center" width="600">
                                <div>Please let me know if you see anything of interest and we can schedule a time for you to see it in person. I can also set up additional alerts which will include out-of-area and off-MLS listings.</div>
                                <div><span>&nbsp;</span></div>
                                <div style="font-size:13px;">
                                    <span style="color:#1385C1;"><b>{{AgentName}}</b><br />       <b>{{AgentPhonePrimary}}</b></span>
                                    <br /> <span>{{AgentEmail}}<br />       {{AgentTitle}}</span>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <p style="border-top:1px solid #DDD"><span>&nbsp;</span></p>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                {{#Listings}}
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center" style="color:#000817;font-weight:bold;font-size:16px;">{{Address}}., {{AddrCity}}, {{AddrStateAbbr}} {{AddrZip}} USA</td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="color:#1385C1;font-size:12px;">
                                {{#BathsPartial}} {{/BathsPartial}}
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="color:#1385C1;font-size:12px;">
                                    <tbody>
                                        <tr>
                                            <td style="border-right:1px solid #1385C1">{{Bedroom}}Bd&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsFull}}FBa&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsPartial}}HBa&nbsp;&nbsp;</td>
                                            <td>&nbsp;&nbsp;{{Price}}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <div>
                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                        <img alt="Property Thumnail" height="340" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" style="display:block" width="510" />
                                                    {{#SeoURL}}</a>{{/SeoURL}}
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:5px">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td width="255">
                                                                <div>{{#Photos.1}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.1}}</div>
                                                            </td>
                                                            <td style="padding-left: 5px;" width="255">
                                                                <div>{{#Photos.2}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.2}}</div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="color:#C80800">
                                                                <div style="font-size:14px;">{{#OpenHouseDate}}OpenHouse-{{OpenHouseDate}} {{OpenHouseTime}}{{/OpenHouseDate}}</div>
                                                            </td>
                                                            <td align="right">
                                                                <div style="margin-bottom:3px;margin-top:0px;"><a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="vertical-align:bottom;"><img src="https://s3.amazonaws.com/xcelerate.media/[b85c1bf0-8e7e-49c8-a844-856756c11afc]map_arrow.png" width="19" /> </span></a></div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr> </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div><span>&nbsp;</span></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <p style="border-top:1px solid #DDD">
                                                    <span><span>&nbsp;</span></span>
                                                </p>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table> {{/Listings}}
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center"><span><a href="https://www.facebook.com/GoldenGateSothebysRealty" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/91443fa3f537270d4ff3011bf9a3c3ec.png" width="36" /> </a></span> <span><a href="https://twitter.com/GoldenGate" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/439bbf0ba0ff8842f245785b2be60bbc.png" width="36" /> </a></span> <span><a href="https://www.instagram.com/GoldenGatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/6d70a61ab2b8825ad15e188afdaf9b32.png" width="36" /> </a></span> <span><a href="https://www.youtube.com/channel/UCkQtChzwJpPwKdqyyOD_XbA" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/043412b22df9f8b17e50b44110532629.png" width="36" /> </a></span> <span><a href="https://www.pinterest.com/GoldenGateSIR/" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/ad00271e66c22db661bbd666ed5ba3e5.png" width="36" /> </a></span> <span><a href="https://www.linkedin.com/company/goldengatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/406e5b03f4fc17dfdd43cdda3fdd2f74.png" width="36" /> </a></span></td>
                        </tr>
                        <tr>
                            <td align="center"><span style="color:#6D6D6D;font-size:17px;text-decoration: none !important;"><a href="http://www.goldengatesir.com/eng" style="color:#6D6D6D;font-size:17px;text-decoration: none !important;" target="_blank">goldengatesir.com</a></span></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td style="padding:20px;">
                <div style="font-size:11px;font-weight:bold">This material is based upon information which we consider reliable, but because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. &copy;MMXVI Sotheby&#39;s International Realty Affillates LLC. An Equal Housing Opportunity Company. Each Office is independently Owned and Operated.</div>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 4511
		
		--13729
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" style="font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif;" width="750">
    <tbody>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><img src="http://s3.amazonaws.com/xcelerate.xcelerate-us/assets/GGSIR/listing-alert-1500.png" width="750" /></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td width="140">
                                <div><img height="170" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&amp;H=170&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="140" /></div>
                            </td>
                            <td style="color:#6D6D6D;line-height: 22px;padding-left:15px;font-size:13px;" valign="center" width="600">
                                <div>Please let me know if you see anything of interest and we can schedule a time for you to see it in person. I can also set up additional alerts which will include out-of-area and off-MLS listings.</div>
                                <div><span>&nbsp;</span></div>
                                <div style="font-size:13px;">
                                    <span style="color:#1385C1;"><b>{{AgentName}}</b><br />       <b>{{AgentPhonePrimary}}</b></span>
                                    <br /> <span>{{AgentEmail}}<br />       {{AgentTitle}}</span>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <p style="border-top:1px solid #DDD"><span>&nbsp;</span></p>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                {{#Listings}}
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center" style="color:#000817;font-weight:bold;font-size:16px;">{{Address}}., {{AddrCity}}, {{AddrStateAbbr}} {{AddrZip}} USA</td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="color:#1385C1;font-size:12px;">
                                {{#BathsPartial}} {{/BathsPartial}}
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="color:#1385C1;font-size:12px;">
                                    <tbody>
                                        <tr>
                                            <td style="border-right:1px solid #1385C1">{{Bedroom}}Bd&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsFull}}FBa&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsPartial}}HBa&nbsp;&nbsp;</td>
                                            <td>&nbsp;&nbsp;{{Price}}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <div>
                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                        <img alt="Property Thumnail" height="340" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" style="display:block" width="510" />
                                                    {{#SeoURL}}</a>{{/SeoURL}}                                                    
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:5px">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td width="255">
                                                                <div>{{#Photos.1}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.1}}</div>
                                                            </td>
                                                            <td style="padding-left: 5px;" width="255">
                                                                <div>{{#Photos.2}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.2}}</div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="color:#C80800">
                                                                <div style="font-size:14px;">{{#OpenHouseDate}}OpenHouse-{{OpenHouseDate}} {{OpenHouseTime}}{{/OpenHouseDate}}</div>
                                                            </td>
                                                            <td align="right">
                                                                <div style="margin-bottom:3px;margin-top:0px;"><a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="vertical-align:bottom;"><img src="https://s3.amazonaws.com/xcelerate.media/[b85c1bf0-8e7e-49c8-a844-856756c11afc]map_arrow.png" width="19" /> </span></a></div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr> </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div><span>&nbsp;</span></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <p style="border-top:1px solid #DDD">
                                                    <span><span>&nbsp;</span></span>
                                                </p>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table> {{/Listings}}
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center"><span><a href="https://www.facebook.com/GoldenGateSothebysRealty" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/91443fa3f537270d4ff3011bf9a3c3ec.png" width="36" /> </a></span> <span><a href="https://twitter.com/GoldenGate" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/439bbf0ba0ff8842f245785b2be60bbc.png" width="36" /> </a></span> <span><a href="https://www.instagram.com/GoldenGatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/6d70a61ab2b8825ad15e188afdaf9b32.png" width="36" /> </a></span> <span><a href="https://www.youtube.com/channel/UCkQtChzwJpPwKdqyyOD_XbA" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/043412b22df9f8b17e50b44110532629.png" width="36" /> </a></span> <span><a href="https://www.pinterest.com/GoldenGateSIR/" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/ad00271e66c22db661bbd666ed5ba3e5.png" width="36" /> </a></span> <span><a href="https://www.linkedin.com/company/goldengatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/406e5b03f4fc17dfdd43cdda3fdd2f74.png" width="36" /> </a></span></td>
                        </tr>
                        <tr>
                            <td align="center"><span style="color:#6D6D6D;font-size:17px;text-decoration: none !important;"><a href="http://www.goldengatesir.com/eng" style="color:#6D6D6D;font-size:17px;text-decoration: none !important;" target="_blank">goldengatesir.com</a></span></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td style="padding:20px;">
                <div style="font-size:11px;font-weight:bold">This material is based upon information which we consider reliable, but because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. &copy;MMXVI Sotheby&#39;s International Realty Affillates LLC. An Equal Housing Opportunity Company. Each Office is independently Owned and Operated.</div>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 13729
	
		--13734
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" style="font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif;" width="750">
    <tbody>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><img src="http://s3.amazonaws.com/xcelerate.xcelerate-us/assets/GGSIR/listing-alert-1500.png" width="750" /></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td width="140">
                                <div><img height="170" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&amp;H=170&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="140" /></div>
                            </td>
                            <td style="color:#6D6D6D;line-height: 22px;padding-left:15px;font-size:13px;" valign="center" width="600">
                                <div>Please let me know if you see anything of interest and we can schedule a time for you to see it in person. I can also set up additional alerts which will include out-of-area and off-MLS listings.</div>
                                <div><span>&nbsp;</span></div>
                                <div style="font-size:13px;">
                                    <span style="color:#1385C1;"><b>{{AgentName}}</b><br />       <b>{{AgentPhonePrimary}}</b></span>
                                    <br /> <span>{{AgentEmail}}<br />       {{AgentTitle}}</span>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <p style="border-top:1px solid #DDD"><span>&nbsp;</span></p>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                {{#Listings}}
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center" style="color:#000817;font-weight:bold;font-size:16px;">{{Address}}., {{AddrCity}}, {{AddrStateAbbr}} {{AddrZip}} USA</td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="color:#1385C1;font-size:12px;">
                                {{#BathsPartial}} {{/BathsPartial}}
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="color:#1385C1;font-size:12px;">
                                    <tbody>
                                        <tr>
                                            <td style="border-right:1px solid #1385C1">{{Bedroom}}Bd&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsFull}}FBa&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsPartial}}HBa&nbsp;&nbsp;</td>
                                            <td>&nbsp;&nbsp;{{Price}}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                
                                                <div>
                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                        <img alt="Property Thumnail" height="340" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" style="display:block" width="510" />
                                                    {{#SeoURL}}</a>{{/SeoURL}}
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:5px">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td width="255">
                                                                <div>{{#Photos.1}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.1}}</div>
                                                            </td>
                                                            <td style="padding-left: 5px;" width="255">
                                                                <div>{{#Photos.2}} <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> {{/Photos.2}}</div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="color:#C80800">
                                                                <div style="font-size:14px;">{{#OpenHouseDate}}OpenHouse-{{OpenHouseDate}} {{OpenHouseTime}}{{/OpenHouseDate}}</div>
                                                            </td>
                                                            <td align="right">
                                                                <div style="margin-bottom:3px;margin-top:0px;"><a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="vertical-align:bottom;"><img src="https://s3.amazonaws.com/xcelerate.media/[b85c1bf0-8e7e-49c8-a844-856756c11afc]map_arrow.png" width="19" /> </span></a></div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr> </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div><span>&nbsp;</span></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <p style="border-top:1px solid #DDD">
                                                    <span><span>&nbsp;</span></span>
                                                </p>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table> {{/Listings}}
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center"><span><a href="https://www.facebook.com/GoldenGateSothebysRealty" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/91443fa3f537270d4ff3011bf9a3c3ec.png" width="36" /> </a></span> <span><a href="https://twitter.com/GoldenGate" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/439bbf0ba0ff8842f245785b2be60bbc.png" width="36" /> </a></span> <span><a href="https://www.instagram.com/GoldenGatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/6d70a61ab2b8825ad15e188afdaf9b32.png" width="36" /> </a></span> <span><a href="https://www.youtube.com/channel/UCkQtChzwJpPwKdqyyOD_XbA" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/043412b22df9f8b17e50b44110532629.png" width="36" /> </a></span> <span><a href="https://www.pinterest.com/GoldenGateSIR/" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/ad00271e66c22db661bbd666ed5ba3e5.png" width="36" /> </a></span> <span><a href="https://www.linkedin.com/company/goldengatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/406e5b03f4fc17dfdd43cdda3fdd2f74.png" width="36" /> </a></span></td>
                        </tr>
                        <tr>
                            <td align="center"><span style="color:#6D6D6D;font-size:17px;text-decoration: none !important;"><a href="http://www.goldengatesir.com/eng" style="color:#6D6D6D;font-size:17px;text-decoration: none !important;" target="_blank">goldengatesir.com</a></span></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td style="padding:20px;">
                <div style="font-size:11px;font-weight:bold">This material is based upon information which we consider reliable, but because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. &copy;MMXVI Sotheby&#39;s International Realty Affillates LLC. An Equal Housing Opportunity Company. Each Office is independently Owned and Operated.</div>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 13734
	
	    -- 13739
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" style="padding-top: 20px; font-family:''Lucida Grande'', ''Lucida Sans Unicode'', ''Lucida Sans'', Verdana, sans-serif;" width="750">
    <tbody>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><img src="http://s3.amazonaws.com/xcelerate.xcelerate-us/assets/GGSIR/listing-alert-1500.png" width="750" /></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td width="140">
                                <div><img height="170" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&amp;H=170&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" width="140" /></div>
                            </td>
                            <td style="color:#6D6D6D;line-height: 22px;padding-left:15px;font-size:13px;" valign="center" width="600">
                                <div>Please let me know if you see anything of interest and we can schedule a time for you to see it in person. I can also set up additional alerts which will include out-of-area and off-MLS listings.</div>
                                <div><span>&nbsp;</span></div>
                                <div style="font-size:13px;">
                                    <span style="color:#1385C1;"><b>{{AgentName}}</b><br />       <b>{{AgentPhonePrimary}}</b></span>
                                    <br /> <span>{{AgentEmail}}<br />       {{AgentTitle}}</span>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td>
                                <p style="border-top:1px solid #DDD"><span>&nbsp;</span></p>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                {{#Listings}}
                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center" style="color:#000817;font-weight:bold;font-size:16px;"><a href="{{SeoURL}}" style="text-decoration: none; color:#000817;" target="_blank"><span style="color:#000817;font-weight:bold;font-size:16px;">{{Address}}., {{AddrCity}}, {{AddrStateAbbr}} {{AddrZip}} USA </span> </a></td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center" style="color:#1385C1;font-size:12px;">
                                {{#BathsPartial}} {{/BathsPartial}}
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="color:#1385C1;font-size:12px;">
                                    <tbody>
                                        <tr>
                                            <td style="border-right:1px solid #1385C1">{{Bedroom}}Bd&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsFull}}FBa&nbsp;&nbsp;</td>
                                            <td style="border-right:1px solid #1385C1">&nbsp;&nbsp;{{BathsPartial}}HBa&nbsp;&nbsp;</td>
                                            <td>&nbsp;&nbsp;{{Price}}</td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <div><span>&nbsp;</span></div>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td align="center">
                                                <div>
                                                    {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                        <img alt="property thumbnail" height="340" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" style="display:block" width="510" />
                                                    {{#SeoURL}}</a>{{/SeoURL}}
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="padding:5px">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td width="255">
                                                                <div>
                                                                    {{#PhotosUrlEncoded.1}}
                                                                    <a href="{{{SeoURL}}}" target="_blank"> <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> </a>{{/PhotosUrlEncoded.1}}
                                                                </div>
                                                            </td>
                                                            <td style="padding-left: 5px;" width="255">
                                                                <div>
                                                                    {{#PhotosUrlEncoded.2}}
                                                                    <a href="{{{SeoURL}}}" target="_blank"> <img alt="Photos" border="0" height="165" src="{{#Value}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=P&amp;ImageUrl={{Value}}{{/Value}}{{^Value}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/Value}}" width="253" /> </a>{{/PhotosUrlEncoded.2}}
                                                                </div>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <table align="center" border="0" cellpadding="0" cellspacing="0" width="510">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="color:#C80800">
                                                                <div style="font-size:14px;">{{#OpenHouseDate}}OpenHouse-{{OpenHouseDate}} {{OpenHouseTime}}{{/OpenHouseDate}}</div>
                                                            </td>
                                                            <!-- <td align="right">             <div style="margin-bottom:3px;margin-top:0px;"><a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="vertical-align:bottom;"><img src="https://s3.amazonaws.com/xcelerate.media/[b85c1bf0-8e7e-49c8-a844-856756c11afc]map_arrow.png" width="19" /> </span></a></div>             </td> -->
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr> </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <div><span>&nbsp;</span></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table border="0" cellpadding="0" cellspacing="0" width="750">
                                    <tbody>
                                        <tr>
                                            <td>
                                                <p style="border-top:1px solid #DDD">
                                                    <span><span>&nbsp;</span></span>
                                                </p>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table> {{/Listings}}
            </td>
        </tr>
        <tr>
            <td>
                <table border="0" cellpadding="0" cellspacing="0" width="750">
                    <tbody>
                        <tr>
                            <td align="center"><span><a href="https://www.facebook.com/GoldenGateSothebysRealty" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/91443fa3f537270d4ff3011bf9a3c3ec.png" width="36" /> </a></span> <span><a href="https://twitter.com/GoldenGate" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/439bbf0ba0ff8842f245785b2be60bbc.png" width="36" /> </a></span> <span><a href="https://www.instagram.com/GoldenGatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/6d70a61ab2b8825ad15e188afdaf9b32.png" width="36" /> </a></span> <span><a href="https://www.youtube.com/channel/UCkQtChzwJpPwKdqyyOD_XbA" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/043412b22df9f8b17e50b44110532629.png" width="36" /> </a></span> <span><a href="https://www.pinterest.com/GoldenGateSIR/" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/ad00271e66c22db661bbd666ed5ba3e5.png" width="36" /> </a></span> <span><a href="https://www.linkedin.com/company/goldengatesir" style="text-decoration:none;" target="_blank"><img height="31" src="http://newsletter.gulfsothebysrealty.com/a/i/94950023-cbf33832d5fcfbeb4d5d395b83e9015a/1235178/406e5b03f4fc17dfdd43cdda3fdd2f74.png" width="36" /> </a></span></td>
                        </tr>
                        <tr>
                            <td align="center"><span style="color:#6D6D6D;font-size:17px;text-decoration: none !important;"><a href="http://www.goldengatesir.com/eng" style="color:#6D6D6D;font-size:17px;text-decoration: none !important;" target="_blank">goldengatesir.com</a></span></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td style="padding:20px;">
                <div style="font-size:11px;font-weight:bold">This material is based upon information which we consider reliable, but because it is supplied by third parties, we cannot represent that it is accurate or complete, and it should not be relied upon as such. This offering is subject to errors, omissions and changes, including price or withdrawal without notice. &copy;MMXVI Sotheby&#39;s International Realty Affillates LLC. An Equal Housing Opportunity Company. Each Office is independently Owned and Operated.</div>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 13739
	
		-- 20340
		UPDATE EmailTemplate set Body = 
		'<div style="display:none !important;display:none;max-height:0px;overflow:hidden;">
			<ul>
				<li>{{#Listings}}</li>
				<li>{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</li>
				<li>{{/Listings}}</li>
			</ul>
			</div>
			<div style="margin:0;padding:0;background-color:#F1F1F1;width:100%!important;line-height:100%!important;">
				<center>
					<table border="0" cellpadding="0" cellspacing="20" height="100%" style="margin:0;padding:0;background-color:#F1F1F1;width:100% !important;line-height:100%! important;height:100% !important;" width="100%">
						<tbody>
							<tr>
								<td align="center" style="border-collapse:collapse" valign="top">
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#6c405b;" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="left" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" style="color:#FFF;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
																		<tbody>
																			<tr>
																				<td align="left" width="77"><img alt="For Sale" height="74" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/logo-just-listed.png" width="67" /></td>
																				<td valign="top">
																					<p style="margin-top:3px; margin-bottom:0px;">Check our latest listings just listed! Shop for single-family homes, condos, townhomes &ndash; even homes not yet on the market, such as pre-foreclosures.</p>
																				</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="center" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" width="500">
																		<tbody>
																			<tr>
																				<td align="left" style="border-collapse:collapse">
																					{{#Listings}}
																					<table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
																						<tbody>
																							<tr>
																								<td colspan="2">
																									<img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://npgimages.gabriels.net/CRM/emails/dot-just-listed.png" width="11" />
																									<a href="{{{SeoURL}}}" target="_blank"> <span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span> </a>
																								</td>
																							</tr>
																							<tr height="10"> </tr>
																							<tr>
																								<td align="left" width="110">
																									{{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
																										<img alt="Property Thumnail" height="100" src="{{#PropertyThumbnail}}http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl={{PropertyThumbnail}}{{/PropertyThumbnail}}{{^PropertyThumbnail}}https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/templatestudio/no-image.png{{/PropertyThumbnail}}" width="100" />
																									{{#SeoURL}}</a>{{/SeoURL}}                                                                                        
																								</td>
																								<td valign="top" width="390">
																									{{#Bedroom}}
																									<p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
																									<p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
																									<p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
																								</td>
																							</tr>
																							<tr>
																								<td colspan="2">
																									<p style="margin-top:10px; margin-bottom:0px;">{{{CommentsLong}}}</p>
																								</td>
																							</tr>
																							<tr height="20"> </tr>
																						</tbody>
																					</table> {{/Listings}}
																				</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
									<table border="0" cellpadding="0" cellspacing="0" style="background-color:#dfdfdf;" width="550">
										<tbody>
											<tr>
												<td align="center" style="border-collapse:collapse" valign="top">
													<table border="0" cellpadding="20" cellspacing="0" width="100%">
														<tbody>
															<tr>
																<td align="left" style="border-collapse:collapse">
																	<table border="0" cellpadding="0" cellspacing="0" style="color:#646464;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%;font-weight:600;">
																		<tbody>
																			<tr>
																				<td align="left" width="130"><img alt="profile" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=120&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" /></td>
																				<td style="line-height:1.0em" valign="top">
																					<p>Name: {{AgentName}}</p>
																					<p>{{AgentTitle}}</p>
																					<p>Phone: {{AgentPhonePrimary}}</p>
																					<p>Office: {{AgentPhoneOffice}}</p>
																					<p>Email: {{AgentEmail}}</p>
																					<p>Website: <a href="{{AgentUrl}}" target="_blank">Link</a></p>
																				</td>
																			</tr>
																		</tbody>
																	</table>
																</td>
															</tr>
														</tbody>
													</table>
												</td>
											</tr>
										</tbody>
									</table>
								</td>
							</tr>
						</tbody>
					</table>
				</center>
			</div>' WHERE IdEmailTemplate = 20340
	
		--21631
		UPDATE EmailTemplate set Body = '<table align="center" border="0" cellpadding="0" cellspacing="0" width="600">
    <tbody>
        <tr>
            <td valign="top">
                <table border="0" cellpadding="0" cellspacing="0" width="600">
                    <tbody>
                        <tr>
                            <td align="center" valign="top"><img src="https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Atlanta/newtomarket.png" width="600" /></td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table border="0" cellpadding="0" cellspacing="0" style="background-color:#ffffff" width="600">
                    <tbody>
                        <tr>
                            <td align="center" style="padding-top: 20px;" valign="top">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tbody>
                                        <tr>
                                            <td align="center" style="padding:0 25px;">
                                                <table border="0" cellpadding="0" cellspacing="0" width="550">
                                                    <tbody>
                                                        <tr>
                                                            <td align="left" style="border-collapse:collapse">
                                                                {{#Listings}}
                                                                <table border="0" cellpadding="0" cellspacing="0" style="color:#707070;font-family:Helvetica,Arial,sans-serif;font-size:12px;line-height:160%">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td colspan="2">
                                                                                <img alt="list 1" height="12" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?Option=O&amp;ImageUrl=http://s3.amazonaws.com/xcelerate.xcelerate-us/assets/Atlanta/dot-just-listed-blue.png" width="11" />
                                                                                <a href="{{{SeoURL}}}" target="_blank"> <span style="color:#1c66c7;font-weight:bold">{{Address}}, {{AddrCity}}, {{AddrStateAbbr}}, {{AddrZip}}, {{NameCountryISO3}}</span></a>
                                                                            </td>
                                                                        </tr>
                                                                        <tr height="10"> </tr>
                                                                        <tr>
                                                                            <td align="left" width="210">
                                                                                {{#SeoURL}}<a href="{{{SeoURL}}}" style="text-decoration: none;" target="_blank">{{/SeoURL}}
                                                                                    <img alt="Property Thumnail" src="{{PropertyThumbnail}}" width="200" />
                                                                                {{#SeoURL}}</a>{{/SeoURL}}                                                                                
                                                                            </td>
                                                                            <td valign="top" width="340">
                                                                                {{#Bedroom}}
                                                                                <p style="margin-bottom:3px;margin-top:5px;"><b>Bedrooms: </b> {{Bedroom}}</p> {{/Bedroom}} {{#BathsFull}}
                                                                                <p style="margin-bottom:3px;margin-top:0px;"><b>Bathrooms: </b> {{BathsFull}}({{BathsPartial}})</p> {{/BathsFull}} {{#Price}}
                                                                                <p style="margin-bottom:3px;margin-top:0px;"><b>Price: </b> {{Price}}</p> {{/Price}}
                                                                                <p style="margin-bottom:3px;margin-top:0px;"><span style="vertical-align:bottom;"><img height="19" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&amp;Option=O&amp;ImageUrl=https://cdn3.iconfinder.com/data/icons/places/100/map_pin_4-512.png" width="19" /> </span> <a href="https://maps.google.com/?q={{AddressFormatted}}+{{AddrCity}}+{{AddrStateAbbr}}+{{AddrZip}}+{{NameCountryISO3}}" style="color:#707070;text-decoration:none;margin-left:1px;" target="_blank"><span style="font-weight:bold;">Map it</span> </a></p>
                                                                                <p style="margin-bottom:3px;margin-top:0px;"><a href="{{{SeoURL}}}" target="_blank"><span style="font-weight:bold;color:#1c66c7;">Click for more information</span> </a></p>
                                                                            </td>
                                                                        </tr>
                                                                        <tr height="10"> </tr>
                                                                        <tr>
                                                                            <td colspan="2">
                                                                                {{#DateNewGTS}}
                                                                                <p style="margin-bottom:3px;margin-top:0px;">Lasted Updated On: {{DateNewGTS}}</p> {{/DateNewGTS}} {{#CBSAName}}
                                                                                <p style="margin-bottom:3px;margin-top:0px;">{{CBSAName}}</p> {{/CBSAName}}
                                                                            </td>
                                                                        </tr>
                                                                        <tr height="20"> </tr>
                                                                    </tbody>
                                                                </table> {{/Listings}}
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table border="0" cellpadding="0" cellspacing="0" style="background-color:#172742;" width="600">
                    <tbody>
                        <tr>
                            <td align="center" style="padding: 15px 30px;" valign="top">
                                <table align="center" border="0" cellpadding="0" cellspacing="0" style="word-break: break-word;" width="100%">
                                    <tbody>
                                        <tr>
                                            <td align="left" width="20%">
                                                <table border="0" cellpadding="0" cellspacing="0" style="background-color:#FFFFFF;">
                                                    <tbody>
                                                        <tr>
                                                            <td height="120" style="padding: 2px;" valign="top" width="100"><img alt="profile" height="120" src="http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=100&amp;H=120&amp;IDListing=CRM&amp;Option=N&amp;ImageUrl={{AgentPhoto}}" style="vertical-align: middle;" width="100" /></td>
                                                            <td></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                            <td style="padding-left:20px;text-align:left;word-break: break-word;" valign="top">
                                                <div style="font-family:''BentonSans Comp Black'',Helvetica, Arial, sans-serif;font-size: 15pt;color:#FFFFFF;padding-bottom: 10px;padding-top: 10px;line-height: 15pt;text-transform:uppercase;">{{AgentName}}</div>
                                                <div style="font-family:''BentonSans Comp Regular Regular'',Helvetica, Arial, sans-serif;font-size: 12pt;color:#FFFFFF;line-height: 14pt;">c.{{AgentPhonePrimary}}</div>
                                                <div style="font-family:''BentonSans Comp Regular Regular'',Helvetica, Arial, sans-serif;font-size: 12pt;color:#FFFFFF;line-height: 14pt;">o.{{AgentPhoneOffice}}</div>
                                                <div style="font-family:''BentonSans Comp Regular Regular'',Helvetica, Arial, sans-serif;font-size: 12pt;line-height: 14pt;"><a href="mailto:{{AgentEmail}}" style="color:#FFFFFF;text-decoration: none; " target="_blank">{{AgentEmail}}</a></div>
                                                <div style="font-family:''BentonSans Comp Regular Regular'',Helvetica, Arial, sans-serif;font-size: 12pt;line-height: 14pt;"><a href="{{{AgentUrl}}}" style="color:#FFFFFF;text-decoration: none;" target="_blank">{{AgentUrl}}</a></div>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </td>
        </tr>
    </tbody>
</table>' WHERE IdEmailTemplate = 21631
	

END
	

