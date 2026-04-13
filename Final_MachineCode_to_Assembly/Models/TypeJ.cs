using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeJ : RiscVInstruction
    {

        private Dictionary<string, string> opcodes = new Dictionary<string, string>
    {
        {"jal", "1101111"}
    };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeJ()
        {
            // Build reverse mapping
            foreach (var kvp in opcodes)
            {
                reverseMapping[kvp.Value] = kvp.Key;
            }
        }

        public override string ConvertToMachineCode(string assembly, bool inBinary)
        {
            // Format: jal rd, imm
            string pattern = @"^\s*(\w+)\s+(\w+),\s*(-?\d+)\s*$";
            Match match = Regex.Match(assembly, pattern);

            if (!match.Success)
            {
                throw new ArgumentException("Invalid J-type instruction format");
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rd = match.Groups[2].Value.ToLower();
            int imm = int.Parse(match.Groups[3].Value);

            if (!opcodes.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown J-type instruction: {instruction}");
            }

            string opcode = opcodes[instruction];
            int rdNum = GetRegisterNumber(rd);
            string rdBinary = Convert.ToString(rdNum, 2).PadLeft(5, '0');

            // J-type immediate is complex: imm[20|10:1|11|19:12]
            string immBinary = Convert.ToString(imm & 0x1FFFFE, 2).PadLeft(21, '0');
            if (imm < 0)
            {
                // Calculate two's complement for negative values (21-bit immediate)
                int positiveImm = Math.Abs(imm);
                int twosComplement = (~positiveImm + 1) & 0x1FFFFE; // Making sure bit 0 is always 0
                immBinary = Convert.ToString(twosComplement, 2).PadLeft(21, '0');
            }

            // Reorder bits according to J-type format
            string imm20 = immBinary.Substring(0, 1);
            string imm19_12 = immBinary.Substring(1, 8);
            string imm11 = immBinary.Substring(9, 1);
            string imm10_1 = immBinary.Substring(10, 10);

            string machineCode = imm20 + imm10_1 + imm11 + imm19_12 + rdBinary + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("J-type instruction must be 32 bits");
            }

            string imm20 = binary.Substring(0, 1);
            string imm10_1 = binary.Substring(1, 10);
            string imm11 = binary.Substring(11, 1);
            string imm19_12 = binary.Substring(12, 8);
            string rd = binary.Substring(20, 5);
            string opcode = binary.Substring(25, 7);

            if (!reverseMapping.ContainsKey(opcode))
            {
                throw new ArgumentException($"Unknown J-type instruction with opcode={opcode}");
            }

            string instruction = reverseMapping[opcode];
            string rdName = GetRegisterName(Convert.ToInt32(rd, 2));

            // Reconstruct and sign-extend the immediate
            string immBinary = imm20 + imm19_12 + imm11 + imm10_1 + "0"; // Adding 0 for the LSB
            bool isNegative = imm20 == "1";
            int immValue = Convert.ToInt32(immBinary, 2);
            if (isNegative)
            {
                // Sign-extend
                immValue = immValue - (1 << 21);
            }

            return $"{instruction} {rdName}, {immValue}";
        }
    }
}
