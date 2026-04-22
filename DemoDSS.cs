using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TestGetPlate
{
    public partial class DemoDSS: Form
    {
        private string ipDSS = "1.1.1.1";
        private string api_authorize = "brms/api/v1.0/accounts/authorize";
        private string userDSS = "system";
        private string passDSS = "XXXXXX";
        private string token;
        private string temp4;

        public DemoDSS()
        {
            InitializeComponent();
        }
    }
}
