using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeB: RiscVInstruction
    {

        private Dictionary<string, string> opcodesFunct3 = new Dictionary<string, string>
        {
            // Instruction -> "opcode,funct3"
            {"beq", "1100011,000"},
            {"bne", "1100011,001"},
            {"blt", "1100011,100"},
            {"bge", "1100011,101"},
            {"bltu", "1100011,110"},
            {"bgeu", "1100011,111"}
        };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeB()
        {
           // in here we are reverse mapping the machine code to assembly
            foreach (var kvp in opcodesFunct3)
            {
                string[] parts = kvp.Value.Split(',');
                string key = $"{parts[0]},{parts[1]}";
                reverseMapping[key] = kvp.Key;
            }
        }

        public override string ConvertToMachineCode(string assembly, bool inBinary)
        {
            // Format: beq rs1, rs2, imm
            string pattern = @"^\s*(\w+)\s+(\w+),\s*(\w+),\s*(-?\d+)\s*$";
            Match match = Regex.Match(assembly, pattern);

            if (!match.Success)
            {
                throw new ArgumentException("Invalid B-type instruction format");
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rs1 = match.Groups[2].Value.ToLower();
            string rs2 = match.Groups[3].Value.ToLower();
            int imm = int.Parse(match.Groups[4].Value);

            if (!opcodesFunct3.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown B-type instruction: {instruction}");
            }

            string[] parts = opcodesFunct3[instruction].Split(',');
            string opcode = parts[0];
            string funct3 = parts[1];

            int rs1Num = GetRegisterNumber(rs1);
            int rs2Num = GetRegisterNumber(rs2);

            string rs1Binary = Convert.ToString(rs1Num, 2).PadLeft(5, '0');
            string rs2Binary = Convert.ToString(rs2Num, 2).PadLeft(5, '0');

            // B-type immediate is a bit complex: imm[12|10:5|4:1|11]
            string immBinary = Convert.ToString(imm & 0x1FFE, 2).PadLeft(13, '0');
            if (imm < 0)
            {
                // Calculate two's complement for negative values (13-bit immediate)
                int positiveImm = Math.Abs(imm);
                int twosComplement = (~positiveImm + 1) & 0x1FFE; // Making sure bit 0 is always 0
                immBinary = Convert.ToString(twosComplement, 2).PadLeft(13, '0');
            }

            // Reorder bits according to B-type format
            string imm12 = immBinary.Substring(0, 1);
            string imm11 = immBinary.Substring(1, 1);
            string imm10_5 = immBinary.Substring(2, 6);
            string imm4_1 = immBinary.Substring(8, 4);

            string machineCode = imm12 + imm10_5 + rs2Binary + rs1Binary + funct3 + imm4_1 + imm11 + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("B-type instruction must be 32 bits");
            }

            string imm12 = binary.Substring(0, 1);
            string imm10_5 = binary.Substring(1, 6);
            string rs2 = binary.Substring(7, 5);
            string rs1 = binary.Substring(12, 5);
            string funct3 = binary.Substring(17, 3);
            string imm4_1 = binary.Substring(20, 4);
            string imm11 = binary.Substring(24, 1);
            string opcode = binary.Substring(25, 7);

            string key = $"{opcode},{funct3}";
            if (!reverseMapping.ContainsKey(key))
            {
                throw new ArgumentException($"Unknown B-type instruction with opcode={opcode}, funct3={funct3}");
            }

            string instruction = reverseMapping[key];
            string rs1Name = GetRegisterName(Convert.ToInt32(rs1, 2));
            string rs2Name = GetRegisterName(Convert.ToInt32(rs2, 2));

            // Reconstruct and sign-extend the immediate
            string immBinary = imm12 + imm11 + imm10_5 + imm4_1 + "0"; // Adding 0 for the LSB
            bool isNegative = imm12 == "1";
            int immValue = Convert.ToInt32(immBinary, 2);
            if (isNegative)
            {
                // Sign-extend
                immValue = immValue - (1 << 13);
            }

            return $"{instruction} {rs1Name}, {rs2Name}, {immValue}";
        }

    }
}
