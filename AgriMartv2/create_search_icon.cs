using System.Drawing;
using System.Drawing.Imaging;

var bmp = new Bitmap(24, 24);
using (var g = Graphics.FromImage(bmp)) {
    g.Clear(Color.Transparent);
    using (var pen = new Pen(Color.FromArgb(63, 98, 18), 2)) {
        g.DrawEllipse(pen, 2, 2, 14, 14);
        g.DrawLine(pen, 14, 14, 21, 21);
    }
}
bmp.Save(@"C:\Code\Visual Studio\AgriMartv2\AgriMartv2\Resources\ic_search.png", ImageFormat.Png);