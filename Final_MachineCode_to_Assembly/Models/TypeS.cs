using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeS : RiscVInstruction
    {
        private Dictionary<string, string> opcodesFunct3 = new Dictionary<string, string>
        {
            // Instruction -> "opcode,funct3"
            {"sb", "0100011,000"},
            {"sh", "0100011,001"},
            {"sw", "0100011,010"}
        };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeS()
        {
            // Build reverse mapping
            foreach (var kvp in opcodesFunct3)
            {
                string[] parts = kvp.Value.Split(',');
                string key = $"{parts[0]},{parts[1]}";
                reverseMapping[key] = kvp.Key;
            }
        }

        public override string ConvertToMachineCode(string assembly, bool inBinary)
        {
            // Format: sw rs2, imm(rs1)
            string pattern = @"^\s*(\w+)\s+(\w+),\s*(-?\d+)\((\w+)\)\s*$";
            Match match = Regex.Match(assembly, pattern);

            if (!match.Success)
            {
                throw new ArgumentException("Invalid S-type instruction format");
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rs2 = match.Groups[2].Value.ToLower();
            int imm = int.Parse(match.Groups[3].Value);
            string rs1 = match.Groups[4].Value.ToLower();

            if (!opcodesFunct3.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown S-type instruction: {instruction}");
            }

            string[] parts = opcodesFunct3[instruction].Split(',');
            string opcode = parts[0];
            string funct3 = parts[1];

            int rs1Num = GetRegisterNumber(rs1);
            int rs2Num = GetRegisterNumber(rs2);

            string rs1Binary = Convert.ToString(rs1Num, 2).PadLeft(5, '0');
            string rs2Binary = Convert.ToString(rs2Num, 2).PadLeft(5, '0');

            // Handle immediate for S-type: split into imm[11:5] and imm[4:0]
            string immBinary = Convert.ToString(imm & 0xFFF, 2).PadLeft(12, '0');
            if (imm < 0)
            {
                // Calculate two's complement for negative values
                int positiveImm = Math.Abs(imm);
                int twosComplement = (~positiveImm + 1) & 0xFFF;
                immBinary = Convert.ToString(twosComplement, 2).PadLeft(12, '0');
            }

            string imm11_5 = immBinary.Substring(0, 7); // Most significant 7 bits
            string imm4_0 = immBinary.Substring(7, 5);  // Least significant 5 bits

            string machineCode = imm11_5 + rs2Binary + rs1Binary + funct3 + imm4_0 + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("S-type instruction must be 32 bits");
            }

            string imm11_5 = binary.Substring(0, 7);
            string rs2 = binary.Substring(7, 5);
            string rs1 = binary.Substring(12, 5);
            string funct3 = binary.Substring(17, 3);
            string imm4_0 = binary.Substring(20, 5);
            string opcode = binary.Substring(25, 7);

            string key = $"{opcode},{funct3}";
            if (!reverseMapping.ContainsKey(key))
            {
                throw new ArgumentException($"Unknown S-type instruction with opcode={opcode}, funct3={funct3}");
            }

            string instruction = reverseMapping[key];
            string rs1Name = GetRegisterName(Convert.ToInt32(rs1, 2));
            string rs2Name = GetRegisterName(Convert.ToInt32(rs2, 2));

            // Combine the immediate parts and sign-extend
            string immBinary = imm11_5 + imm4_0;
            bool isNegative = immBinary[0] == '1';
            int immValue = Convert.ToInt32(immBinary, 2);
            if (isNegative)
            {
                // Sign-extend
                immValue = immValue - (1 << 12);
            }

            return $"{instruction} {rs2Name}, {immValue}({rs1Name})";
        }
    }
}
