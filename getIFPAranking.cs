using System;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pinball;


namespace IFPAupdate
{
    public class IFPArequest
    {
        public static Player GetIFPArank(Player P)
        {
            Player NP = new Player();

            WebResponse response = null;

            int playerID;
            playerID = P.ifpaID;

            string api_key = "baf1c23b47460f7a7b2ce7c9698d0707";

            string IFPAurl = "https://api.ifpapinball.com/v1/player/" + playerID.ToString() + "?api_key=" + api_key;

            try
            {
                // Create a request for the URL.   
                WebRequest request = WebRequest.Create(IFPAurl);
                // If required by the server, set the credentials.  
                request.Credentials = CredentialCache.DefaultCredentials;
                // Get the response.  
                response = request.GetResponse();
                // Display the status.  
                Console.WriteLine(((HttpWebResponse)response).StatusDescription);
                // Get the stream containing content returned by the server.  
                Stream dataStream = response.GetResponseStream();
                // Open the stream using a StreamReader for easy access.  
                StreamReader reader = new StreamReader(dataStream);
                // Read the content.  
                string responseFromServer = reader.ReadToEnd();
                // Display the content.  
                //Console.WriteLine(responseFromServer);
                //Console.ReadKey();
                // Clean up the streams and the response.  
                reader.Close();
                response.Close();

                dynamic stuff = JObject.Parse(responseFromServer);

                NP.Name = stuff.player.first_name + " " + stuff.player.last_name;
                
                int? playerRanking = stuff.player_stats.current_wppr_rank;
                if (playerRanking == null)
                {
                    //Console.WriteLine("No valid return from database. Incorrect id? (" + playerID + ")");
                    //Console.ReadKey();
                    playerRanking = 50000;
                }

                NP.ifpaRanking = playerRanking;
                NP.ifpaID = P.ifpaID;

                return NP;
                
            }
            catch
            {
                return null;
            }
        }

    }
}