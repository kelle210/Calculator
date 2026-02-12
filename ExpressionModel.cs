using System;
using System.Collections.Generic;
using System.Text;

namespace Calculator
{
    public class ExpressionModel
    {
        //value after expression is evaluated
        public string Value { get; private set; }
        //First number in expression
        public string FirstNum;
        //Second number in expression
        public string SecondNum;
        //Operation to complete
        public string Operation = "";

        public ExpressionModel() {
            Value = "";
            FirstNum = "";
            SecondNum = "";
        }

        /// <summary>
        /// Validate that all variables needed exist
        /// </summary>
        /// <returns>if expression is good or not</returns>
        private bool ValidateExpression()
        {
            return (FirstNum != "" && SecondNum != "" && Operation != "");
        }

        /// <summary>
        /// Evaluate the expression
        /// </summary>
        /// <returns>True if expression was evaluated</returns>
        public bool Evaluate()
        {
            if (!ValidateExpression())
            {
                return false; 
            }
            switch (Operation)
            {
                case("+"):
                    Value = (Convert.ToDouble(FirstNum) + Convert.ToDouble(SecondNum)).ToString();
                    break;
                case("-"):
                    Value = (Convert.ToDouble(FirstNum) - Convert.ToDouble(SecondNum)).ToString();
                    break;
                case("x"):
                    Value = (Convert.ToDouble(FirstNum) * Convert.ToDouble(SecondNum)).ToString();
                    break;
                case("÷"):
                    if (Convert.ToDouble(SecondNum) == 0)
                    {
                        Value = "Divide by zero";
                        break;
                    }
                    Value = (Convert.ToDouble(FirstNum) / Convert.ToDouble(SecondNum)).ToString();
                    break;
                case ("%"):
                    Value = ((Convert.ToDouble(FirstNum))%Convert.ToDouble(SecondNum)).ToString();
                    break;
                default:
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Clears the expression
        /// </summary>
        public void Clear()
        {
            Value = "";
            FirstNum = "";
            SecondNum = "";
            Operation = "";
        }
    }
}
