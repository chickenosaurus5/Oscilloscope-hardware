using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Media;
using System.Windows.Threading;

namespace oscilloscope
{
    internal class SimuSampler : ISampler
    {
        //fields
        private double trigLevel;
        private bool trigState;

        private static Random rnd = new Random();
        private double phaseA = rnd.NextDouble() * 2 * Math.PI;
        private double phaseB = rnd.NextDouble() * 2 * Math.PI;

        ChannelMode mode;

        public event newDataDel? newDataA;
        public event newDataDel? newDataB;

        public DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Render);

        public SimuSampler() {
            timer.Interval = TimeSpan.FromMilliseconds(5);
            timer.Tick += Timer_Tick;
        }

        //methods
        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (!TriggerOn)
            {
                phaseA += 0.05;
                phaseB += 0.02;
            }
            newDataA?.Invoke(generateSine(phaseA));
            newDataB?.Invoke(generateSine(phaseB));
            
        }

        private double[] generateSine( double phase)
        {
            double[] arr = new double[200];
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = 1.65 * Math.Sin((i * 0.4) + phase);
            }
            return arr;
        }
        
        public void start()
        {
            timer.Start();
        }

        public void stop()
        {
            //clears polylines
            //newDataA?.Invoke([]);
            //newDataB?.Invoke([]);
            timer.Stop();
        }

        //properties
        public ChannelMode Mode { get => mode; set => mode = value; }
        public double Triggerlevel 
        { 
            get => trigLevel; 
            set
            {
                trigLevel = value;
                if (TriggerOn)
                {
                    phaseA = value;
                    phaseB = -value;
                    newDataA?.Invoke(generateSine(phaseA));
                    newDataB?.Invoke(generateSine(phaseB));
                }
            }  
        }

        public bool TriggerOn { get => trigState; set => trigState = value; } 
    }
}
