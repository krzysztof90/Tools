using System.Runtime.Serialization;

namespace ToolsXamarin
{
    public class GoogleJsonResponse
    {
        [DataContract]
        public class GoogleJsonResponseBase
        {
            [DataMember]
            public GmailJsonResponseBaseError error { get; set; }
        }

        [DataContract]
        public class GmailJsonResponseBaseError
        {
            [DataMember]
            public int code { get; set; }
            [DataMember]
            public string message { get; set; }
            [DataMember]
            public string status { get; set; }
        }

        [DataContract]
        public class JsonResponseUser : GoogleJsonResponseBase
        {
            [DataMember]
            public string id { get; set; }

            [DataMember]
            public string email { get; set; }

            [DataMember]
            public bool verified_email { get; set; }

            [DataMember]
            public string name { get; set; }

            [DataMember]
            public string given_name { get; set; }

            [DataMember]
            public string family_name { get; set; }

            [DataMember]
            public string link { get; set; }

            [DataMember]
            public string picture { get; set; }

            [DataMember]
            public string gender { get; set; }
        }
    }
}
