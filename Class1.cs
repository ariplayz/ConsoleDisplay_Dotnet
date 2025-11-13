namespace ConsoleDisplay;

public class ConsoleDisplay
{
    public const int Width = 512;
    public const int Height = 512;

    public enum CellType : byte
    {
        Empty = 0,
        Pixel = 1,
        Text = 2
    }

    public struct Cell
    {
        public CellType Type { get; set; }
        public bool PixelOn { get; set; }
        public char Ch { get; set; }

        public Cell()
        {
            Type = CellType.Empty;
            PixelOn = false;
            Ch = ' ';
        }
    }

    private readonly Cell[] _cells;

    public ConsoleDisplay()
    {
        _cells = new Cell[Width * Height];
        Clear();
    }

    /// <summary>
    /// Reset all cells to Empty
    /// </summary>
    public void Clear()
    {
        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i] = new Cell();
        }
    }

    /// <summary>
    /// Set a cell to act like a pixel (on/off). Out-of-bounds are ignored.
    /// </summary>
    public void SetPixel(int x, int y, bool on = true)
    {
        if (!InBounds(x, y)) return;

        ref var cell = ref _cells[Index(x, y)];
        cell.Type = CellType.Pixel;
        cell.PixelOn = on;
        cell.Ch = on ? '#' : ' ';
    }

    /// <summary>
    /// Set a cell to show a text character. Out-of-bounds are ignored.
    /// </summary>
    public void SetText(int x, int y, char ch)
    {
        if (!InBounds(x, y)) return;

        ref var cell = ref _cells[Index(x, y)];
        cell.Type = CellType.Text;
        cell.Ch = ch;
        cell.PixelOn = ch != ' ';
    }

    /// <summary>
    /// Write a string horizontally starting at (x,y). Stops at edge.
    /// </summary>
    public void SetTextString(int x, int y, string s)
    {
        if (y < 0 || y >= Height) return;

        int start = x < 0 ? 0 : x;
        int end = Math.Min(Width, x + s.Length);

        for (int cx = start; cx < end; cx++)
        {
            int si = cx - x;
            SetText(cx, y, s[si]);
        }
    }

    /// <summary>
    /// Fill entire grid with pixel cells of the given on/off state.
    /// </summary>
    public void FillPixels(bool on)
    {
        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i].Type = CellType.Pixel;
            _cells[i].PixelOn = on;
            _cells[i].Ch = on ? '#' : ' ';
        }
    }

    /// <summary>
    /// Get a copy of the cell at (x,y). If out-of-bounds, returns Empty.
    /// </summary>
    public Cell GetCell(int x, int y)
    {
        if (!InBounds(x, y)) return new Cell();
        return _cells[Index(x, y)];
    }

    /// <summary>
    /// Convert the entire 512x512 grid to a printable string using the given
    /// characters for pixel-on and empty cells.
    /// </summary>
    public string ToString(char pixelChar = '#', char emptyChar = ' ')
    {
        var sb = new System.Text.StringBuilder((Width + 1) * Height);

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                var cell = _cells[Index(x, y)];
                char ch = emptyChar;

                switch (cell.Type)
                {
                    case CellType.Pixel:
                        ch = cell.PixelOn ? pixelChar : emptyChar;
                        break;
                    case CellType.Text:
                        ch = cell.Ch;
                        break;
                    case CellType.Empty:
                    default:
                        ch = emptyChar;
                        break;
                }

                sb.Append(ch);
            }
            sb.Append('\n');
        }

        return sb.ToString();
    }

    /// <summary>
    /// Render to a TextWriter (Console.Out by default).
    /// </summary>
    public void Render(System.IO.TextWriter? writer = null)
    {
        writer ??= Console.Out;
        writer.Write(ToString());
    }

    private static int Index(int x, int y) => y * Width + x;
    private static bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
}