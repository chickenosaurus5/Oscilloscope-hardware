using FT4222;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Threading;
using System.Diagnostics;

namespace oscilloscope
{
    internal class HardwareSampler : ISampler
    {
        private byte[] dataIn = new byte[2000];
        private byte[] dataOut= new byte[2000];

        //uazro
        private ChannelMode d;
        private bool trigon;

        private double trigLevel;

        private int outputValA;
        private int outputValB;
        
        private double[] outputVolt = new double[1000];
        private double[] outputVoltB = new double[1000];
        private double[] outputVolt1 = new double[1000];
        private double[] outputVolt2 = new double[1000];
        SPIAccess access = new SPIAccess(FTDIAccess.GetFirstDevice(), CPOL_Val.HIGH,
            CPHA_Val.SECOND_EDGE, Freq_Val.F48Mhz, FREQ_Divider.DIV_2);

        public HardwareSampler()
        {
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            for (int i = 0; i < dataIn.Length/4; i++)
            {
                dataIn[i*4] = 8;
            }
            access.ReadWrite(dataIn, dataOut);

            for (int i = 0; i < dataOut.Length/4; i++) {
                outputValB = ((dataOut[i*4] << 8) + dataOut[i*4+1]) >> 2;
                outputValA = ((dataOut[i * 4 + 2] << 8) + dataOut[i * 4 + 3]) >> 2;
                outputVolt[i] = ((outputValB - 512) * 3.3) / (784 - 236);
                outputVoltB[i] = ((outputValA - 512) * 3.3) / (784 - 236);
            }
            if (TriggerOn)
            {
                for (int i = 0; i < outputVolt.Length; i++)
                {
                    if(i+1 < outputVolt.Length)
                    {
                        if (outputVolt[i] < Triggerlevel && outputVolt[i + 1] >= Triggerlevel)
                        {
                            outputVolt1 = outputVolt.Skip(i).Take(1000).ToArray();
                            outputVolt2 = outputVoltB.Skip(i).Take(1000).ToArray();
                            break; 
                        }
                    }
                    
                }
            }


            if (TriggerOn)
            {
                newDataA?.Invoke(outputVolt1);
                newDataB?.Invoke(outputVolt2);
            }
            else{
                newDataA?.Invoke(outputVolt);
                newDataB?.Invoke(outputVoltB);
            }

        }

        public DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Render);
        public ChannelMode Mode { get => d; set => d=value; }
        public double Triggerlevel
        {
            get => trigLevel;
            set
            {
                
                if (TriggerOn)
                {
                    trigLevel = value;
                }
            }
        }
        public bool TriggerOn { get => trigon; set => trigon = value; }

        public event newDataDel? newDataA;
        public event newDataDel? newDataB;

        public void start()
        {
            timer.Start();

        }

        public void stop()
        {
            timer.Stop();
        }
    }
}
