
# RISC-V Machine Code ↔ Assembly Converter

A WPF (.NET 9) desktop application that converts between RISC-V assembly instructions and their 32-bit machine code representations.

## Features

- **Bidirectional Conversion**: Convert between RISC-V assembly code and machine code
- **Multiple Instruction Types**: Support for all RISC-V instruction formats:
  - **R-type**: Register operations (add, sub, sll, slt, etc.)
  - **I-type**: Immediate operations (addi, lw, jalr, etc.)
  - **S-type**: Store operations (sb, sh, sw)
  - **U-type**: Upper immediate (lui, auipc)
  - **B-type**: Branch operations (beq, bne, blt, etc.)
  - **J-type**: Jump operations (jal)

- **Flexible Output Formats**: Output machine code in binary or hexadecimal
- **User-Friendly Interface**: Simple WPF GUI for easy conversion

## Getting Started

### Prerequisites
- .NET 9 SDK or later
- Visual Studio 2022 or Visual Studio Code

### Installation

1. Clone the repository:
2.  Build the project: 
3. Run the application:


## Usage

1. Enter a RISC-V instruction or machine code in the input field
2. Use the checkbox to specify conversion direction:
   - **Checked**: Assembly to Machine Code
   - **Unchecked**: Machine Code to Assembly
3. Click the "Convert" button to see the result
4. The output will be displayed in the output field

### Examples

**Assembly to Machine Code:**


**Machine Code to Assembly:**


## Supported Instructions

### R-Type
add, sub, sll, slt, sltu, xor, srl, sra, or, and

### I-Type
addi, slti, sltiu, xori, ori, andi, slli, srli, srai, lb, lh, lw, lbu, lhu, jalr

### S-Type
sb, sh, sw

### U-Type
lui, auipc

### B-Type
beq, bne, blt, bge, bltu, bgeu

### J-Type
jal

## Architecture

The project is structured with the following components:

- **MainWindow.xaml**: UI interface
- **MainWindow.xaml.cs**: Main application logic
- **Models/**: Instruction type implementations
  - `TypeR.cs`: R-type instruction handler
  - `TypeI.cs`: I-type instruction handler
  - `TypeS.cs`: S-type instruction handler
  - `TypeU.cs`: U-type instruction handler
  - `TypeB.cs`: B-type instruction handler
  - `TypeJ.cs`: J-type instruction handler

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Contributing

Contributions are welcome! Feel free to submit issues or pull requests.

## Acknowledgments

- RISC-V ISA Specification


