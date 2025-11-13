# 🖥️ ConsoleDisplay

### _A Modern C# Library for Console Graphics_

**Transform your terminal into a 512×512 pixel canvas**

## ✨ Features

- 🎨 **Dual-Mode Rendering** — Each cell can be a pixel or text character
- 📐 **Large Canvas** — 512×512 grid for detailed visualizations
- 🚀 **Zero Dependencies** — Pure C# with .NET only
- 🎯 **Bounds-Safe** — Automatic handling of out-of-bounds operations
- 🧪 **Test-Friendly** — Perfect for unit testing ASCII output
- ⚡ **Lightweight** — Simple and efficient design

## 🚀 Quick Start

```csharp
using ConsoleDisplay;

var display = new ConsoleDisplay.ConsoleDisplay();

// Draw some pixels
display.SetPixel(10, 10, true);
display.SetPixel(11, 10, true);
display.SetPixel(12, 10, true);

// Add text
display.SetTextString(0, 0, "Hello, Console!");

// Render to terminal
display.Render();
```

## 📦 Installation

Add a reference to the ConsoleDisplay project or DLL in your project.

## 📚 API Reference

The library provides a `ConsoleDisplay` class with methods for pixel and text manipulation:

### Core Methods

- **`SetPixel(int x, int y, bool on = true)`** - Set individual pixels on/off
- **`SetText(int x, int y, char ch)`** - Place a single character
- **`SetTextString(int x, int y, string s)`** - Write a horizontal text string
- **`Clear()`** - Reset all cells to empty
- **`FillPixels(bool on)`** - Fill entire grid with pixels
- **`GetCell(int x, int y)`** - Retrieve cell information
- **`Render(TextWriter? writer = null)`** - Output to a TextWriter (Console by default)
- **`ToString(char pixelChar = '#', char emptyChar = ' ')`** - Convert display to string

### Types

- **`CellType`** enum - Empty, Pixel, or Text
- **`Cell`** struct - Holds cell state (Type, PixelOn, Ch)

### Constants

- **`Width`** - 512
- **`Height`** - 512

## 📝 Notes

- Coordinate system origin (0,0) is at top-left
- Out-of-bounds operations are silently ignored
- Not thread-safe
- Performance: O(1) for pixel/text operations

## 🏗️ Building

Build with .NET SDK:
```bash
dotnet build
```

## 📄 License

This project is licensed under the GNU General Public License v3.0 - see the [LICENSE](LICENSE) file for details.

## 🔗 Original Project

This is a C# port of the original C++ library: [ConsoleDisplay_cpp](https://github.com/ariplayz/ConsoleDisplay_cpp)

## 📖 Examples

### Drawing a Box
```csharp
var display = new ConsoleDisplay.ConsoleDisplay();

// Draw horizontal lines
for (int x = 5; x < 20; x++) {
    display.SetPixel(x, 5, true);
    display.SetPixel(x, 15, true);
}

// Draw vertical lines
for (int y = 5; y < 16; y++) {
    display.SetPixel(5, y, true);
    display.SetPixel(19, y, true);
}

display.Render();
```

### Mixed Text and Pixels
```csharp
var display = new ConsoleDisplay.ConsoleDisplay();

display.SetTextString(10, 10, "ConsoleDisplay");
display.FillPixels(false);

// Draw a border around the text
for (int x = 8; x < 26; x++) {
    display.SetPixel(x, 8, true);
    display.SetPixel(x, 12, true);
}

display.Render();
```

## 🤝 Contributing

Contributions are welcome! Feel free to submit issues or pull requests.

## 👨‍💻 Author

Ported to C# from the original C++ implementation.
