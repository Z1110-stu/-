using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChangchunMetroGIS.Models;

namespace ChangchunMetroGIS.Controls
{
    public class MetroMapControl : Control
    {
        private readonly Dictionary<int, RectangleF> _stationBounds = new Dictionary<int, RectangleF>();
        private List<MetroStation> _stations = new List<MetroStation>();

        public event Action<MetroStation> StationClicked;

        public MetroMapControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = new Font("Microsoft YaHei UI", 9F);
        }

        public void SetStations(List<MetroStation> stations)
        {
            _stations = stations ?? new List<MetroStation>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _stationBounds.Clear();

            if (_stations.Count == 0)
            {
                TextRenderer.DrawText(e.Graphics, "暂无线路数据，请先导入基础数据。", Font, ClientRectangle, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            var minLng = (double)_stations.Min(s => s.Longitude);
            var maxLng = (double)_stations.Max(s => s.Longitude);
            var minLat = (double)_stations.Min(s => s.Latitude);
            var maxLat = (double)_stations.Max(s => s.Latitude);
            if (Math.Abs(maxLng - minLng) < 0.0001) maxLng = minLng + 0.0001;
            if (Math.Abs(maxLat - minLat) < 0.0001) maxLat = minLat + 0.0001;

            Func<MetroStation, PointF> map = s =>
            {
                var padding = 45f;
                var x = padding + (float)(((double)s.Longitude - minLng) / (maxLng - minLng)) * (Width - padding * 2);
                var y = padding + (float)((maxLat - (double)s.Latitude) / (maxLat - minLat)) * (Height - padding * 2);
                return new PointF(x, y);
            };

            foreach (var group in _stations.GroupBy(s => s.LineName))
            {
                var ordered = group.OrderBy(s => s.SequenceNo).ToList();
                if (ordered.Count < 2) continue;
                using (var pen = new Pen(ParseColor(ordered[0].LineColor), 5f))
                {
                    e.Graphics.DrawLines(pen, ordered.Select(map).ToArray());
                }
            }

            foreach (var station in _stations.OrderBy(s => s.SequenceNo))
            {
                var p = map(station);
                var rect = new RectangleF(p.X - 7, p.Y - 7, 14, 14);
                _stationBounds[station.StationId] = rect;
                DrawNode(e.Graphics, station, rect);
                e.Graphics.DrawString(station.StationName, Font, Brushes.Black, p.X + 8, p.Y - 8);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            foreach (var kv in _stationBounds)
            {
                if (kv.Value.Contains(e.Location))
                {
                    var station = _stations.FirstOrDefault(s => s.StationId == kv.Key);
                    if (station != null && StationClicked != null) StationClicked(station);
                    return;
                }
            }
        }

        private void DrawNode(Graphics g, MetroStation station, RectangleF rect)
        {
            var fill = station.IsTransfer || station.NodeType == "换乘站" ? Brushes.White : Brushes.LightYellow;
            var border = new Pen(ParseColor(station.LineColor), station.IsTransfer ? 3f : 2f);
            if (station.NodeType == "枢纽站")
            {
                g.FillRectangle(Brushes.White, rect);
                g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
            }
            else
            {
                g.FillEllipse(fill, rect);
                g.DrawEllipse(border, rect);
            }
            border.Dispose();
        }

        private Color ParseColor(string value)
        {
            try { return ColorTranslator.FromHtml(value); }
            catch { return Color.DimGray; }
        }
    }
}
