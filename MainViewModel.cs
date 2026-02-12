using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Windows.Input;
using CommunityToolkit.Mvvm;
using CommunityToolkit.Mvvm.Input;

namespace Calculator
{
    public partial class MainViewModel : INotifyPropertyChanged
    {
        private string _display;
        private ExpressionModel _expression;
        private string _currentNum;
        private bool _resultOnDisplay = false;

        public MainViewModel()
        {
            _display = "0";
            _expression = new ExpressionModel();
            _currentNum = "0";
            Display = "0";
        }

        public string Display
        {
            get { return  _display; }
            set 
            { 
                _display = value; 
                if (value == "") { _display = "0"; }
                NotifyPropertyChanged(nameof(Display));
            }
        }

        /// <summary>
        /// Button press command for number buttons
        /// </summary>
        /// <param name="number">number button that was pressed</param>
        [RelayCommand]
        void NumberButtonPress(string number)
        {
            //turn _currentNum positive or negative by adding or removing "-"
			if (number == "+-")
			{
				if (_currentNum != "0" && _currentNum != "")
				{
					if (_currentNum.Contains('-'))
					{
						_currentNum = _currentNum.Remove(0, 1);
						Display = Display.Remove(Display.LastIndexOf('-'), 1);
					}
					else
					{
						Display = Display.Insert(Display.LastIndexOf(_currentNum), "-");
						_currentNum = "-" + _currentNum;
					}
				}
                _resultOnDisplay = false;
				return;
			}

            //if the last "result" is on the display, don't add to the number, replace it
			if (_resultOnDisplay)
            {
                _display = "0";
                _currentNum = "0";
                _resultOnDisplay= false;
            }

            if (number == ".")
            {
                if (_currentNum.Contains('.'))
                {
                    return;
                }
                if (_currentNum == "0" || _currentNum == "")
                {
                    number = "0.";
                }
            }

            //update current num and display
            _currentNum = (_currentNum=="0") ? number : _currentNum + number;
			Display = (_display == "0") ? number : _display + number;
		}

        /// <summary>
        /// button press command for operation buttons
        /// </summary>
        /// <param name="operation"></param>
        [RelayCommand]
        void OperationButtonPress(string operation)
        {
            if (_currentNum.Equals("Divide by zero"))
            {
                return;
            }

            if (operation == "=")
            {
                EqualButtonPress();
                return;
            }

            //if there is already an operation stored in expression, either replace operation, or evaluate current expression then add on 
            if (_expression.Operation != "")
            {
                if (_currentNum == "")
                {
					_expression.Operation = operation;
					Display = Display[..^1] + operation;
                    return;
                }
                EqualButtonPress();
            }

            _expression.Operation = operation;
            // if there is a value in current num, save that as the first num in expression
            if (_currentNum != "")
            {
				_expression.FirstNum = _currentNum;
				_currentNum = "";
			}
            Display += operation;
            _resultOnDisplay = false;
        }

        /// <summary>
        /// clear display
        /// </summary>
        [RelayCommand]
        void ClearButtonPress()
        {
            Display = "0";
            _currentNum = "0";
            _expression.Clear();
        }

        /// <summary>
        /// Remove last character from display
        /// </summary>
        [RelayCommand]
        void BackButtonPress()
        {
            if (_display.Length == 0)
            {
                return;
            }
            Display = Display.Remove(Display.Length - 1);
            if (_currentNum.Length > 0)
            {
                _currentNum.Remove(_currentNum.Length - 1);
            } else
            {
                _expression.Operation = "";
            }
        }

        /// <summary>
        /// Evaluate expression and reset
        /// </summary>
        void EqualButtonPress()
        {
            _expression.SecondNum = _currentNum;
            if (_expression.Evaluate())
            {
                Display = _expression.Value;
                _currentNum = _expression.Value;
                _resultOnDisplay = true;
                _expression.Clear();
            }
        }



        
        public event PropertyChangedEventHandler? PropertyChanged;
        public void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
