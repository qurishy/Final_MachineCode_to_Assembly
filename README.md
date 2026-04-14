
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
