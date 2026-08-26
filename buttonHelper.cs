using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace oscilloscope
{
    internal class ButtonHelper : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        private readonly Action _execute;

        public ButtonHelper(Action execute)
        {
            _execute = execute;
        }
        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            _execute();
        }
    }
}
