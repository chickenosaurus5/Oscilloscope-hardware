using System;
using System.Collections.Generic;
using System.Text;

namespace oscilloscope
{
    enum ChannelMode
    {
        ChannelA,
        ChannelB,
        ChannelAB
    }
    delegate void newDataDel(double[] data);
    interface ISampler
    {

        public event newDataDel? newDataA;//Data on Channel A(in V)
        public event newDataDel? newDataB;//Data on Channel B(in V)

        public ChannelMode Mode { get; set; } //Change of mode
        public double Triggerlevel { get; set; } //Trigger Level
        public bool TriggerOn { get; set; }// Trigger on or off
        void start();//startSampler
        void stop();//s

    }
}
