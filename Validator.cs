using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RX_Store
{
    public abstract class ValidatorBase
    {
        /*public static bool IsPresent(TextBox textBox, string name)
        {
            if (textBox.Text == "")
            {
                MessageBox.Show(name + "is a required field.", "Entry Error");
                return false;
            }
            return true;
        }

        //Method for catch wrong type data decimal
        public static bool IsDecimal(TextBox textBox, string name)
        {
            try
            {
                Convert.ToDecimal(textBox.Text);
                return true;
            }
            catch (FormatException)
            {
                MessageBox.Show(name + " must be Decimal value", "Entry Error");
                textBox.Focus();
                return false;
            }
        }

        //Method for catch Wrong type data int32
        public static bool IsInt32(TextBox textBox, string name)
        {
            try
            {
                Convert.ToInt32(textBox.Text);
                return true;
            }
            catch (FormatException)
            {
                MessageBox.Show(name + " must be Int value", "Entry Error");
                textBox.Focus();
                return false;
            }
        }

        //Method for catch range for inputed number
        public static bool IsInRange(TextBox textBox, string name, decimal min, decimal max)
        {
            decimal number = Convert.ToDecimal(textBox.Text);
            if (number < min | number > max)
            {
                MessageBox.Show(name + " must be between" + min + "and" + max + ".", "Entry Error");
                textBox.Focus();
                return false;
            }
            return true;
        }

        public static bool IsPresent(ComboBox comboBox, string name)
        {
            if (comboBox.SelectedIndex == -1)
            {
                MessageBox.Show(name + " is a required field.", "Entry Error");
                return false;
            }
            return true;
        }

        public static bool IsDateSelected(DateTimePicker dtPicker, string name)
        {
            if (dtPicker.Value == null)
            {
                MessageBox.Show($"{name} is required.", "Entry Error");
                dtPicker.Focus();
                return false;
            }
            return true;
        } */


        // ================ Apply Pattern ========================================

        public bool Validate()
        {
            return ValidatePresence() && ValidateFormat() && ValidateRange();
        }

        // Steps that subclasses can override
        protected abstract bool ValidatePresence();
        protected abstract bool ValidateFormat();
        protected virtual bool ValidateRange() { return true; }


    }

    // Concrete validator for TextBox validation
    public class TextBoxValidator : ValidatorBase
    {
        protected readonly System.Windows.Forms.TextBox _textBox;
        protected readonly string _fieldName;


        public TextBoxValidator(System.Windows.Forms.TextBox textBox, string fieldName)
        {
            _textBox = textBox;
            _fieldName = fieldName;
        }

        protected override bool ValidatePresence()
        {
            if (string.IsNullOrWhiteSpace(_textBox.Text))
            {
                MessageBox.Show($"{_fieldName} is a required field.", "Entry Error");
                _textBox.Focus();
                return false;
            }
            return true;
        }

        protected override bool ValidateFormat()
        {
            return true;  // No default format validation for generic text input
        }
    }

    // Concrete validator for Numeric TextBox (Decimal)
    public class DecimalValidator : TextBoxValidator
    {
        public DecimalValidator(System.Windows.Forms.TextBox textBox, string fieldName) : base(textBox, fieldName) { }

        protected override bool ValidateFormat()
        {
            if (!decimal.TryParse(_textBox.Text, out _))
            {
                MessageBox.Show($"{_fieldName} must be a decimal value.", "Entry Error");
                _textBox.Focus();
                return false;
            }
            return true;
        }
    }

    // Concrete validator for Numeric TextBox (Int32)
    public class IntValidator : TextBoxValidator
    {
        public IntValidator(System.Windows.Forms.TextBox textBox, string fieldName) : base(textBox, fieldName) { }

        protected override bool ValidateFormat()
        {
            if (!int.TryParse(_textBox.Text, out _))
            {
                MessageBox.Show($"{_fieldName} must be an integer value.", "Entry Error");
                _textBox.Focus();
                return false;
            }
            return true;
        }
    }

    // Concrete validator for Numeric Range
    public class RangeValidator : DecimalValidator
    {
        private readonly decimal _min;
        private readonly decimal _max;

        public RangeValidator(System.Windows.Forms.TextBox textBox, string fieldName, decimal min, decimal max)
            : base(textBox, fieldName)
        {
            _min = min;
            _max = max;
        }

        protected override bool ValidateRange()
        {
            if (decimal.TryParse(_textBox.Text, out decimal value))
            {
                if (value < _min || value > _max)
                {
                    MessageBox.Show($"{_fieldName} must be between {_min} and {_max}.", "Entry Error");
                    _textBox.Focus();
                    return false;
                }
                return true;
            }
            return false;
        }
    }

    // Concrete validator for ComboBox
    public class ComboBoxValidator : ValidatorBase
    {
        private readonly System.Windows.Forms.ComboBox _comboBox;
        private readonly string _fieldName;

        public ComboBoxValidator(System.Windows.Forms.ComboBox comboBox, string fieldName)
        {
            _comboBox = comboBox;
            _fieldName = fieldName;
        }

        protected override bool ValidatePresence()
        {
            if (_comboBox.SelectedIndex == -1)
            {
                MessageBox.Show($"{_fieldName} is a required field.", "Entry Error");
                return false;
            }
            return true;
        }

        protected override bool ValidateFormat()
        {
            return true;
        }
    }

    // Concrete validator for DateTimePicker
    public class DateTimeValidator : ValidatorBase
    {
        private readonly DateTimePicker _dtPicker;
        private readonly string _fieldName;

        public DateTimeValidator(DateTimePicker dtPicker, string fieldName)
        {
            _dtPicker = dtPicker;
            _fieldName = fieldName;
        }

        protected override bool ValidatePresence()
        {
            if (_dtPicker.Value == null)
            {
                MessageBox.Show($"{_fieldName} is required.", "Entry Error");
                _dtPicker.Focus();
                return false;
            }
            return true;
        }

        protected override bool ValidateFormat()
        {
            return true;
        }
    }
}
