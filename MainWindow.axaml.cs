using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using System;
using System.Collections.Generic;

namespace PredatorPreySim;

public partial class MainWindow : Window
{
    private World _world;
    private DispatcherTimer _timer;
    private const int GridSize = 50;
    private const int CellSize = 13;
    private int _tick = 0;
    private List<int> _sheepHistory = new List<int>();
    private List<int> _wolfHistory = new List<int>();

    public MainWindow()
    {
        InitializeComponent();
        InitializeSimulation();
    }

    private void InitializeSimulation()
    {
        _world = new World(GridSize, GridSize);
        _world.SeedWorld(20, 100, 0.7);

        _timer = new DispatcherTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(100);
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _world.Tick();
        _sheepHistory.Add(_world.SheepList.Count);
        _wolfHistory.Add(_world.WolfList.Count);
        _tick++;

        UpdateLabels();
        DrawWorld();
        DrawGraph();
    }

    private void UpdateLabels()
    {
        PreyCountLabel.Text = $"Prey: {_world.SheepList.Count}";
        PredatorCountLabel.Text = $"Predators: {_world.WolfList.Count}";
        GenerationLabel.Text = $"Tick: {_tick}";
    }

    private void DrawWorld()
    {
        var canvas = this.FindControl<Avalonia.Controls.Canvas>("SimCanvas");
        if (canvas == null) return;

        canvas.Children.Clear();

        for (int x = 0; x < _world.Width; x++)
        {
            for (int y = 0; y < _world.Height; y++)
            {
                var rect = new Avalonia.Controls.Shapes.Rectangle
                {
                    Width = CellSize,
                    Height = CellSize,
                    Fill = _world.Grass[x, y]
                        ? new SolidColorBrush(Color.Parse("#2d5a27"))
                        : new SolidColorBrush(Color.Parse("#1a1a1a"))
                };

                Avalonia.Controls.Canvas.SetLeft(rect, x * CellSize);
                Avalonia.Controls.Canvas.SetTop(rect, y * CellSize);
                canvas.Children.Add(rect);
            }
        }

        foreach (var sheep in _world.SheepList)
        {
            var rect = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = CellSize,
                Height = CellSize,
                Fill = new SolidColorBrush(Color.Parse("#4fc3f7"))
            };

            Avalonia.Controls.Canvas.SetLeft(rect, sheep.x * CellSize);
            Avalonia.Controls.Canvas.SetTop(rect, sheep.y * CellSize);
            canvas.Children.Add(rect);
        }

        foreach (var wolf in _world.WolfList)
        {
            var rect = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = CellSize,
                Height = CellSize,
                Fill = new SolidColorBrush(Color.Parse("#ef9a9a"))
            };

            Avalonia.Controls.Canvas.SetLeft(rect, wolf.x * CellSize);
            Avalonia.Controls.Canvas.SetTop(rect, wolf.y * CellSize);
            canvas.Children.Add(rect);
        }
    }

    private void DrawGraph()
    {
        var canvas = this.FindControl<Avalonia.Controls.Canvas>("GraphCanvas");
        if (canvas == null) return;

        canvas.Children.Clear();

        double width = canvas.Bounds.Width;
        double height = canvas.Bounds.Height;
        if (width <= 0 || height <= 0) return;

        int maxPop = 1;
        foreach (var v in _sheepHistory) if (v > maxPop) maxPop = v;
        foreach (var v in _wolfHistory) if (v > maxPop) maxPop = v;

        int count = _sheepHistory.Count;
        if (count < 2) return;

        // how many ticks to show
        int windowSize = Math.Min(count, 300);
        int start = count - windowSize;

        for (int i = start; i < count - 1; i++)
        {
            int idx = i - start;
            double x1 = idx * width / windowSize;
            double x2 = (idx + 1) * width / windowSize;

            // sheep line
            double sy1 = height - (_sheepHistory[i] / (double)maxPop) * height;
            double sy2 = height - (_sheepHistory[i + 1] / (double)maxPop) * height;
            var sheepLine = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Avalonia.Point(x1, sy1),
                EndPoint = new Avalonia.Point(x2, sy2),
                Stroke = new SolidColorBrush(Color.Parse("#4fc3f7")),
                StrokeThickness = 1.5
            };
            canvas.Children.Add(sheepLine);

            // wolf line
            double wy1 = height - (_wolfHistory[i] / (double)maxPop) * height;
            double wy2 = height - (_wolfHistory[i + 1] / (double)maxPop) * height;
            var wolfLine = new Avalonia.Controls.Shapes.Line
            {
                StartPoint = new Avalonia.Point(x1, wy1),
                EndPoint = new Avalonia.Point(x2, wy2),
                Stroke = new SolidColorBrush(Color.Parse("#ef9a9a")),
                StrokeThickness = 1.5
            };
            canvas.Children.Add(wolfLine);
        }
    }
}