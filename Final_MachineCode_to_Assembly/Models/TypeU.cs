using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeU : RiscVInstruction
    {
        private Dictionary<string, string> opcodes = new Dictionary<string, string>
        {
            {"lui", "0110111"},
            {"auipc", "0010111"}
        };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeU()
        {
            // Build reverse mapping
            foreach (var kvp in opcodes)
            {
                reverseMapping[kvp.Value] = kvp.Key;
            }
        }

        public override string ConvertToMachineCode(string assembly, bool inBinary)
        {
            // Format: lui rd, imm
            string pattern = @"^\s*(\w+)\s+(\w+),\s*(-?\d+)\s*$";
            Match match = Regex.Match(assembly, pattern);

            if (!match.Success)
            {
                throw new ArgumentException("Invalid U-type instruction format");
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rd = match.Groups[2].Value.ToLower();
            int imm = int.Parse(match.Groups[3].Value);

            if (!opcodes.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown U-type instruction: {instruction}");
            }

            string opcode = opcodes[instruction];
            int rdNum = GetRegisterNumber(rd);
            string rdBinary = Convert.ToString(rdNum, 2).PadLeft(5, '0');

            // U-type immediate is top 20 bits
            string immBinary = Convert.ToString(imm & 0xFFFFF, 2).PadLeft(20, '0');
            if (imm < 0)
            {
                // Calculate two's complement for negative values
                int positiveImm = Math.Abs(imm);
                int twosComplement = (~positiveImm + 1) & 0xFFFFF;
                immBinary = Convert.ToString(twosComplement, 2).PadLeft(20, '0');
            }

            string machineCode = immBinary + rdBinary + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("U-type instruction must be 32 bits");
            }

            string imm = binary.Substring(0, 20);
            string rd = binary.Substring(20, 5);
            string opcode = binary.Substring(25, 7);

            if (!reverseMapping.ContainsKey(opcode))
            {
                throw new ArgumentException($"Unknown U-type instruction with opcode={opcode}");
            }

            string instruction = reverseMapping[opcode];
            string rdName = GetRegisterName(Convert.ToInt32(rd, 2));

            // Sign-extend the immediate if necessary
            bool isNegative = imm[0] == '1';
            int immValue = Convert.ToInt32(imm, 2);
            if (isNegative)
            {
                // Sign-extend
                immValue = immValue - (1 << 20);
            }

            return $"{instruction} {rdName}, {immValue}";
        }
    }
}

