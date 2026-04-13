using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_MachineCode_to_Assembly.Models
{
    // Base abstract class for all instruction types
    public abstract class RiscVInstruction
    {
        
     
            public abstract string ConvertToMachineCode(string assembly, bool inBinary);
            public abstract string ConvertToAssembly(string machineCode, bool isInputBinary);

            
            protected string BinaryToHex(string binary)
            {
                // Ensure binary string length is a multiple of 4
                while (binary.Length % 4 != 0)
                    binary = "0" + binary;

                string hex = "";
                for (int i = 0; i < binary.Length; i += 4)
                {
                    string fourBits = binary.Substring(i, 4);
                    int value = Convert.ToInt32(fourBits, 2);
                    hex += value.ToString("X");
                }
                return hex;
            }

            protected string HexToBinary(string hex)
            {
                string binary = "";
                foreach (char c in hex)
                {
                    int value = Convert.ToInt32(c.ToString(), 16);
                    binary += Convert.ToString(value, 2).PadLeft(4, '0');
                }
                return binary;
            }

            protected string FormatBinaryOutput(string binary, bool inBinary)
            {
                return inBinary ? binary : "0x" + BinaryToHex(binary);
            }

            protected string ParseInput(string input, bool isInputBinary)
            {
                if (isInputBinary)
                {
                    // Clean any spaces or prefixes
                    input = input.Replace(" ", "").Replace("0b", "");
                    return input;
                }
                else
                {
                    // Handle hex input and convert to binary
                    input = input.Replace(" ", "").Replace("0x", "");
                    return HexToBinary(input);
                }
            }

            protected int GetRegisterNumber(string reg)
            {
                if (reg.StartsWith("x"))
                {
                    return int.Parse(reg.Substring(1));
                }
                // Handle ABI register names
                Dictionary<string, int> abiNames = new Dictionary<string, int>
            {
                {"x0", 0}, {"x1", 1}, {"x2", 2}, {"x3", 3}, {"x4", 4},
                {"x5", 5}, {"x6", 6}, {"x7", 7}, {"x8", 8}, {"x9", 9},
                {"x10", 10}, {"x11", 11}, {"x12", 12}, {"x13", 13}, {"x14", 14}, {"x15", 15}, {"x16", 16}, {"x17", 17},
                {"x18", 18}, {"x19", 19}, {"x20", 20}, {"x21", 21}, {"x22", 22}, {"x23", 23}, {"x24", 24}, {"x25", 25},
                {"x26", 26}, {"x27", 27}, {"x28", 28}, {"x29", 29}, {"x30", 30}, {"x31", 31}
            };

                if (abiNames.ContainsKey(reg))
                {
                    return abiNames[reg];
                }

                throw new ArgumentException($"Invalid register name: {reg}");
            }

        protected string GetRegisterName(int regNum)
        {
            if (regNum < 0 || regNum > 31)
                throw new ArgumentException($"Invalid register number: {regNum}");

            Dictionary<int, string> abiNames = new Dictionary<int, string>
            {
                {0, "x0"}, {1, "x1"}, {2, "x2"}, {3, "x3"}, {4, "x4"},
                {5, "x5"}, {6, "x6"}, {7, "x7"}, {8, "x8"}, {9, "x9"},
                {10, "x10"}, {11, "x11"}, {12, "x12"}, {13, "x13"}, {14, "x14"}, {15, "x15"}, {16, "x16"}, {17, "x17"},
                {18, "x18"}, {19, "x19"}, {20, "x20"}, {21, "x21"}, {22, "x22"}, {23, "x23"}, {24, "x24"}, {25, "x25"},
                {26, "x26"}, {27, "x27"}, {28, "x28"}, {29, "x29"}, {30, "x30"}, {31, "x31"}
            };

            return abiNames[regNum];
        }



        public static string DetermineInstructionType(string assembly)
        {
            string mnemonic = assembly.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0].ToLower();

            string[] rTypeInstructions = { "add", "sub", "sll", "slt", "sltu", "xor", "srl", "sra", "or", "and" };
            string[] iTypeInstructions = { "addi", "slti", "sltiu", "xori", "ori", "andi", "slli", "srli", "srai", "lb", "lh", "lw", "lbu", "lhu", "jalr" };
            string[] sTypeInstructions = { "sb", "sh", "sw" };
            string[] uTypeInstructions = { "lui", "auipc" };
            string[] bTypeInstructions = { "beq", "bne", "blt", "bge", "bltu", "bgeu" };
            string[] jTypeInstructions = { "jal" };

            if (Array.IndexOf(rTypeInstructions, mnemonic) >= 0) return "R";
            if (Array.IndexOf(iTypeInstructions, mnemonic) >= 0) return "I";
            if (Array.IndexOf(sTypeInstructions, mnemonic) >= 0) return "S";
            if (Array.IndexOf(uTypeInstructions, mnemonic) >= 0) return "U";
            if (Array.IndexOf(bTypeInstructions, mnemonic) >= 0) return "B";
            if (Array.IndexOf(jTypeInstructions, mnemonic) >= 0) return "J";

            throw new ArgumentException($"Unknown instruction mnemonic: {mnemonic}");
        }

        public static string DetermineInstructionTypeFromOpcode(string opcode)
        {
            switch (opcode)
            {
                case "0110011": return "R";  // R-type
                case "0010011": case "0000011": case "1100111": return "I";  // I-type
                case "0100011": return "S";  // S-type
                case "0110111": case "0010111": return "U";  // U-type
                case "1100011": return "B";  // B-type
                case "1101111": return "J";  // J-type
                default: throw new ArgumentException($"Unknown opcode: {opcode}");
            }
        }

    }
}
