using ClubsCRM.Model.Model.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication.Models;
using ClubsCRM.Utilities;

namespace WebApplication.Common
{
    public class WhatsappMessage
    {
        private Whatsapp _whatsapp = new Whatsapp();
        public void CRM_Whatsapp_Message(CRMWorkShopConfirmationMessage message)
        {
            string template = "";
            string full_name = message.last_name + " " + message.first_name; ;
            string location = message.location_tc;
            string workshop_name = message.title_tc;
            HttpContext context = HttpContext.Current;
            string domaiName = context.Request.Url.Host;
            string button = domaiName + "/Media/QRCode/" + message.qr_code + ".jpg";
            OmnichatContent content = new OmnichatContent();

            if (message.attend_type == 0)
            {
                            content.trackId = "workshop_registration";
                            if (message.lang == "hk_en")
                            {
                                template = "eureka_confirmation_trigger_en_v2";
                            }
                            else
                            {
                                template = "eureka_confirmation_trigger_tc_v2";
                            }
            }
                        else if (message.attend_type == -1)
            {
                content.trackId = "workshop_cancellation";
                if (message.lang == "hk_en")
                {
                    template = "eureka_cancellation_trigger_en_v2";
                    button = domaiName + "/GalaxyEvent?code=GalaxyEvent&lang=hk_en";
                }
                else
                {
                    template = "eureka_cancellation_trigger_tc_v2";
                    button = domaiName + "/GalaxyEvent?code=GalaxyEvent&lang=hk";
                }
            }
            else if (message.attend_type == 10)
            {
                content.trackId = "workshop_waiting_list";
                if (message.lang == "hk_en")
                {
                    template = "eureka_waiting_list_trigger_en_v2";
                    button = domaiName + "/GalaxyEvent/enquiry?lang=hk_en";
                }
                else
                {
                    template = "eureka_waiting_list_trigger_tc_v2";
                    button = domaiName + "/GalaxyEvent/enquiry?lang=hk";
                }
            }
            else if (message.attend_type == 20)
            {
                content.trackId = "workshop_shop_promote";
                if (message.lang == "hk_en")
                {
                    template = "eureka_reg_success_fromwl_trigger_en_v2";
                }
                else
                {
                    template = "eureka_reg_success_fromwl_trigger_tc_v2";
                }
            }

            if (message.lang == "hk_en")
            {
                content.trackId = "workshop_walkin";
                full_name = message.first_name + " " + message.last_name;
                location = message.location_en;
                workshop_name = message.title_en;
            }



            List<Parameter> listPara = new List<Parameter>();
            Parameter para = new Parameter();
            para.type = "text";
            para.text = button;
            listPara.Add(para);

            List<Component> listComponent = new List<Component>();
            Component component = new Component();
            component.type = "button";
            component.index = "0";
            component.sub_type = "url";
            component.parameters = listPara;
            listComponent.Add(component);

            List<Parameter> listPara1 = new List<Parameter>();
            Parameter para1 = new Parameter();
            para1.type = "text";
            para1.text = message.first_name;

            Parameter para2 = new Parameter();
            para2.type = "text";
            para2.text = full_name;

            Parameter para3 = new Parameter();
            para3.type = "text";
            para3.text = message.email;

            Parameter para4 = new Parameter();
            para4.type = "text";
            para4.text = message.phone;

            Parameter para5 = new Parameter();
            para5.type = "text";
            para5.text = workshop_name;

            Parameter para6 = new Parameter();
            para6.type = "text";
            para6.text = message.date;

            Parameter para7 = new Parameter();
            para7.type = "text";
            para7.text = message.timeslot;

            Parameter para8 = new Parameter();
            para8.type = "text";
            para8.text = location;

            listPara1.Add(para1);
            listPara1.Add(para2);
            listPara1.Add(para3);
            listPara1.Add(para4);
            listPara1.Add(para5);
            listPara1.Add(para6);
            listPara1.Add(para7);
            listPara1.Add(para8);


            //component 2
            Component component1 = new Component();
            component1.type = "body";
            component1.index = "0";
            component1.sub_type = "url";
            component1.parameters = listPara1;
            listComponent.Add(component1);


            WhatsppTemplate whatsapp_template = new WhatsppTemplate();
            //whatsapp_template.name = "api_test_v3";
            whatsapp_template.name = template;
            whatsapp_template.language = "en";
            whatsapp_template.components = listComponent;


            List<MessageType> listMessage = new List<MessageType>();
            MessageType message_type = new MessageType();
            message_type.type = "whatsappTemplate";
            message_type.whatsappTemplate = whatsapp_template;
            listMessage.Add(message_type);

            content.platform = "whatsapp";
            content.channelId = "85236984698";
            content.to = message.phone;
            content.messages = listMessage;
            _whatsapp.SendWhatsApp(content);
        }
    }
}