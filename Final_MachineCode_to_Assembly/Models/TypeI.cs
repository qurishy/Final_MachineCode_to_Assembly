using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    public class TypeI : RiscVInstruction
    {
        private Dictionary<string, string> opcodesFunct3 = new Dictionary<string, string>
        {
            // Instruction -> "opcode,funct3"
            {"addi", "0010011,000"},
            {"slti", "0010011,010"},
            {"sltiu", "0010011,011"},
            {"xori", "0010011,100"},
            {"ori", "0010011,110"},
            {"andi", "0010011,111"},
            {"slli", "0010011,001"}, // Note: Shift instructions have special handling
            {"srli", "0010011,101"},
            {"srai", "0010011,101"},
            {"lb", "0000011,000"},
            {"lh", "0000011,001"},
            {"lw", "0000011,010"},
            {"lbu", "0000011,100"},
            {"lhu", "0000011,101"},
            {"jalr", "1100111,000"}
        };

        private Dictionary<string, string> reverseMapping = new Dictionary<string, string>();

        public TypeI()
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
            // Two main formats:
            // 1. addi rd, rs1, imm
            // 2. lw rd, imm(rs1)

            string pattern1 = @"^\s*(\w+)\s+(\w+),\s*(\w+),\s*(-?\d+)\s*$";
            string pattern2 = @"^\s*(\w+)\s+(\w+),\s*(-?\d+)\((\w+)\)\s*$";

            Match match = Regex.Match(assembly, pattern1);
            bool isLoadStore = false;

            if (!match.Success)
            {
                match = Regex.Match(assembly, pattern2);
                isLoadStore = true;

                if (!match.Success)
                {
                    throw new ArgumentException("Invalid I-type instruction format");
                }
            }

            string instruction = match.Groups[1].Value.ToLower();
            string rd = match.Groups[2].Value.ToLower();
            string rs1;
            int imm;

            if (isLoadStore)
            {
                imm = int.Parse(match.Groups[3].Value);
                rs1 = match.Groups[4].Value.ToLower();
            }
            else
            {
                rs1 = match.Groups[3].Value.ToLower();
                imm = int.Parse(match.Groups[4].Value);
            }

            if (!opcodesFunct3.ContainsKey(instruction))
            {
                throw new ArgumentException($"Unknown I-type instruction: {instruction}");
            }

            string[] parts = opcodesFunct3[instruction].Split(',');
            string opcode = parts[0];
            string funct3 = parts[1];

            int rdNum = GetRegisterNumber(rd);
            int rs1Num = GetRegisterNumber(rs1);

            string rdBinary = Convert.ToString(rdNum, 2).PadLeft(5, '0');
            string rs1Binary = Convert.ToString(rs1Num, 2).PadLeft(5, '0');

            // Special handling for shift instructions
            string immBinary;
            if (instruction == "slli" || instruction == "srli" || instruction == "srai")
            {
                if (instruction == "srai")
                {
                    immBinary = "0100000" + Convert.ToString(imm & 0x1F, 2).PadLeft(5, '0');
                }
                else
                {
                    immBinary = "0000000" + Convert.ToString(imm & 0x1F, 2).PadLeft(5, '0');
                }
            }
            else
            {
                // Regular 12-bit immediate
                immBinary = Convert.ToString(imm & 0xFFF, 2).PadLeft(12, '0');
                if (imm < 0)
                {
                    // Calculate two's complement for negative values
                    int positiveImm = Math.Abs(imm);
                    int twosComplement = (~positiveImm + 1) & 0xFFF;
                    immBinary = Convert.ToString(twosComplement, 2).PadLeft(12, '0');
                }
            }

            string machineCode = immBinary + rs1Binary + funct3 + rdBinary + opcode;

            return FormatBinaryOutput(machineCode, inBinary);
        }

        public override string ConvertToAssembly(string machineCode, bool isInputBinary)
        {
            string binary = ParseInput(machineCode, isInputBinary);

            if (binary.Length != 32)
            {
                throw new ArgumentException("I-type instruction must be 32 bits");
            }

            string imm = binary.Substring(0, 12);
            string rs1 = binary.Substring(12, 5);
            string funct3 = binary.Substring(17, 3);
            string rd = binary.Substring(20, 5);
            string opcode = binary.Substring(25, 7);

            string key = $"{opcode},{funct3}";

            // Check for shift instructions (slli, srli, srai)
            string instruction;
            if (opcode == "0010011" && (funct3 == "001" || funct3 == "101"))
            {
                string funct7 = imm.Substring(0, 7);
                if (funct3 == "001")
                {
                    instruction = "slli";
                }
                else
                {
                    // funct3 == "101"
                    instruction = (funct7 == "0000000") ? "srli" : "srai";
                }
            }
            else if (reverseMapping.ContainsKey(key))
            {
                instruction = reverseMapping[key];
            }
            else
            {
                throw new ArgumentException($"Unknown I-type instruction with opcode={opcode}, funct3={funct3}");
            }

            string rdName = GetRegisterName(Convert.ToInt32(rd, 2));
            string rs1Name = GetRegisterName(Convert.ToInt32(rs1, 2));

            // Convert immediate for shift instructions
            int immValue;
            if (instruction == "slli" || instruction == "srli" || instruction == "srai")
            {
                immValue = Convert.ToInt32(imm.Substring(7, 5), 2);
            }
            else
            {
                // Sign extend the immediate
                bool isNegative = imm[0] == '1';
                immValue = Convert.ToInt32(imm, 2);
                if (isNegative)
                {
                    // Sign-extend: if the MSB is 1, we need to extend the sign bits
                    immValue = immValue - (1 << 12);
                }
            }

            // Format based on instruction type
            if (opcode == "0000011")  // Load instructions
            {
                return $"{instruction} {rdName}, {immValue}({rs1Name})";
            }
            else  // Other I-type instructions
            {
                return $"{instruction} {rdName}, {rs1Name}, {immValue}";
            }
        }
    }
}
