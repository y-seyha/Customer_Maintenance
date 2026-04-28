using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer_Maintenance
{
    public class State
    {
        private string stateCode;
        private string stateName;

        public State() { }

        public State(string stateCode, string stateName)
        {
            this.stateCode = stateCode;
            this.stateName = stateName;
        }

        public string StateCode
        {
            get { return stateCode; }
            set { stateCode = value; }
        }

        public string StateName
        {
            get { return stateName; }
            set { stateName = value; }
        }
    }
}