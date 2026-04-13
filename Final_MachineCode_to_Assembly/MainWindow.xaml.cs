using Final_MachineCode_to_Assembly.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Final_MachineCode_to_Assembly
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, RiscVInstruction> _instructionHandlers;

        public MainWindow()
        {

            InitializeComponent();

            
            _instructionHandlers = new Dictionary<string, RiscVInstruction>
       
            {
            { "R", new TypeR() },
            { "I", new TypeI() },
            { "S", new TypeS() },
            { "U", new TypeU() },
            { "B", new TypeB() },
            { "J", new TypeJ() }
       
            };

        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string input = InputTextBox.Text.Trim();
            bool isAssemblyToMachineCode = ConversionCheckBox.IsChecked == true;

            try
            {
                string output = isAssemblyToMachineCode
                    ? ConvertAssemblyToMachineCode(input, outputInBinary: true)
                    : ConvertMachineCodeToAssembly(input, IsBinaryString(input));

                OutputTextBox.Text = output;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Conversion Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



        private string ConvertAssemblyToMachineCode(string assembly, bool outputInBinary)
        {
            string instructionType = RiscVInstruction.DetermineInstructionType(assembly);
            return _instructionHandlers[instructionType].ConvertToMachineCode(assembly, outputInBinary);
        }

       

        private string ConvertMachineCodeToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = isInputBinary
                ? machineCode.Replace(" ", "").Replace("0b", "")
                : HexToBinary(machineCode.Replace(" ", "").Replace("0x", ""));

            if (binary.Length != 32)
                throw new ArgumentException("Machine code must be 32 bits");

            string opcode = binary.Substring(25, 7);
            string instructionType = RiscVInstruction.DetermineInstructionTypeFromOpcode(opcode);

            return _instructionHandlers[instructionType].ConvertToAssembly(machineCode, isInputBinary);
        }





        private bool IsBinaryString(string input)
        {
            input = input.Replace(" ", "").Replace("0b", "");
            return !string.IsNullOrEmpty(input) && input.All(c => c == '0' || c == '1');
        }



        
        private string HexToBinary(string hex)
        {
            StringBuilder binary = new StringBuilder();
            foreach (char c in hex)
            {
                int value = Convert.ToInt32(c.ToString(), 16);
                binary.Append(Convert.ToString(value, 2).PadLeft(4, '0'));
            }
            return binary.ToString();
        }

    }
}