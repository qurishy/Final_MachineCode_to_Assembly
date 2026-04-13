using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeR : RiscVInstruction
    {
        private Dictionary<string, string> opcodeFunct3Funct7 = new Dictionary<string, string>
        {
            // Instruction name -> "opcode,funct3,funct7"
            {"add", "0110011,000,0000000"},
            {"sub", "0110011,000,0100000"},
            {"sll", "0110011,001,0000000"},
            {"slt", "0110011,010,0000000"},
            {"sltu", "0110011,011,0000000"},
            {"xor", "0110011,100,0000000"},
            {"srl", "0110011,101,0000000"},
            {"sra", "0110011,101,0100000"},
            {"or", "0110011,110,0000000"},
            {"and", "0110011,111,0000000"}
        };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeR()
        {
            // Build the reverse mapping for machine code to assembly conversion
            foreach (var kvp in opcodeFunct3Funct7)
            {
                string[] parts = kvp.Value.Split(',');
                string key = $"{parts[0]},{parts[1]},{parts[2]}";
                reverseMapping[key] = kvp.Key;
            }
        }

        public override string ConvertToMachineCode(string assembly, bool inBinary)
        {
            // Format: add rd, rs1, rs2
            string pattern = @"^\s*(\w+)\s+(\w+),\s*(\w+),\s*(\w+)\s*$";
            Match match = Regex.Match(assembly, pattern);

            if (!match.Success)
            {
                throw new ArgumentException("Invalid R-type instruction format");
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rd = match.Groups[2].Value.ToLower();
            string rs1 = match.Groups[3].Value.ToLower();
            string rs2 = match.Groups[4].Value.ToLower();

            if (!opcodeFunct3Funct7.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown R-type instruction: {instruction}");
            }

            string[] parts = opcodeFunct3Funct7[instruction].Split(',');
            string opcode = parts[0];
            string funct3 = parts[1];
            string funct7 = parts[2];

            int rdNum = GetRegisterNumber(rd);
            int rs1Num = GetRegisterNumber(rs1);
            int rs2Num = GetRegisterNumber(rs2);

            string rdBinary = Convert.ToString(rdNum, 2).PadLeft(5, '0');
            string rs1Binary = Convert.ToString(rs1Num, 2).PadLeft(5, '0');
            string rs2Binary = Convert.ToString(rs2Num, 2).PadLeft(5, '0');

            string machineCode = funct7 + rs2Binary + rs1Binary + funct3 + rdBinary + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("R-type instruction must be 32 bits");
            }

            string funct7 = binary.Substring(0, 7);
            string rs2 = binary.Substring(7, 5);
            string rs1 = binary.Substring(12, 5);
            string funct3 = binary.Substring(17, 3);
            string rd = binary.Substring(20, 5);
            string opcode = binary.Substring(25, 7);

            string key = $"{opcode},{funct3},{funct7}";
            if (!reverseMapping.ContainsKey(key))
            {
                throw new ArgumentException($"Unknown R-type instruction with opcode={opcode}, funct3={funct3}, funct7={funct7}");
            }

            string instruction = reverseMapping[key];
            string rdName = GetRegisterName(Convert.ToInt32(rd, 2));
            string rs1Name = GetRegisterName(Convert.ToInt32(rs1, 2));
            string rs2Name = GetRegisterName(Convert.ToInt32(rs2, 2));

            return $"{instruction} {rdName}, {rs1Name}, {rs2Name}";
        }
    }
}
