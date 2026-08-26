using System;
using System.Collections.Generic;
using System.Text;
//using System.Linq;

namespace oscilloscope
{
    internal class Signalparameters
    {
        private double[] signalArray;

       
        public Signalparameters(double[] signalArray) {
            this.signalArray = signalArray;
        }

        public string ChangeMin {get => "Minimum:    " + Math.Round(signalArray.Min(), 2); }
        public string ChangeMaximum { get => "Maximum:    " + Math.Round(signalArray.Max(),2); }
        public string ChangeAverage { get => "Average:    " + Math.Round(signalArray.Average(), 2); }
        public string ChangeEffective { get => "Effective    " + Math.Round(Math.Sqrt(signalArray.Average(x => x* x)),2);
    }
    }
}
