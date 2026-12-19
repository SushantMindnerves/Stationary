// **********************************************************************************
//  Project Name		:  TMS
//  Module Name			:  SAP
//  Description			:  The Data Access Class for MailRequest
//  Organization		:  Suzlon Enery
//  Author				:  Sandeep KNV
//  Created on			:  
//  Revision History	:
//	Name                 Date            Description
//
//	
// **********************************************************************************

using SAP.Connector;
using System;
using System.Configuration;


namespace StationaryApp
{

    /// <summary>
    /// Summary description for SAPHelper
    /// </summary>
    public class SAPHelper
    {
        private SAPConnection connection = null;
        public SAPHelper()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        

        public SAPConnection GetSAPConnection()
        {
            try
            {
                Destination destination = new Destination();
                destination.AppServerHost = ConfigurationSettings.AppSettings["AppServerHost"];//172.16.10.52
                destination.Client = Convert.ToInt16(ConfigurationSettings.AppSettings["Client"]);//300
                destination.Username = ConfigurationSettings.AppSettings["Username"];//DOTNET
                destination.Password = ConfigurationSettings.AppSettings["Password"]; ;//NETDODEV
                destination.SystemNumber = Convert.ToInt16(ConfigurationSettings.AppSettings["SystemNumber"]);//0
                connection = new SAPConnection(destination);
                return connection;
            }
            catch (Exception)
            {
                return null;
            }

        }
    }
}

