using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Input;
using System.Windows.Media;

namespace oscilloscope
{
    internal class ViewModel : INotifyPropertyChanged
    {
        HardwareSampler _sampler;
       

        //determines if simulation is started or not
        //using it in ChangeMode property to not subscribe to events before simulation is started
        private bool _started = false;
        private double vDivVal = 1;
        private string trigLable = "Trigger";

        public ICommand Start { get; }
        public ICommand Stop { get; }
        public ICommand TriggState { get; }

        private PointCollection Apoints = new PointCollection();
        private PointCollection Bpoints = new PointCollection();

        public event PropertyChangedEventHandler? PropertyChanged;


        public ViewModel(HardwareSampler sampler) {
            _sampler = sampler;
            
            Start = new ButtonHelper(() =>
            {
                _started = true;
                PropertyChanged(this, new PropertyChangedEventArgs(nameof(ChangeMode)));
                _sampler.start();


            });
            Stop = new ButtonHelper(() =>
            {
                _started = false;
                _sampler.stop();
                _sampler.newDataA -= AdataHandler;
                _sampler.newDataB -= BdataHandler;
            });

            TriggState = new ButtonHelper(() =>
            {
                _sampler.TriggerOn = !_sampler.TriggerOn;
                ChangeTrigLable = "Trigger " + _sampler.TriggerOn.ToString();
                PropertyChanged(this, new PropertyChangedEventArgs(nameof(ChangeTrigLable)));
            });
            

        }

        

        private void AdataHandler(double[] data)
        {
            
            SignalParamA = new Signalparameters(data);
            
            PointCollection newPoints = new PointCollection();
            for (int i = 0; i < data.Length; i++)
            {
                newPoints.Add(new System.Windows.Point(i, 100 - data[i]*25*(1/ChangeVdiv)));
            }
            PlotAPoints = newPoints;
            
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(PlotAPoints)));
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(SignalParamA)));

        }

        private void BdataHandler(double[] data)
        {
            SignalParamB = new Signalparameters(data);
            PointCollection newPoints = new PointCollection();
            for (int i = 0; i < data.Length; i++)
            {
                newPoints.Add(new System.Windows.Point(i, 100 - data[i] * 25 * (1 / ChangeVdiv)));
            }
            PlotBPoints = newPoints;
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(PlotBPoints)));
            PropertyChanged(this, new PropertyChangedEventArgs(nameof(SignalParamB)));
        }

        public PointCollection PlotAPoints { get => Apoints; set => Apoints = value;}
        public PointCollection PlotBPoints { get => Bpoints; set => Bpoints = value;}

        public string ChangeTrigLable { get => trigLable; set => trigLable = value; }
        public double ChangeTriggerLevel { get => _sampler.Triggerlevel; set => _sampler.Triggerlevel = value; }

        public Signalparameters SignalParamA { get; set; }

        public Signalparameters SignalParamB { get; set; }

        public double ChangeVdiv 
        { 
            get => vDivVal; 
            set 
            { 
                vDivVal = value; 
                PropertyChanged(this, new PropertyChangedEventArgs(nameof(ChangeDivLab))); 
            } 
        }

        public string ChangeDivLab { get => Math.Round( vDivVal,2).ToString() + " V/Div"; }

        
        public ChannelMode ChangeMode 
        { 
            get
            {
                if(_started)
                    switch (_sampler.Mode)
                    {
                        case ChannelMode.ChannelA:
                            _sampler.newDataA -= AdataHandler;
                            _sampler.newDataA += AdataHandler;
                            _sampler.newDataB -= BdataHandler;
                            PlotBPoints = new PointCollection();
                            PropertyChanged(this, new PropertyChangedEventArgs(nameof(PlotBPoints)));
                            break;
                        case ChannelMode.ChannelB:
                            _sampler.newDataB -= BdataHandler;
                            _sampler.newDataB += BdataHandler;
                            _sampler.newDataA -= AdataHandler;
                            PlotAPoints = new PointCollection();
                            PropertyChanged(this, new PropertyChangedEventArgs(nameof(PlotAPoints)));
                            break;
                        case ChannelMode.ChannelAB:
                            _sampler.newDataB -= BdataHandler;
                            _sampler.newDataB += BdataHandler;

                            _sampler.newDataA -= AdataHandler;
                            _sampler.newDataA += AdataHandler;
                            break;
                    }
                return _sampler.Mode;
            }
            set
            {
                _sampler.Mode = value;
                
            } 
        }
        
    }
}
